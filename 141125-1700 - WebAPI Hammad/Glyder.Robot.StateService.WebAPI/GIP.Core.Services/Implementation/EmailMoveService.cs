using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.Services.Gmail;

namespace GIP.Core.Services
{
    /// <summary>
    /// Moves emails to the mailbox's archive folder after invoice processing (import folder → process → move to archive).
    /// Outlook: Graph API move; Gmail: add label; IMAP: MailKit MoveTo.
    /// Destination is ProcessedFolderId (archive folder).
    /// </summary>
    public class EmailMoveService : IEmailMoveService
    {
        private readonly DataContext _db;
        private readonly OutlookEmailService _outlookEmailService;
        private readonly GmailEmailService _gmailEmailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailMoveService> _logger;

        public EmailMoveService(
            DataContext db,
            OutlookEmailService outlookEmailService,
            GmailEmailService gmailEmailService,
            IConfiguration configuration,
            ILogger<EmailMoveService> logger)
        {
            _db = db;
            _outlookEmailService = outlookEmailService;
            _gmailEmailService = gmailEmailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> MoveToProcessedFolderAsync(
            string mailboxType,
            string userEmail,
            string messageId,
            string? sourceFolderIdOrName = null)
        {
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(messageId))
                return true; // no-op

            var normalizedType = mailboxType?.Trim().ToLowerInvariant() ?? "";
            var normalizedEmail = userEmail.Trim().ToLowerInvariant();

            var mailbox = await _db.MailBoxes
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Type == normalizedType && m.Email == normalizedEmail);

            if (mailbox == null)
            {
                _logger.LogWarning("Mailbox not found for {Type} / {Email}.", normalizedType, normalizedEmail);
                return true;
            }

            // Archive folder: single folder where processed messages are moved (stored in ProcessedFolderId).
            var destinationId = mailbox.ProcessedFolderId;
            if (string.IsNullOrWhiteSpace(destinationId))
            {
                _logger.LogWarning("No archive/processed folder configured for {Email}. Save folder settings (import + archive) so processed emails are moved.", normalizedEmail);
                return true;
            }

            var importFolderId = GetResolvedImportFolderId(mailbox);
            if (!string.IsNullOrWhiteSpace(importFolderId))
            {
                bool isInImportFolder = normalizedType switch
                {
                    "outlook" => await IsOutlookMessageInFolderAsync(normalizedEmail, messageId, importFolderId),
                    "gmail" => await IsGmailMessageInFolderAsync(mailbox, messageId, importFolderId),
                    "imap" => IsImapMessageInFolder(sourceFolderIdOrName, importFolderId),
                    _ => true
                };
                if (!isInImportFolder)
                {
                    _logger.LogDebug("Message {MessageId} not in selected import folder {ImportFolder}. Skip move to archive.", messageId, importFolderId);
                    return true;
                }
            }

            try
            {
                if (normalizedType == "outlook")
                    return await MoveOutlookAsync(normalizedEmail, messageId, destinationId);
                if (normalizedType == "gmail")
                    return await MoveGmailAsync(mailbox, messageId, destinationId, importFolderId);
                if (normalizedType == "imap")
                    return await MoveImapAsync(mailbox, messageId, sourceFolderIdOrName, destinationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Move to processed folder failed for {Type} {Email} message {MessageId}.", normalizedType, normalizedEmail, messageId);
                return false;
            }

            _logger.LogWarning("Unknown mailbox type: {Type}.", normalizedType);
            return true;
        }

        private static string? GetResolvedImportFolderId(DataModels.Entities.MailBox mailbox)
        {
            if (!string.IsNullOrWhiteSpace(mailbox.ImportFolderId))
                return mailbox.ImportFolderId.Trim();
            if (string.IsNullOrEmpty(mailbox.ImportFolderIds))
                return null;
            try
            {
                var arr = JsonSerializer.Deserialize<string[]>(mailbox.ImportFolderIds);
                return arr != null && arr.Length > 0 ? arr[0].Trim() : null;
            }
            catch { return null; }
        }

        private async Task<bool> IsOutlookMessageInFolderAsync(string userEmail, string messageId, string importFolderId)
        {
            var parentId = await _outlookEmailService.GetMessageParentFolderIdAsync(userEmail, messageId);
            return string.Equals(parentId, importFolderId, StringComparison.OrdinalIgnoreCase);
        }

