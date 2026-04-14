using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MimeKit;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.ViewModels.Dto.Response;
using Task = System.Threading.Tasks.Task;

namespace GIP.Core.Services
{
    /// <summary>
    /// Service to browse IMAP folders and emails (like GmailEmailService and OutlookEmailService).
    /// Used by ImapController endpoints: /folders, /emails, /email, /attachment.
    /// </summary>
    public class ImapEmailService
    {
        private readonly DataContext _db;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImapEmailService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IEmailMoveService _emailMoveService;

        public ImapEmailService(
            DataContext db,
            IConfiguration configuration,
            ILogger<ImapEmailService> logger,
            IServiceScopeFactory scopeFactory,
            IEmailMoveService emailMoveService)
        {
            _db = db;
            _configuration = configuration;
            _logger = logger;
            _scopeFactory = scopeFactory;
            _emailMoveService = emailMoveService;
        }

        /// <summary>
        /// Get all folders (including subfolders) for an IMAP mailbox, similar to Outlook/Gmail.
        /// </summary>
        public async Task<List<MailFolderDto>> GetAllFoldersAsync(string userEmail, CancellationToken cancellationToken = default)
        {
            var mailbox = await _db.MailBoxes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Type == "imap" && m.Email == userEmail, cancellationToken);

            if (mailbox == null || string.IsNullOrEmpty(mailbox.ImapHost))
                throw new Exception($"IMAP mailbox not found or not configured for {userEmail}");

            var host = mailbox.ImapHost.Trim();
            var user = (mailbox.ImapUsername ?? mailbox.Email ?? "").Trim();
            var password = mailbox.ImapPassword ?? "";
            var port = mailbox.ImapPort ?? 993;

            var folders = new List<MailFolderDto>();

