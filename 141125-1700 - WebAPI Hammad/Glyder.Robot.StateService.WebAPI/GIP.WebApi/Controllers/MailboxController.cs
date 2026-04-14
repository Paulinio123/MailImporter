using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.ViewModels.Dto.Request;
using GIP.WebApi.Helpers;

namespace GIP.WebApi.Controllers
{
    /// <summary>
    /// Unified mailbox folder settings (import + archive) for Gmail, Outlook, and IMAP.
    /// Import folder = source to read from; archive folder = where to move messages after processing.
    /// Use after connection to show modal and save user's folder selection.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class MailboxController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly ILogger<MailboxController> _logger;

        public MailboxController(DataContext db, ILogger<MailboxController> logger)
        {
            _db = db;
            _logger = logger;
        }

        /// <summary>
        /// Get folder settings for a mailbox. Call after fetching folders (e.g. GET api/outlook/folders/..., api/imap/folders/..., api/gmail/labels/...).
        /// </summary>
        [HttpGet("folder-settings")]
        public async Task<IActionResult> GetFolderSettings(
            [FromQuery] string type,
            [FromQuery] string userEmail)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(userEmail))
                return ApiErrorHelper.BadRequest("MissingParameters", "Type and user email are required. Provide both as query parameters.");

            var normalizedType = type.Trim().ToLowerInvariant();
            if (normalizedType != "gmail" && normalizedType != "outlook" && normalizedType != "imap")
                return ApiErrorHelper.BadRequest("InvalidType", "Type must be gmail, outlook, or imap.");

            var normalizedEmail = userEmail.Trim().ToLowerInvariant();
            var mailboxQuery = _db.MailBoxes
                .AsNoTracking()
                .Where(m => m.Type == normalizedType && m.Email == normalizedEmail);

            mailboxQuery = mailboxQuery.Where(m => m.UserId == effectiveUserId && m.AdministrationId == activeAdministrationId);

            var mailbox = await mailboxQuery.FirstOrDefaultAsync();

            // Fallback for alias/old casing mismatches from frontend:
            // if scoped user has exactly one mailbox for this provider, use it.
            if (mailbox == null)
            {
                mailbox = await _db.MailBoxes
                    .AsNoTracking()
                    .Where(m => m.Type == normalizedType && m.UserId == effectiveUserId && m.AdministrationId == activeAdministrationId)
                    .OrderByDescending(m => m.UpdatedAt == default ? m.CreatedAt : m.UpdatedAt)
                    .FirstOrDefaultAsync();
            }

            if (mailbox == null)
                return ApiErrorHelper.NotFound("MailboxNotFound", "No mailbox found for this account. Connect your email (Gmail, Outlook, or IMAP) first.");

            var importFolderId = GetSingleImportFolderId(mailbox);
            var archiveFolderId = mailbox.ProcessedFolderId;

            try
            {
                return Ok(new { importFolderId, archiveFolderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get folder settings failed for {Type} {Email}.", type, userEmail);
                return ApiErrorHelper.ServerError("ServerError", "Could not load folder settings. Please try again.", ex.Message);
            }
        }

        /// <summary>Returns the single selected import folder ID (from ImportFolderId or first of ImportFolderIds).</summary>
        private static string? GetSingleImportFolderId(GIP.Core.DataModels.Entities.MailBox mailbox)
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

        /// <summary>
        /// Save import and archive folder selection. When import folder is selected, archive folder is required (where processed messages are moved).
        /// </summary>
        [HttpPut("folder-settings")]
        public async Task<IActionResult> SaveFolderSettings(
            [FromQuery] string type,
            [FromQuery] string userEmail,
            [FromBody] MailboxFolderSettingsRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(userEmail))
                return ApiErrorHelper.BadRequest("MissingParameters", "Type and user email are required. Provide both as query parameters.");
            if (request == null)
                return ApiErrorHelper.BadRequest("MissingBody", "Request body is required. Send importFolderId and archiveFolderId.");

            var normalizedType = type.Trim().ToLowerInvariant();
            if (normalizedType != "gmail" && normalizedType != "outlook" && normalizedType != "imap")
                return ApiErrorHelper.BadRequest("InvalidType", "Type must be gmail, outlook, or imap.");

            var normalizedEmail = userEmail.Trim().ToLowerInvariant();
            var mailboxQuery = _db.MailBoxes
                .Where(m => m.Type == normalizedType && m.Email == normalizedEmail);

            mailboxQuery = mailboxQuery.Where(m => m.UserId == effectiveUserId && m.AdministrationId == activeAdministrationId);

            var mailbox = await mailboxQuery.FirstOrDefaultAsync();

            if (mailbox == null)
            {
                mailbox = await _db.MailBoxes
                    .Where(m => m.Type == normalizedType && m.UserId == effectiveUserId && m.AdministrationId == activeAdministrationId)
                    .OrderByDescending(m => m.UpdatedAt == default ? m.CreatedAt : m.UpdatedAt)
                    .FirstOrDefaultAsync();
            }

            if (mailbox == null)
                return ApiErrorHelper.NotFound("MailboxNotFound", "No mailbox found for this account. Connect your email first.");

            var importId = string.IsNullOrWhiteSpace(request.ImportFolderId) ? null : request.ImportFolderId.Trim();
            var archiveId = string.IsNullOrWhiteSpace(request.ArchiveFolderId) ? null : request.ArchiveFolderId.Trim();

            if (importId != null && string.IsNullOrWhiteSpace(archiveId))
                return ApiErrorHelper.BadRequest("ArchiveRequired", "When you select an import folder, you must also select an archive folder. The archive folder is where processed emails will be moved. Choose or create a folder (e.g. \"Processed\") and select it as archive.");

            mailbox.ImportFolderId = importId;
            mailbox.ImportFolderIds = importId != null ? JsonSerializer.Serialize(new[] { importId }) : null;
            mailbox.ProcessedFolderId = archiveId;
            mailbox.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _db.SaveChangesAsync();
                return Ok(new { message = "Folder settings saved.", importFolderId = mailbox.ImportFolderId, archiveFolderId = mailbox.ProcessedFolderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Save folder settings failed for {Type} {Email}.", type, userEmail);
                return ApiErrorHelper.ServerError("SaveFailed", "Could not save folder settings. Please try again. If it keeps failing, reconnect your email.", ex.Message);
            }
        }

        /// <summary>
        /// Disconnect provider connection(s) for the currently scoped administration.
        /// This allows switching from one provider to another (e.g., Gmail -> Outlook).
        /// </summary>
        [Authorize]
        [HttpDelete("connection")]
        public async Task<IActionResult> DisconnectProvider([FromQuery] string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                return ApiErrorHelper.BadRequest("MissingType", "Provider type is required (gmail, outlook, imap).");

            var normalizedType = type.Trim().ToLowerInvariant();
            if (normalizedType != "gmail" && normalizedType != "outlook" && normalizedType != "imap")
                return ApiErrorHelper.BadRequest("InvalidType", "Type must be gmail, outlook, or imap.");

            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailboxes = await _db.MailBoxes
                .Where(m => m.UserId == effectiveUserId && m.AdministrationId == activeAdministrationId && m.Type == normalizedType && m.Status == "active")
                .ToListAsync();

            if (mailboxes.Count == 0)
                return ApiErrorHelper.NotFound("MailboxNotFound", $"No active {normalizedType} connection found for this administration.");

            foreach (var mailbox in mailboxes)
            {
                mailbox.Status = "nonActive";
                mailbox.UpdatedAt = DateTime.UtcNow;
                mailbox.GmailAccessToken = null;
                mailbox.GmailRefreshToken = null;
                mailbox.GmailTokenExpiry = null;
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = $"{normalizedType} disconnected for current administration." });
        }

    }
}
