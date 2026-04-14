using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.ViewModels.Dto.Request;

namespace GIP.Core.Services
{
    public class ImapFetchService : IImapFetchService
    {
        private readonly DataContext _db;
        private readonly ImapEmailIngestService _ingestService;
        private readonly IEmailMoveService _emailMoveService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImapFetchService> _logger;

        private static readonly HashSet<string> InvoiceExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".xml", ".ubl" };

        public ImapFetchService(
            DataContext db,
            ImapEmailIngestService ingestService,
            IEmailMoveService emailMoveService,
            IConfiguration configuration,
            ILogger<ImapFetchService> logger)
        {
            _db = db;
            _ingestService = ingestService;
            _emailMoveService = emailMoveService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ImapFetchResult> FetchAsync(Guid? userId, int? mailboxId, CancellationToken cancellationToken = default)
        {
            var result = new ImapFetchResult();
            var query = _db.MailBoxes
                .AsNoTracking()
                .Where(m => m.Type == "imap" && m.Status == "active")
                .Where(m => m.ImapHost != null && m.ImapUsername != null);

            if (userId.HasValue)
                query = query.Where(m => m.UserId == userId.Value);
            if (mailboxId.HasValue)
                query = query.Where(m => m.Id == mailboxId.Value);

            var mailboxes = await query.ToListAsync(cancellationToken);
            if (mailboxes.Count == 0)
            {
                _logger.LogInformation("IMAP fetch: no mailboxes to process (userId={UserId}, mailboxId={MailboxId}).", userId, mailboxId);
                return result;
            }

            foreach (var mailbox in mailboxes)
            {
                try
                {
                    var count = await ProcessOneMailboxAsync(mailbox, result, cancellationToken);
                    result.MailboxesProcessed++;
                    result.MessagesProcessed += count;
                }
                catch (Exception ex)
                {
                    var isTimeoutOrUnreachable = ex is SocketException se && se.SocketErrorCode == SocketError.TimedOut
                        || (ex.InnerException is SocketException ise && ise.SocketErrorCode == SocketError.TimedOut)
                        || ex.Message.Contains("did not properly respond", StringComparison.OrdinalIgnoreCase)
                        || ex.Message.Contains("failed to respond", StringComparison.OrdinalIgnoreCase);
                    if (isTimeoutOrUnreachable)
                        _logger.LogWarning(ex, "IMAP connection failed for mailbox {Email} ({Host}): host unreachable or timeout. Check firewall, DNS, and that the server allows connections from this host.", mailbox.Email, mailbox.ImapHost);
                    else
                        _logger.LogError(ex, "IMAP fetch failed for mailbox {Email} ({Host}).", mailbox.Email, mailbox.ImapHost);
                    result.Errors.Add($"{mailbox.Email}: {ex.Message}");
                }
            }

            return result;
        }

        private async Task<int> ProcessOneMailboxAsync(MailBox mailbox, ImapFetchResult result, CancellationToken ct)
        {
            var host = (mailbox.ImapHost ?? "").Trim();
            var user = (mailbox.ImapUsername ?? mailbox.Email ?? "").Trim();
            var password = mailbox.ImapPassword ?? "";
            var port = mailbox.ImapPort ?? 993;

            if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(user))
                return 0;

            var connectTimeoutSeconds = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 45);
            var connectRetryCount = _configuration.GetValue("ImapFetch:ConnectRetryCount", 2);
            using var client = new ImapClient();
            client.Timeout = connectTimeoutSeconds * 1000; // MailKit uses milliseconds