        private async Task<bool> IsGmailMessageInFolderAsync(DataModels.Entities.MailBox mailbox, string messageId, string importFolderId)
        {
            var accessToken = await EnsureValidGmailTokenAsync(mailbox);
            if (string.IsNullOrEmpty(accessToken)) return false;
            var labelIds = await _gmailEmailService.GetMessageLabelIdsAsync(accessToken, messageId);
            return labelIds != null && labelIds.Any(l => string.Equals(l, importFolderId, StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsImapMessageInFolder(string? sourceFolderIdOrName, string importFolderId)
        {
            if (string.IsNullOrWhiteSpace(sourceFolderIdOrName)) return false;
            return string.Equals(sourceFolderIdOrName.Trim(), importFolderId, StringComparison.OrdinalIgnoreCase);
        }

        private async Task<bool> MoveOutlookAsync(string userEmail, string messageId, string destinationFolderId)
        {
            return await _outlookEmailService.MoveMessageToFolderAsync(userEmail, messageId, destinationFolderId);
        }

        /// <summary>Gmail system labels that cannot be used as archive (cannot be added to regular emails via API).</summary>
        private static readonly HashSet<string> GmailArchiveBlockedLabels = new(StringComparer.OrdinalIgnoreCase)
            { "CHAT", "SENT", "DRAFT", "TRASH", "SPAM" };

        private async Task<bool> MoveGmailAsync(DataModels.Entities.MailBox mailbox, string messageId, string archiveLabelId, string? importLabelIdToRemove)
        {
            if (GmailArchiveBlockedLabels.Contains(archiveLabelId?.Trim() ?? ""))
            {
                _logger.LogWarning(
                    "Gmail archive folder cannot be CHAT, SENT, DRAFT, TRASH, or SPAM. Choose a custom label (e.g. create ''Processed'' in Gmail) and set it as the archive folder. Current value: {Label}.",
                    archiveLabelId);
                return false;
            }
            var accessToken = await EnsureValidGmailTokenAsync(mailbox);
            if (string.IsNullOrEmpty(accessToken))
            {
                _logger.LogWarning("Could not get valid Gmail token for {Email}.", mailbox.Email);
                return false;
            }
            var addIds = new List<string> { archiveLabelId };
            var removeIds = !string.IsNullOrWhiteSpace(importLabelIdToRemove)
                ? new List<string> { importLabelIdToRemove.Trim() }
                : null;
            if (removeIds != null && removeIds.Count > 0)
            {
                var systemLabels = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "INBOX", "SENT", "DRAFT", "TRASH", "SPAM", "UNREAD", "STARRED", "IMPORTANT" };
                removeIds.RemoveAll(id => systemLabels.Contains(id));
                if (removeIds.Count == 0)
                    removeIds = null;
            }
            var ok = await _gmailEmailService.AddAndRemoveLabelsAsync(accessToken, messageId, addIds, removeIds);
            if (ok && removeIds != null)
                _logger.LogInformation("Gmail moved message {MessageId} from import to archive (added label, removed import label).", messageId);
            return ok;
        }

        private async Task<string?> EnsureValidGmailTokenAsync(DataModels.Entities.MailBox mailbox)
        {
            if (!string.IsNullOrEmpty(mailbox.GmailAccessToken) &&
                mailbox.GmailTokenExpiry.HasValue &&
                mailbox.GmailTokenExpiry.Value > DateTime.UtcNow.AddMinutes(5))
            {
                return mailbox.GmailAccessToken;
            }
            if (string.IsNullOrEmpty(mailbox.GmailRefreshToken) || string.IsNullOrEmpty(mailbox.ClientId) || string.IsNullOrEmpty(mailbox.ClientSecret))
                return null;

            var payload = new Dictionary<string, string>
            {
                { "client_id", mailbox.ClientId },
                { "client_secret", mailbox.ClientSecret },
                { "refresh_token", mailbox.GmailRefreshToken },
                { "grant_type", "refresh_token" }
            };

            using var http = new System.Net.Http.HttpClient();
            var response = await http.PostAsync("https://oauth2.googleapis.com/token",
                new System.Net.Http.FormUrlEncodedContent(payload));
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return null;

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var accessToken = root.TryGetProperty("access_token", out var at) ? at.GetString() : null;
            if (string.IsNullOrEmpty(accessToken))
                return null;

            var expiresIn = root.TryGetProperty("expires_in", out var ex) && ex.TryGetInt32(out var sec) ? sec : 3600;
            mailbox.GmailAccessToken = accessToken;
            mailbox.GmailTokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn);
            mailbox.UpdatedAt = DateTime.UtcNow;
            var dbMailbox = await _db.MailBoxes.FirstOrDefaultAsync(m => m.Id == mailbox.Id);
            if (dbMailbox != null)
            {
                dbMailbox.GmailAccessToken = accessToken;
                dbMailbox.GmailTokenExpiry = mailbox.GmailTokenExpiry;
                dbMailbox.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return accessToken;
        }

        private async Task<bool> MoveImapAsync(
            DataModels.Entities.MailBox mailbox,
            string messageId,
            string? sourceFolderName,
            string destinationFolderName)
        {
            if (string.IsNullOrEmpty(mailbox.ImapHost) || string.IsNullOrEmpty(mailbox.ImapUsername))
                return false;
            if (string.IsNullOrEmpty(sourceFolderName))
                sourceFolderName = "INBOX";

            var host = mailbox.ImapHost.Trim();
            var user = (mailbox.ImapUsername ?? mailbox.Email ?? "").Trim();
            var password = mailbox.ImapPassword ?? "";
            var port = mailbox.ImapPort ?? 993;
            var timeoutMs = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 30) * 1000;

            using var client = new ImapClient();
            client.Timeout = timeoutMs;
            await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(user, password);

            MailKit.Net.Imap.ImapFolder? sourceFolder = null;
            try
            {
                sourceFolder = await GetImapFolderByFullNameAsync(client, sourceFolderName) as MailKit.Net.Imap.ImapFolder;
                if (sourceFolder == null)
                {
                    _logger.LogWarning("IMAP source folder not found: {Folder}. Check that the folder name matches the server (e.g. INBOX/Invoices_In).", sourceFolderName);
                    return false;
                }

                await sourceFolder.OpenAsync(MailKit.FolderAccess.ReadWrite);

                // Search by Message-ID header
                var query = SearchQuery.HeaderContains("Message-Id", messageId);
                var uids = await sourceFolder.SearchAsync(query);
                if (uids == null || uids.Count == 0)
                {
                    _logger.LogDebug("IMAP message not found in folder {Folder} by Message-ID (may already be moved).", sourceFolderName);
                    return true; // already moved or not found - consider success
                }

                var destFolder = await GetImapFolderByFullNameAsync(client, destinationFolderName);

                if (destFolder == null)
                {
                    _logger.LogWarning("IMAP archive/processed folder not found: {Folder}. Ensure the folder exists on the server and folder-settings use the exact name (e.g. INBOX/Processed).", destinationFolderName);
                    return false;
                }

                var uidList = uids.ToList();
                try
                {
                    sourceFolder.MoveTo(uidList, destFolder);
                    _logger.LogInformation("IMAP moved {Count} message(s) to {Dest}.", uidList.Count, destinationFolderName);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "IMAP move to {Dest} failed. Many servers (e.g. Exchange) do not allow moving messages into Outbox. Use a different archive folder (e.g. create 'Processed' under INBOX).", destinationFolderName);
                    return false;
                }
            }
            finally
            {
                if (sourceFolder != null)
                    await sourceFolder.CloseAsync(false);
                await client.DisconnectAsync(true);
            }
        }