            using var client = new ImapClient();
            var connectTimeoutSeconds = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 30);
            client.Timeout = connectTimeoutSeconds * 1000;
            await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect, cancellationToken);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(user, password, cancellationToken);

            // List ALL folders (INBOX, Sent, Drafts, Junk, custom "Send invoice", etc.) from personal namespace
            if (client.PersonalNamespaces.Count == 0)
            {
                // Fallback: only INBOX and its subfolders
                var inbox = client.Inbox;
                await inbox.OpenAsync(MailKit.FolderAccess.ReadOnly, cancellationToken);
                folders.Add(new MailFolderDto { Id = "INBOX", DisplayName = "INBOX", TotalItemCount = inbox.Count, UnreadItemCount = inbox.Unread });
                await GetFoldersRecursiveAsync(client, inbox, folders, "INBOX", cancellationToken);
            }
            else
            {
                var rootNamespace = client.PersonalNamespaces[0];
                var topLevel = await client.GetFoldersAsync(rootNamespace, MailKit.StatusItems.Count | MailKit.StatusItems.Unread, false, cancellationToken);
                foreach (var f in topLevel)
                {
                    try
                    {
                        await f.OpenAsync(MailKit.FolderAccess.ReadOnly, cancellationToken);
                        folders.Add(new MailFolderDto
                        {
                            Id = f.FullName,
                            DisplayName = f.FullName,
                            TotalItemCount = f.Count,
                            UnreadItemCount = f.Unread
                        });
                        await f.CloseAsync(false, cancellationToken);
                        await GetFoldersRecursiveAsync(client, f, folders, f.FullName, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to list folder {FullName}", f.FullName);
                    }
                }
            }

            await client.DisconnectAsync(true, cancellationToken);
            return folders;
        }

        private async Task GetFoldersRecursiveAsync(
            ImapClient client,
            IMailFolder parentFolder,
            List<MailFolderDto> folders,
            string parentPath,
            CancellationToken cancellationToken)
        {
            try
            {
                var subfolders = await parentFolder.GetSubfoldersAsync(false, cancellationToken);
                foreach (var subfolder in subfolders)
                {
                    try
                    {
                        await subfolder.OpenAsync(MailKit.FolderAccess.ReadOnly, cancellationToken);
                        var displayName = string.IsNullOrEmpty(parentPath) 
                            ? subfolder.Name 
                            : $"{parentPath} > {subfolder.Name}";

                        folders.Add(new MailFolderDto
                        {
                            Id = subfolder.FullName, // Use FullName as ID (e.g. "INBOX/Invoices_In")
                            DisplayName = displayName,
                            TotalItemCount = subfolder.Count,
                            UnreadItemCount = subfolder.Unread
                        });

                        await subfolder.CloseAsync(false, cancellationToken);

                        // Recursively get subfolders
                        await GetFoldersRecursiveAsync(client, subfolder, folders, displayName, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to read subfolder {Name}", subfolder.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get subfolders for {Folder}", parentFolder.Name);
            }
        }

        /// <summary>
        /// Open any folder by full path (e.g. INBOX, Sent, INBOX/Invoices_In, or custom "Send invoice").
        /// Caller must disconnect client; folder is left open.
        /// </summary>
        private async Task<IMailFolder> OpenFolderByFullNameAsync(ImapClient client, string fullName, CancellationToken cancellationToken)
        {
            var parts = fullName.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                throw new ArgumentException("Folder name is required.", nameof(fullName));

            IMailFolder folder;
            if (client.PersonalNamespaces.Count == 0)
            {
                if (!parts[0].Equals("INBOX", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Only INBOX is supported when no personal namespace. Requested: {fullName}");
                folder = client.Inbox;
                for (var i = 1; i < parts.Length; i++)
                    folder = await folder.GetSubfolderAsync(parts[i], cancellationToken);
            }
            else
            {
                var rootNamespace = client.PersonalNamespaces[0];
                var topLevel = await client.GetFoldersAsync(rootNamespace, MailKit.StatusItems.None, false, cancellationToken);
                folder = topLevel.FirstOrDefault(f => f.FullName.Equals(parts[0], StringComparison.OrdinalIgnoreCase));
                if (folder == null)
                    folder = topLevel.FirstOrDefault(f => f.Name.Equals(parts[0], StringComparison.OrdinalIgnoreCase));
                if (folder == null)
                    throw new InvalidOperationException($"Folder not found: {parts[0]} (full: {fullName}).");
                for (var i = 1; i < parts.Length; i++)
                    folder = await folder.GetSubfolderAsync(parts[i], cancellationToken);
            }

            await folder.OpenAsync(MailKit.FolderAccess.ReadOnly, cancellationToken);
            return folder;
        }

        /// <summary>
        /// Get emails from a specific IMAP folder (like Outlook GetEmailsByFolderAsync).
        /// </summary>
        public async Task<List<EmailDto>> GetEmailsByFolderAsync(
            string userEmail,
            string folderName,
            int top = 20,
            CancellationToken cancellationToken = default)
        {
            var mailbox = await _db.MailBoxes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Type == "imap" && m.Email == userEmail, cancellationToken);

            if (mailbox == null || string.IsNullOrEmpty(mailbox.ImapHost))
                throw new Exception($"IMAP mailbox not found or not configured for {userEmail}");

            var host = mailbox.ImapHost.Trim();
            var user = (mailbox.ImapUsername ?? mailbox.Email ?? "").Trim();
            var password = mailbox.ImapPassword ?? "";
            var port = mailbox.ImapPort ?? 993;

            var emails = new List<EmailDto>();

            using var client = new ImapClient();
            var connectTimeoutSeconds = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 30);
            client.Timeout = connectTimeoutSeconds * 1000;
            await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect, cancellationToken);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(user, password, cancellationToken);

            // Open any folder by full path (INBOX, Sent, INBOX/Invoices_In, custom folders, etc.)
            var folder = await OpenFolderByFullNameAsync(client, folderName, cancellationToken);

            // Get latest messages (reverse order: newest first)
            var count = Math.Min(top, folder.Count);
            if (count == 0)
            {
                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return emails;
            }

            var uids = folder.Count > count
                ? folder.Fetch(folder.Count - count, folder.Count - 1, MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope).Select(m => m.UniqueId).ToList()
                : folder.Fetch(0, -1, MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope).Select(m => m.UniqueId).ToList();

            // Reverse to show newest first
            uids.Reverse();

            // Only messages from the configured import folder should be persisted/processed.
            var importFolderId = mailbox.ImportFolderId?.Trim();

            foreach (var uid in uids)
            {
                try
                {
                    var message = await folder.GetMessageAsync(uid, cancellationToken);
                    var messageId = message.MessageId ?? $"<{uid}.local>";

                    var emailDto = ConvertToEmailDto(message, uid.ToString());

                    // Only keep emails that actually have attachments
                    if (emailDto.Attachments == null || emailDto.Attachments.Count == 0)
                        continue;

                    // Persist only for the selected import folder; fire-and-forget so the response
                    // returns immediately while DB save + AI invoice processing runs in background.
                    if (string.IsNullOrWhiteSpace(importFolderId) ||
                        string.Equals(importFolderId, folder.FullName, StringComparison.OrdinalIgnoreCase))
                    {
                        var capturedMailbox   = mailbox;
                        var capturedFolder    = folder.FullName;
                        var capturedMessage   = message;   // MimeMessage is fully in-memory after GetMessageAsync
                        var capturedMessageId = messageId;
                        _ = Task.Run(async () =>
                        {
                            try   { await PersistEmailIfNeededAsync(capturedMailbox, capturedFolder, capturedMessage, capturedMessageId, CancellationToken.None); }
                            catch (Exception bgEx) { _logger.LogError(bgEx, "Background IMAP persist failed for {MessageId}", capturedMessageId); }
                        });
                    }

                    emails.Add(emailDto);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch message {Uid} from folder {Folder}", uid, folderName);
                }
            }

            await folder.CloseAsync(false, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
            return emails;
        }

        /// <summary>
        /// Save email + attachments to ImapEmails / ImapAttachments and disk if not already stored for this MessageId+FolderType.
        /// Uses mailbox-scoped storage pattern: ImapAttachments\\{mailbox}\\file.ext.
        /// </summary>
        private async Task PersistEmailIfNeededAsync(
            MailBox mailbox,
            string folderType,
            MimeMessage message,
            string messageId,
            CancellationToken cancellationToken)
        {
            // Idempotency: if already processed/saved, do not write to disk again
            var existing = await _db.ImapEmails
                .Include(e => e.ImapAttachments)
                .FirstOrDefaultAsync(e => e.MessageId == messageId, cancellationToken);

            if (existing != null)
            {
                // Email and attachments already stored; skip disk write
                return;
            }

            var mailboxFolder = SanitizeFolderName((mailbox.Email ?? "unknown-imap-user").Trim().ToLowerInvariant());
            var baseDir = Path.Combine(Directory.GetCurrentDirectory(), "ImapAttachments", mailboxFolder);
            Directory.CreateDirectory(baseDir);

            var emailEntity = new ImapEmailEntity
            {
                MessageId = messageId,
                Subject = message.Subject ?? "",
                From = message.From?.ToString() ?? "",
                ReceivedDate = message.Date.UtcDateTime,
                FolderType = folderType,
                MailboxEmail = mailbox.Email ?? "",
                UserId = mailbox.UserId,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var part in message.Attachments.OfType<MimePart>())
            {
                var fileName = part.FileName ?? part.ContentType?.Name ?? "attachment";
                var safeName = SanitizeFileName(fileName);
                var fullPath = Path.Combine(baseDir, safeName);
                if (File.Exists(fullPath))
                    fullPath = Path.Combine(baseDir, $"{Guid.NewGuid():N}_{safeName}");

                await using (var fs = File.Create(fullPath))
                {
                    await part.Content.DecodeToAsync(fs, cancellationToken);
                }

                var size = (int)new FileInfo(fullPath).Length;

                emailEntity.ImapAttachments.Add(new ImapAttachmentEntity
                {
                    Name = fileName,
                    ContentType = part.ContentType?.MimeType ?? "application/octet-stream",
                    Size = size,
                    FilePath = fullPath
                });
            }

            _db.ImapEmails.Add(emailEntity);
            await _db.SaveChangesAsync(cancellationToken);

            // ✅ Optional: trigger invoice processing from IMAP browse (can be disabled via config for production)
            var enableFromBrowse = _configuration.GetValue("InvoiceProcessing:EnableFromImapBrowse", true);
            if (!enableFromBrowse)
                return;

            try
            {
                var pdfAtts = emailEntity.ImapAttachments.Where(a => string.Equals(Path.GetExtension(a.Name), ".pdf", StringComparison.OrdinalIgnoreCase)).ToList();
                var otherAtts = emailEntity.ImapAttachments.Where(a => IsInvoiceExtension(a.Name) && !string.Equals(Path.GetExtension(a.Name), ".pdf", StringComparison.OrdinalIgnoreCase)).ToList();
                var mailboxEmail = mailbox.Email ?? "";
                var msgId = messageId;
                var sourceFolder = folderType;
                _ = Task.Run(async () =>
                {
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var invoiceService = scope.ServiceProvider.GetRequiredService<InvoiceProcessingService>();
                        if (pdfAtts.Count > 0)
                        {
                            var pdfTuples = pdfAtts.Select(a => (a.Id, a.FilePath, a.Name)).ToList();
                            await invoiceService.ProcessEmailPdfAttachmentsAsync(emailEntity.Id, "imap", emailEntity.Subject, emailEntity.From, pdfTuples);
                        }
                        foreach (var att in otherAtts)
                        {
                            await invoiceService.ProcessInvoiceAttachmentAsync(emailEntity.Id, "imap", att.Id, att.FilePath, emailEntity.Subject, emailEntity.From, att.Name);
                        }
                        // Move email to archive/processed folder (resolve from scope - do not use injected _emailMoveService, it is request-scoped and disposed after the HTTP request ends).
                        var moveService = scope.ServiceProvider.GetService<IEmailMoveService>();
                        if (moveService != null)
                            await moveService.MoveToProcessedFolderAsync("imap", mailboxEmail, msgId, sourceFolder);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "IMAP invoice processing (browse) failed for EmailId={EmailId}", emailEntity.Id);
                    }
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue IMAP invoice processing for EmailId={EmailId}", emailEntity.Id);
            }
        }

        private static bool IsInvoiceExtension(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            var ext = Path.GetExtension(fileName);
            return ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                   || ext.Equals(".xml", StringComparison.OrdinalIgnoreCase)
                   || ext.Equals(".ubl", StringComparison.OrdinalIgnoreCase);
        }

        private static string SanitizeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = string.Join("_", (name ?? string.Empty).Split(invalid, StringSplitOptions.RemoveEmptyEntries));
            return string.IsNullOrEmpty(safe) ? "attachment" : safe;
        }

        private static string SanitizeFolderName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var safe = string.Join("_", (name ?? string.Empty).Split(invalid, StringSplitOptions.RemoveEmptyEntries));
            return string.IsNullOrWhiteSpace(safe) ? "unknown-imap-user" : safe;
        }

        /// <summary>
        /// Get a specific email by message ID (UniqueId string).
        /// </summary>
        public async Task<EmailDto?> GetEmailAsync(
            string userEmail,
            string folderName,
            string messageId,
            CancellationToken cancellationToken = default)
        {
            var mailbox = await _db.MailBoxes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Type == "imap" && m.Email == userEmail, cancellationToken);

            if (mailbox == null || string.IsNullOrEmpty(mailbox.ImapHost))
                throw new Exception($"IMAP mailbox not found or not configured for {userEmail}");

            var host = mailbox.ImapHost.Trim();
            var user = (mailbox.ImapUsername ?? mailbox.Email ?? "").Trim();
            var password = mailbox.ImapPassword ?? "";
            var port = mailbox.ImapPort ?? 993;

            using var client = new ImapClient();
            var connectTimeoutSeconds = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 30);
            client.Timeout = connectTimeoutSeconds * 1000;
            await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect, cancellationToken);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(user, password, cancellationToken);

            var folder = await OpenFolderByFullNameAsync(client, folderName, cancellationToken);

            if (!UniqueId.TryParse(messageId, out var uid))
            {
                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return null;
            }

            try
            {
                var message = await folder.GetMessageAsync(uid, cancellationToken);
                var emailDto = ConvertToEmailDto(message, messageId);
                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return emailDto;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch message {MessageId} from folder {Folder}", messageId, folderName);
                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return null;
            }
        }

        /// <summary>
        /// Download a specific attachment from an email.
        /// </summary>
        public async Task<(Stream Stream, string ContentType, string FileName)?> GetAttachmentAsync(
            string userEmail,
            string folderName,
            string messageId,
            int attachmentIndex,
            CancellationToken cancellationToken = default)
        {
            var mailbox = await _db.MailBoxes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Type == "imap" && m.Email == userEmail, cancellationToken);

            if (mailbox == null || string.IsNullOrEmpty(mailbox.ImapHost))
                throw new Exception($"IMAP mailbox not found or not configured for {userEmail}");

            var host = mailbox.ImapHost.Trim();
            var user = (mailbox.ImapUsername ?? mailbox.Email ?? "").Trim();
            var password = mailbox.ImapPassword ?? "";
            var port = mailbox.ImapPort ?? 993;

            using var client = new ImapClient();
            var connectTimeoutSeconds = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 30);
            client.Timeout = connectTimeoutSeconds * 1000;
            await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect, cancellationToken);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(user, password, cancellationToken);

            var folder = await OpenFolderByFullNameAsync(client, folderName, cancellationToken);

            if (!UniqueId.TryParse(messageId, out var uid))
            {
                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return null;
            }

            try
            {
                var message = await folder.GetMessageAsync(uid, cancellationToken);
                var attachments = message.Attachments.OfType<MimePart>().ToList();

                if (attachmentIndex < 0 || attachmentIndex >= attachments.Count)
                {
                    await folder.CloseAsync(false, cancellationToken);
                    await client.DisconnectAsync(true, cancellationToken);
                    return null;
                }

                var attachment = attachments[attachmentIndex];
                var stream = new MemoryStream();
                await attachment.Content.DecodeToAsync(stream, cancellationToken);
                stream.Position = 0;

                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                return (stream, attachment.ContentType?.MimeType ?? "application/octet-stream", attachment.FileName ?? "attachment");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch attachment {Index} from message {MessageId}", attachmentIndex, messageId);
                await folder.CloseAsync(false, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return null;
            }
        }

        private EmailDto ConvertToEmailDto(MimeMessage message, string messageId)
        {
            var dto = new EmailDto
            {
                Id = messageId,
                Subject = message.Subject,
                From = message.From?.ToString(),
                Message = message.TextBody ?? message.HtmlBody,
                ReceivedAt = message.Date.UtcDateTime,
                Attachments = new List<AttachmentDto>()
            };

            var attachmentIndex = 0;
            foreach (var part in message.Attachments.OfType<MimePart>())
            {
                var fileName = part.FileName ?? part.ContentType?.Name ?? "attachment";
                dto.Attachments.Add(new AttachmentDto
                {
                    Id = attachmentIndex.ToString(), // Use index as ID for IMAP
                    Name = fileName,
                    ContentType = part.ContentType?.MimeType ?? "application/octet-stream",
                    Size = 0, // Size not available without decoding content
                    IsInline = part.IsAttachment == false
                });
                attachmentIndex++;
            }

            return dto;
        }
    }
}
