using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MailKit.Net.Imap;
using MailKit.Security;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services;
using GIP.Core.ViewModels.Dto.Request;
using GIP.Core.ViewModels.Dto.Response;
using GIP.WebApi.Helpers;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GIP.WebApi.Controllers
{
    /// <summary>
    /// Register each user's IMAP/Exchange mailbox and trigger email fetch (like Gmail/Outlook).
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ImapController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly IImapFetchService _imapFetchService;
        private readonly ImapEmailService _imapEmailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImapController> _logger;

        public ImapController(
            DataContext db,
            IImapFetchService imapFetchService,
            ImapEmailService imapEmailService,
            IConfiguration configuration,
            ILogger<ImapController> logger)
        {
            _db = db;
            _imapFetchService = imapFetchService;
            _imapEmailService = imapEmailService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Register or update an IMAP mailbox for a user. Each user has their own Exchange server (host, username, password).
        /// The agent sends UserId (and MailboxEmail) when ingesting so emails are linked to the right user.
        /// </summary>
        [HttpPost("register-mailbox")]
        public async Task<IActionResult> RegisterMailbox([FromBody] ImapMailboxRegisterRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            if (request == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Request body is required.");
            if (string.IsNullOrWhiteSpace(request.MailboxEmail))
                return ApiErrorHelper.BadRequest("MailboxEmailRequired", "Mailbox email address is required.");

            var administrationGuard = await EnsureAdministrationConfiguredForConnectionAsync(effectiveUserId, activeAdministrationId);
            if (administrationGuard != null)
                return administrationGuard;

            var invalidImapCredentials = await ValidateImapCredentialsAsync(request);
            if (invalidImapCredentials != null)
                return invalidImapCredentials;

            var singleProviderError = await EnsureSingleProviderPerAdministrationAsync(effectiveUserId, activeAdministrationId, "imap");
            if (singleProviderError != null)
                return singleProviderError;

            var normalizedEmail = request.MailboxEmail.Trim().ToLowerInvariant();
            var mailbox = await _db.MailBoxes
                .FirstOrDefaultAsync(m =>
                    m.Type == "imap" &&
                    m.Email == normalizedEmail &&
                    m.UserId == effectiveUserId &&
                    m.AdministrationId == activeAdministrationId);

            if (mailbox != null)
            {
                mailbox.ImapHost = request.ImapHost?.Trim();
                mailbox.ImapPort = request.ImapPort ?? 993;
                mailbox.ImapUsername = request.ImapUsername?.Trim();
                mailbox.ImapPassword = request.ImapPassword;
                mailbox.AdministrationId = activeAdministrationId;
                mailbox.UpdatedAt = DateTime.UtcNow;
                mailbox.Status = "active";
                _db.MailBoxes.Update(mailbox);
            }
            else
            {
                var mailboxInUse = await _db.MailBoxes
                    .AsNoTracking()
                    .AnyAsync(m => m.Type == "imap" && m.Email == normalizedEmail && m.UserId != effectiveUserId);
                if (mailboxInUse)
                    return ApiErrorHelper.BadRequest("MailboxInUse", "This email is already registered for another administrator. Use a different mailbox or contact support.");

                mailbox = new MailBox
                {
                    Type = "imap",
                    ClientId = "",
                    ClientSecret = "",
                    Email = normalizedEmail,
                    UserId = effectiveUserId,
                    AdministrationId = activeAdministrationId,
                    Status = "active",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    ImapHost = request.ImapHost?.Trim(),
                    ImapPort = request.ImapPort ?? 993,
                    ImapUsername = request.ImapUsername?.Trim() ?? normalizedEmail,
                    ImapPassword = request.ImapPassword
                };
                await _db.MailBoxes.AddAsync(mailbox);
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = "IMAP mailbox registered.", mailboxId = mailbox.Id, userId = mailbox.UserId, email = mailbox.Email });
        }

        private async Task<IActionResult?> EnsureSingleProviderPerAdministrationAsync(Guid scopedUserId, int? activeAdministrationId, string requestedProvider)
        {
            var existingOtherProvider = await _db.MailBoxes
                .AsNoTracking()
                .Where(m =>
                    m.UserId == scopedUserId &&
                    m.AdministrationId == activeAdministrationId &&
                    m.Status == "active" &&
                    m.Type != requestedProvider)
                .Select(m => m.Type)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(existingOtherProvider))
                return null;

            return ApiErrorHelper.BadRequest(
                "ProviderAlreadyConnected",
                $"Only one provider can be connected per administration. Disconnect {existingOtherProvider} before connecting {requestedProvider}.");
        }

        private async Task<IActionResult?> EnsureAdministrationConfiguredForConnectionAsync(Guid scopedUserId, int? activeAdministrationId)
        {
            var organizationId = await _db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.Id == scopedUserId)
                .Select(u => u.OrganizationId)
                .FirstOrDefaultAsync();

            if (!organizationId.HasValue || organizationId.Value == Guid.Empty)
                return ApiErrorHelper.Forbidden("OrganizationNotFound", "No organization is associated with the current user.");

            if (!activeAdministrationId.HasValue)
                return ApiErrorHelper.BadRequest("AdministrationRequired", "Please create/select an administration in Organization Settings before connecting an email provider.");

            var administrationExists = await _db.OrganizationalSettings
                .AsNoTracking()
                .AnyAsync(s =>
                    s.Id == activeAdministrationId.Value &&
                    s.OrganizationId == organizationId.Value &&
                    s.DeletedAt == null &&
                    s.Status == "active");

            if (administrationExists)
                return null;

            return ApiErrorHelper.BadRequest(
                "AdministrationNotConfigured",
                "Selected administration is not configured in Organization Settings. Please create/update it first.");
        }

        private async Task<IActionResult?> ValidateImapCredentialsAsync(
            ImapMailboxRegisterRequest request,
            CancellationToken cancellationToken = default)
        {
            var host = request.ImapHost?.Trim();
            var username = (request.ImapUsername ?? request.MailboxEmail)?.Trim();
            var password = request.ImapPassword ?? string.Empty;
            var port = request.ImapPort ?? 993;

            if (string.IsNullOrWhiteSpace(host))
                return ApiErrorHelper.BadRequest("ImapHostRequired", "IMAP host is required.");
            if (string.IsNullOrWhiteSpace(username))
                return ApiErrorHelper.BadRequest("ImapUsernameRequired", "IMAP username is required.");
            if (string.IsNullOrWhiteSpace(password))
                return ApiErrorHelper.BadRequest("ImapPasswordRequired", "IMAP password is required.");

            try
            {
                using var client = new ImapClient();
                var connectTimeoutSeconds = _configuration.GetValue("ImapFetch:ConnectTimeoutSeconds", 30);
                client.Timeout = connectTimeoutSeconds * 1000;

                await client.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect, cancellationToken);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                await client.AuthenticateAsync(username, password, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "IMAP credential validation failed for {MailboxEmail} on host {ImapHost}", request.MailboxEmail, host);
                return ApiErrorHelper.BadRequest(
                    "InvalidCredentials",
                    "Invalid IMAP credentials. Please check host, port, username, and password.");
            }
        }

        /// <summary>
        /// List IMAP mailboxes for the current app (or filter by userId). Useful for admin or to get UserId by MailboxEmail.
        /// </summary>
        [HttpGet("mailboxes")]
        public async Task<IActionResult> GetMailboxes([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var query = _db.MailBoxes.AsNoTracking().Where(m =>
                m.Type == "imap" &&
                m.UserId == effectiveUserId &&
                m.AdministrationId == activeAdministrationId);
            var list = await query
                .Select(m => new { m.Id, m.UserId, m.Email, m.ImapHost, m.ImapPort, m.Status })
                .ToListAsync();
            return Ok(list);
        }

        /// <summary>
        /// Trigger IMAP fetch now (connect to Exchange, read unread from Invoices_In, Orders_In, OrderConfirmations_In, ingest).
        /// Optional: pass userId to fetch only that user's mailboxes, or mailboxId to fetch a single mailbox.
        /// </summary>
        [HttpPost("fetch")]
        public async Task<IActionResult> FetchNow([FromQuery] int? userId = null, [FromQuery] int? mailboxId = null, CancellationToken cancellationToken = default)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            if (mailboxId.HasValue)
            {
                var mailboxOwned = await _db.MailBoxes
                    .AsNoTracking()
                    .AnyAsync(m =>
                        m.Id == mailboxId.Value &&
                        m.Type == "imap" &&
                        m.UserId == effectiveUserId &&
                        m.AdministrationId == activeAdministrationId,
                        cancellationToken);
                if (!mailboxOwned)
                    return ApiErrorHelper.Forbidden("MailboxAccessDenied", "You do not have access to this mailbox.");
            }

            var result = await _imapFetchService.FetchAsync(effectiveUserId, mailboxId, cancellationToken);
            return Ok(new
            {
                mailboxesProcessed = result.MailboxesProcessed,
                messagesProcessed = result.MessagesProcessed,
                errors = result.Errors
            });
        }

        /// <summary>
        /// List all IMAP folders (including subfolders) for a mailbox, same as Outlook /folders and Gmail /labels.
        /// </summary>
        [HttpGet("folders/{userEmail}")]
        public async Task<IActionResult> GetFolders(string userEmail, CancellationToken cancellationToken = default)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetImapMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId, cancellationToken);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "IMAP is not connected for this account. Please register IMAP first.");

            try
            {
                var folders = await _imapEmailService.GetAllFoldersAsync(mailbox.Email, cancellationToken);

                // Save folders to database (like Outlook does)
                mailbox.Folders = JsonSerializer.Serialize(folders);
                mailbox.UpdatedAt = DateTime.UtcNow;
                _db.MailBoxes.Update(mailbox);
                await _db.SaveChangesAsync(cancellationToken);

                return Ok(folders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get IMAP folders failed for {Email}.", userEmail);
                return ApiErrorHelper.ServerError("LoadFoldersFailed", "Could not load IMAP folders. Check your server address, port, and login. If using Exchange, ensure IMAP is enabled and the server allows connections from this app.", ex.Message);
            }
        }

        /// <summary>
        /// Get emails from a specific IMAP folder, same as Outlook /emails/{userEmail}/{folderId} and Gmail /emails/{userEmail}/{labelId}.
        /// Supports folder names with slashes using catch-all route parameter.
        /// </summary>
        [HttpGet("emails/{userEmail}/{*folderName}")]
        public async Task<IActionResult> GetEmails(
            string userEmail,
            string folderName,
            [FromQuery] int top = 20,
            CancellationToken cancellationToken = default)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetImapMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId, cancellationToken);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "IMAP is not connected for this account. Please register IMAP first.");

            try
            {
                folderName = Uri.UnescapeDataString(folderName);
                var emails = await _imapEmailService.GetEmailsByFolderAsync(mailbox.Email, folderName, top, cancellationToken);
                var baseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');

                // Return safe emails (no Base64Content in response, similar to Outlook)
                var safeEmails = emails.Select(e => new
                {
                    e.Id,
                    e.Subject,
                    e.From,
                    e.Message,
                    e.ReceivedAt,
                    Attachments = e.Attachments.Select(a => new
                    {
                        a.Id,
                        a.Name,
                        a.ContentType,
                        a.Size,
                        a.IsInline
                        // Base64Content intentionally excluded for security
                    }).ToList()
                }).ToList();

                return Ok(safeEmails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get IMAP emails failed for {Email} folder {Folder}.", userEmail, folderName);
                return ApiErrorHelper.ServerError("LoadEmailsFailed", "Could not load emails from this folder. Check the folder name and your IMAP connection. Try again or re-enter your server settings.", ex.Message);
            }
        }

        /// <summary>
        /// Get a specific email by message ID (UniqueId), same pattern as Outlook/Gmail.
        /// </summary>
        [HttpGet("email/{userEmail}/{folderName}/{messageId}")]
        public async Task<IActionResult> GetEmail(
            string userEmail,
            string folderName,
            string messageId,
            CancellationToken cancellationToken = default)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetImapMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId, cancellationToken);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "IMAP is not connected for this account. Please register IMAP first.");

            try
            {
                folderName = Uri.UnescapeDataString(folderName);
                var email = await _imapEmailService.GetEmailAsync(mailbox.Email, folderName, messageId, cancellationToken);
                if (email == null)
                    return ApiErrorHelper.NotFound("EmailNotFound", "This email was not found in the selected folder. It may have been moved or deleted.");

                var baseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');
                var safeEmail = new
                {
                    email.Id,
                    email.Subject,
                    email.From,
                    email.Message,
                    email.ReceivedAt,
                    Attachments = email.Attachments.Select(a => new
                    {
                        a.Id,
                        a.Name,
                        a.ContentType,
                        a.Size,
                        a.IsInline
                    }).ToList()
                };

                return Ok(safeEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get IMAP email failed for {Email} folder {Folder} message {MessageId}.", userEmail, folderName, messageId);
                return ApiErrorHelper.ServerError("LoadEmailFailed", "Could not load this email. Please try again.", ex.Message);
            }
        }

        /// <summary>
        /// Download an attachment from an email, same pattern as Outlook /attachment/{userEmail}/{messageId}/{attachmentId}.
        /// </summary>
        [HttpGet("attachment/{userEmail}/{folderName}/{messageId}/{attachmentIndex}")]
        public async Task<IActionResult> GetAttachment(
            string userEmail,
            string folderName,
            string messageId,
            int attachmentIndex,
            CancellationToken cancellationToken = default)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetImapMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId, cancellationToken);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "IMAP is not connected for this account. Please register IMAP first.");

            try
            {
                folderName = Uri.UnescapeDataString(folderName);
                var result = await _imapEmailService.GetAttachmentAsync(mailbox.Email, folderName, messageId, attachmentIndex, cancellationToken);
                if (result == null)
                    return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");

                var (stream, contentType, fileName) = result.Value;
                return File(stream, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get IMAP attachment failed for {Email} message {MessageId} index {Index}.", userEmail, messageId, attachmentIndex);
                return ApiErrorHelper.ServerError("LoadAttachmentFailed", "Could not download this attachment. Please try again.", ex.Message);
            }
        }

        private async Task<MailBox?> GetImapMailboxForScopedUserAsync(string userEmail, Guid scopedUserId, int? activeAdministrationId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userEmail))
                return null;

            var normalizedEmail = userEmail.Trim().ToLowerInvariant();

            var mailbox = await _db.MailBoxes
                .FirstOrDefaultAsync(m =>
                    m.Type == "imap" &&
                    m.UserId == scopedUserId &&
                    m.AdministrationId == activeAdministrationId &&
                    m.Status == "active" &&
                    m.Email == normalizedEmail,
                    cancellationToken);

            if (mailbox != null)
                return mailbox;

            // Email aliases/casing can differ between profile and connected mailbox.
            // In that case, use the latest active IMAP mailbox for this administration scope.
            return await _db.MailBoxes
                .Where(m =>
                    m.Type == "imap" &&
                    m.UserId == scopedUserId &&
                    m.AdministrationId == activeAdministrationId &&
                    m.Status == "active")
                .OrderByDescending(m => m.UpdatedAt == default ? m.CreatedAt : m.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