            for (var attempt = 0; attempt <= connectRetryCount; attempt++)
            {
                try
                {
                    await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect, ct);
                    break;
                }
                catch (Exception ex) when (attempt < connectRetryCount)
                {
                    var isRetryable = ex is SocketException || ex.InnerException is SocketException
                        || ex.Message.Contains("did not properly respond", StringComparison.OrdinalIgnoreCase)
                        || ex.Message.Contains("failed to respond", StringComparison.OrdinalIgnoreCase);
                    if (isRetryable)
                    {
                        var delaySeconds = Math.Min(10, (attempt + 1) * 3);
                        _logger.LogWarning("IMAP connect to {Host} attempt {Attempt} failed, retrying in {Delay}s: {Message}", host, attempt + 1, delaySeconds, ex.Message);
                        await Task.Delay(TimeSpan.FromSeconds(delaySeconds), ct);
                    }
                    else
                        throw;
                }
            }

            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(user, password, ct);

            var importFolderId = GetImportFolderId(mailbox);
            int count;

            if (!string.IsNullOrWhiteSpace(importFolderId))
            {
                var importFolder = GetImapFolderByFullName(client, importFolderId) as MailKit.Net.Imap.ImapFolder;
                if (importFolder == null)
                {
                    _logger.LogWarning("IMAP import folder not found for {Email}: {Folder}. Skipping mailbox.", mailbox.Email, importFolderId);
                    await client.DisconnectAsync(true, ct);
                    return 0;
                }
                await importFolder.OpenAsync(MailKit.FolderAccess.ReadWrite, ct);
                try
                {
                    count = await ProcessSingleFolderForInvoicesAsync(importFolder, mailbox, ct);
                }
                finally
                {
                    await importFolder.CloseAsync(false, ct);
                }
            }
            else
            {
                var inbox = (MailKit.Net.Imap.ImapFolder)client.Inbox;
                await inbox.OpenAsync(MailKit.FolderAccess.ReadWrite, ct);
                count = await ProcessAllFoldersForInvoicesAsync(inbox, mailbox, ct);
            }

            await client.DisconnectAsync(true, ct);
            return count;
        }

        private static string? GetImportFolderId(MailBox mailbox)
        {
            if (!string.IsNullOrWhiteSpace(mailbox.ImportFolderId))
                return mailbox.ImportFolderId.Trim();
            if (string.IsNullOrEmpty(mailbox.ImportFolderIds))
                return null;
            try
            {
                var arr = System.Text.Json.JsonSerializer.Deserialize<string[]>(mailbox.ImportFolderIds);
                return arr != null && arr.Length > 0 ? arr[0].Trim() : null;
            }
            catch { return null; }
        }

        private static MailKit.IMailFolder? GetImapFolderByFullName(MailKit.Net.Imap.ImapClient client, string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return null;
            if (fullName.Equals("INBOX", StringComparison.OrdinalIgnoreCase))
                return client.Inbox;
            var parts = fullName.Split(new[] { '.', '/' }, StringSplitOptions.RemoveEmptyEntries);
            MailKit.IMailFolder folder = client.Inbox;
            var start = parts.Length > 1 && parts[0].Equals("INBOX", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            for (int i = start; i < parts.Length; i++)
            {
                folder = folder.GetSubfolder(parts[i]);
                if (folder == null) return null;
            }
            return folder;
        }

        /// <summary>
        /// Process this folder and all its subfolders for unread messages with PDF/XML/UBL attachments.
        /// Ingests and runs invoice processing for every IMAP folder (same behaviour as Gmail/Outlook). Marks messages as Seen only.
        /// </summary>
        private async Task<int> ProcessAllFoldersForInvoicesAsync(
            MailKit.Net.Imap.ImapFolder folder,
            MailBox mailbox,
            CancellationToken ct)
        {
            var count = await ProcessSingleFolderForInvoicesAsync(folder, mailbox, ct);
            IList<IMailFolder> subfolders;
            try
            {
                subfolders = await folder.GetSubfoldersAsync(false, ct);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "IMAP list subfolders skipped for {Folder}.", folder.FullName);
                return count;
            }

            foreach (var sub in subfolders)
            {
                if (sub is not MailKit.Net.Imap.ImapFolder imapSub)
                    continue;
                try
                {
                    await imapSub.OpenAsync(MailKit.FolderAccess.ReadWrite, ct);
                    count += await ProcessAllFoldersForInvoicesAsync(imapSub, mailbox, ct);
                    await imapSub.CloseAsync(false, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "IMAP folder {Folder} skipped.", imapSub.FullName);
                }
            }

            return count;
        }

        /// <summary>
        /// Process one folder: unread messages with PDF/XML/UBL attachments, ingest with folderType = folder.FullName, mark Seen.
        /// </summary>
        private async Task<int> ProcessSingleFolderForInvoicesAsync(
            MailKit.Net.Imap.ImapFolder folder,
            MailBox mailbox,
            CancellationToken ct)
        {
            var uids = await folder.SearchAsync(SearchQuery.NotSeen, ct);
            if (uids.Count == 0)
                return 0;

            var folderName = folder.FullName ?? folder.Name ?? "INBOX";
            _logger.LogInformation("IMAP folder {Folder} ({Email}): {Count} unread - processing for invoice PDFs.", folderName, mailbox.Email, uids.Count);

            var maxRetries = _configuration.GetValue("ImapFetch:MaxRetries", 5);
            var processed = 0;

            foreach (var uid in uids)
            {
                var retries = 0;
                var success = false;
                List<(string FileName, string ContentType, Stream Stream, int Size)>? attachmentList = null;

                while (retries <= maxRetries && !success)
                {
                    try
                    {
                        var message = await folder.GetMessageAsync(uid, ct);
                        var messageId = message.MessageId ?? $"<{uid}.local>";
                        attachmentList = new List<(string, string, Stream, int)>();

                        foreach (var part in message.Attachments)
                        {
                            if (part is not MimePart mimePart) continue;
                            var fileName = mimePart.FileName ?? mimePart.ContentType?.Name ?? "attachment";
                            if (!InvoiceExtensions.Contains(Path.GetExtension(fileName))) continue;
                            var mem = new MemoryStream();
                            await mimePart.Content.DecodeToAsync(mem, ct);
                            mem.Position = 0;
                            attachmentList.Add((fileName, mimePart.ContentType?.MimeType ?? "application/octet-stream", mem, (int)mem.Length));
                        }

                        if (attachmentList.Count == 0)
                        {
                            break;
                        }

                        var metadata = new ImapEmailIngestMetadata
                        {
                            MessageId = messageId,
                            Subject = message.Subject ?? "",
                            From = message.From?.ToString() ?? "",
                            Body = message.TextBody ?? message.HtmlBody,
                            ReceivedDate = message.Date.UtcDateTime,
                            MailboxEmail = mailbox.Email ?? "",
                            UserId = mailbox.UserId
                        };

                        await _ingestService.IngestAsync(metadata, folderName, attachmentList);

                        foreach (var att in attachmentList)
                            await att.Stream.DisposeAsync();
                        attachmentList = null;

                        success = true;
                        processed++;
                        await folder.AddFlagsAsync(uid, MailKit.MessageFlags.Seen, true, ct);
                        _logger.LogInformation("IMAP folder {Folder} processed MessageId={MessageId}.", folderName, messageId);
                        await _emailMoveService.MoveToProcessedFolderAsync("imap", mailbox.Email ?? "", messageId, folderName);
                    }
                    catch (Exception ex)
                    {
                        if (attachmentList != null)
                        {
                            foreach (var att in attachmentList)
                                await att.Stream.DisposeAsync();
                            attachmentList = null;
                        }
                        retries++;
                        _logger.LogWarning(ex, "IMAP process message failed, retry {Retry}/{Max}.", retries, maxRetries);
                        if (retries > maxRetries)
                            break;
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, retries)), ct);
                    }
                }
            }

            return processed;
        }
    }
}
