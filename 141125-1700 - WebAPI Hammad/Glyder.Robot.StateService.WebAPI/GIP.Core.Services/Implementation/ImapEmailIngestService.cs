#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.ViewModels.Dto.Request;

namespace GIP.Core.Services
{
    /// <summary>
    /// Handles cloud-side ingest of emails pushed by the IMAP Fetch Agent.
    /// Idempotent by (MessageId, FolderType). For Invoices, triggers invoice processing.
    /// </summary>
    public class ImapEmailIngestService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImapEmailIngestService> _logger;

        private static readonly HashSet<string> InvoiceExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".xml", ".ubl" };
        private static readonly HashSet<string> OrderExtensions = new(StringComparer.OrdinalIgnoreCase) { ".xml", ".json", ".pdf" };
        private static readonly HashSet<string> OrderConfirmationExtensions = new(StringComparer.OrdinalIgnoreCase) { ".xml", ".pdf" };

        public ImapEmailIngestService(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<ImapEmailIngestService> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Ingest an email from the IMAP agent. Idempotent: same MessageId + folderType returns success without duplicate processing.
        /// </summary>
        /// <param name="metadata">Email metadata (MessageId, Subject, From, etc.).</param>
        /// <param name="folderType">Folder name (e.g. INBOX, Invoices_In, or any IMAP folder path). Used for idempotency.</param>
        /// <param name="attachments">List of (fileName, contentType, stream, size).</param>
        /// <returns>(true if already ingested / idempotent, created or existing ImapEmailEntity).</returns>
        public async Task<(bool AlreadyIngested, ImapEmailEntity? Entity)> IngestAsync(
            ImapEmailIngestMetadata metadata,
            string folderType,
            IReadOnlyList<(string FileName, string ContentType, Stream Stream, int Size)> attachments)
        {
            if (string.IsNullOrWhiteSpace(metadata?.MessageId))
            {
                throw new ArgumentException("MessageId is required.", nameof(metadata));
            }

            var normalizedFolderType = folderType?.Trim() ?? "";
            if (string.IsNullOrEmpty(normalizedFolderType))
            {
                throw new ArgumentException("FolderType is required (e.g. INBOX or folder path).", nameof(folderType));
            }

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();

            // Idempotency: if already processed/saved, do not write to disk again
            var existing = await db.ImapEmails
                .Include(e => e.ImapAttachments)
                .FirstOrDefaultAsync(e => e.MessageId == metadata.MessageId);

            if (existing != null)
            {
                _logger.LogInformation("IMAP ingest idempotent: MessageId={MessageId} already saved, skipping disk write.", metadata.MessageId);
                return (true, existing);
            }

            var allowedExtensions = GetAllowedExtensions(normalizedFolderType);
            var validAttachments = attachments?
                .Where(a => !string.IsNullOrWhiteSpace(a.FileName) && allowedExtensions.Contains(Path.GetExtension(a.FileName)))
                .ToList() ?? new List<(string FileName, string ContentType, Stream Stream, int Size)>();

            if (validAttachments.Count == 0)
            {
                _logger.LogWarning("IMAP ingest validation failed: no allowed attachments. MessageId={MessageId}, FolderType={FolderType}. Allowed: {Allowed}",
                    metadata.MessageId, normalizedFolderType, string.Join(", ", allowedExtensions));
                throw new InvalidOperationException($"At least one attachment of type {string.Join(", ", allowedExtensions)} is required.");
            }

            // Resolve UserId from MailboxEmail if not provided (look up IMAP mailbox in MailBox)
            Guid? userId = metadata.UserId;
            var mailboxEmailForStorage = metadata.MailboxEmail?.Trim().ToLowerInvariant();
            if (!userId.HasValue && !string.IsNullOrWhiteSpace(metadata.MailboxEmail))
            {
                var mailbox = await db.MailBoxes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Type == "imap" && m.Email == metadata.MailboxEmail.Trim());
                if (mailbox != null)
                {
                    userId = mailbox.UserId;
                    mailboxEmailForStorage = mailbox.Email?.Trim().ToLowerInvariant();
                }
            }

            // Store IMAP attachments in dedicated IMAP root, one folder per mailbox/user.
            var mailboxFolder = SanitizeFolderName(mailboxEmailForStorage ?? "unknown-imap-user");
            var baseDir = Path.Combine(Directory.GetCurrentDirectory(), "ImapAttachments", mailboxFolder);
            Directory.CreateDirectory(baseDir);

            var emailEntity = new ImapEmailEntity
            {
                MessageId = metadata.MessageId,
                Subject = metadata.Subject ?? "",
                From = metadata.From ?? "",
                ReceivedDate = metadata.ReceivedDate,
                FolderType = normalizedFolderType,
                MailboxEmail = metadata.MailboxEmail ?? "",
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var att in validAttachments)
            {
                var safeName = SanitizeFileName(att.FileName);
                var fullPath = Path.Combine(baseDir, safeName);
                if (File.Exists(fullPath))
                    fullPath = Path.Combine(baseDir, $"{Guid.NewGuid():N}_{safeName}");

                await using (var fs = File.Create(fullPath))
                    await att.Stream.CopyToAsync(fs);

                emailEntity.ImapAttachments.Add(new ImapAttachmentEntity
                {
                    Name = att.FileName,
                    ContentType = att.ContentType ?? "application/octet-stream",
                    Size = att.Size,
                    FilePath = fullPath
                });
            }

            db.ImapEmails.Add(emailEntity);
            await db.SaveChangesAsync();

            _logger.LogInformation("IMAP ingest saved: MessageId={MessageId}, FolderType={FolderType}, EmailId={EmailId}, Attachments={Count}",
                metadata.MessageId, normalizedFolderType, emailEntity.Id, emailEntity.ImapAttachments.Count);

            // Trigger invoice processing: PDFs (merge when 2+), then XML/UBL individually
            var invoiceService = scope.ServiceProvider.GetService<InvoiceProcessingService>();
            if (invoiceService != null)
            {
                var pdfAtts = emailEntity.ImapAttachments.Where(a => ".pdf".Equals(Path.GetExtension(a.Name), StringComparison.OrdinalIgnoreCase)).ToList();
                var otherAtts = emailEntity.ImapAttachments.Where(a => InvoiceExtensions.Contains(Path.GetExtension(a.Name)) && !".pdf".Equals(Path.GetExtension(a.Name), StringComparison.OrdinalIgnoreCase)).ToList();
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try
                    {
                        using var innerScope = _scopeFactory.CreateScope();
                        var invSvc = innerScope.ServiceProvider.GetRequiredService<InvoiceProcessingService>();
                        if (pdfAtts.Count > 0)
                        {
                            var pdfTuples = pdfAtts.Select(a => (a.Id, a.FilePath, a.Name)).ToList();
                            await invSvc.ProcessEmailPdfAttachmentsAsync(emailEntity.Id, "imap", emailEntity.Subject, emailEntity.From, pdfTuples);
                        }
                        foreach (var att in otherAtts)
                        {
                            await invSvc.ProcessInvoiceAttachmentAsync(emailEntity.Id, "imap", att.Id, att.FilePath, emailEntity.Subject, emailEntity.From, att.Name);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "IMAP invoice processing failed for EmailId={EmailId}", emailEntity.Id);
                    }
                });
            }

            return (false, emailEntity);
        }

        private static HashSet<string> GetAllowedExtensions(string folderType)
        {
            // Known folder types use their specific extensions; any other folder (all IMAP folders) uses invoice extensions (PDF/XML/UBL)
            return folderType switch
            {
                "Invoices" => InvoiceExtensions,
                "Orders" => OrderExtensions,
                "OrderConfirmations" => OrderConfirmationExtensions,
                _ => InvoiceExtensions
            };
        }

        private static string SanitizeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = string.Join("_", (name ?? "").Split(invalid, StringSplitOptions.RemoveEmptyEntries));
            return string.IsNullOrEmpty(safe) ? "attachment" : safe;
        }

        private static string SanitizeFolderName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = string.Join("_", (name ?? "").Split(invalid, StringSplitOptions.RemoveEmptyEntries));
            return string.IsNullOrWhiteSpace(safe) ? "unknown-imap-user" : safe;
        }
    }
}