        /// <summary>
        /// Resolve IMAP folder by full name (e.g. INBOX, INBOX/Processed, Outbox).
        /// Tries under INBOX first, then top-level folders (e.g. Outbox, Sent) so archive can be any folder.
        /// </summary>
        private static async Task<MailKit.IMailFolder?> GetImapFolderByFullNameAsync(ImapClient client, string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return null;
            if (fullName.Equals("INBOX", StringComparison.OrdinalIgnoreCase))
                return client.Inbox;

            // 1) Try under INBOX: "INBOX.Processed", "INBOX/Processed", or "Processed" (child of INBOX)
            var parts = fullName.Split(new[] { '.', '/' }, StringSplitOptions.RemoveEmptyEntries);
            MailKit.IMailFolder? folder = client.Inbox;
            var start = parts.Length > 1 && parts[0].Equals("INBOX", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            try
            {
                for (var i = start; i < parts.Length; i++)
                {
                    folder = folder.GetSubfolder(parts[i]);
                    if (folder == null) break;
                }
                if (folder != null)
                    return folder;
            }
            catch
            {
                // not under INBOX, try top-level
            }

            // 2) Top-level folder (e.g. Outbox, Sent): match by FullName from server
            if (client.PersonalNamespaces.Count == 0)
                return null;
            var ns = client.PersonalNamespaces[0];
            var topLevel = await client.GetFoldersAsync(ns, MailKit.StatusItems.None, false);
            folder = topLevel.FirstOrDefault(f => f.FullName.Equals(fullName, StringComparison.OrdinalIgnoreCase));
            if (folder != null)
                return folder;
            folder = topLevel.FirstOrDefault(f => f.Name.Equals(fullName, StringComparison.OrdinalIgnoreCase));
            if (folder != null)
                return folder;
            // 3) Traverse path from top-level (e.g. "INBOX/Processed" when first segment is INBOX)
            if (parts.Length > 0)
            {
                var first = topLevel.FirstOrDefault(f =>
                    f.FullName.Equals(parts[0], StringComparison.OrdinalIgnoreCase) ||
                    f.Name.Equals(parts[0], StringComparison.OrdinalIgnoreCase));
                if (first != null)
                {
                    for (var i = 1; i < parts.Length; i++)
                    {
                        first = first.GetSubfolder(parts[i]);
                        if (first == null) return null;
                    }
                    return first;
                }
            }
            return null;
        }
    }
}
