using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services;
using GIP.Core.ViewModels.Dto.Request;
using GIP.Core.ViewModels.Dto.Response;
using GIP.WebApi.Helpers;
using GIP.WebApi.Hubs;
using System.Text.Json;

namespace GIP.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class OutlookController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly OutlookEmailService _emailService;
        private readonly IServiceProvider _serviceProvider;
        private readonly OutlookWebhookService _webhookService;
        private readonly ILogger<OutlookController> _logger;
        private readonly IConfiguration _configuration;

        public OutlookController(
            DataContext db,
            OutlookEmailService emailService,
            IServiceProvider serviceProvider,
            OutlookWebhookService webhookService,
            ILogger<OutlookController> logger,
            IConfiguration configuration)
        {
            _db = db;
            _emailService = emailService;
            _serviceProvider = serviceProvider;
            _webhookService = webhookService;
            _logger = logger;
            _configuration = configuration;
        }

        // ------------------- CREDENTIALS -------------------

        //[HttpPost("set-credentials")]
        //public async Task<IActionResult> SetCredentials([FromBody] OutlookCredentialsRequest request)
        //{
        //    _emailService.SetOutlookCredentials(request);
        //    //var creds = _emailService.GetCredentialsForUser(request.UserEmail);
        //    var token = await _emailService.GetAccessTokenAsync(creds);
        //    //await _webhookService.CreateSubscriptionAsync(token, request.UserEmail);
        //    return Ok($"✅ Credentials set and subscription created for {request.UserEmail}");
        //}
        [HttpPost("set-credentials")]
        public async Task<IActionResult> SetCredentials([FromBody] OutlookCredentialsRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.UserEmail))
                    return ApiErrorHelper.BadRequest("InvalidRequest", "User email is required.");

                var administrationGuard = await EnsureAdministrationConfiguredForConnectionAsync(effectiveUserId, activeAdministrationId);
                if (administrationGuard != null)
                    return administrationGuard;

                var singleProviderError = await EnsureSingleProviderPerAdministrationAsync(effectiveUserId, activeAdministrationId, "outlook");
                if (singleProviderError != null)
                    return singleProviderError;

                var normalizedEmail = request.UserEmail.Trim().ToLowerInvariant();
                request.UserEmail = normalizedEmail;

                // 1️⃣ Verify credentials first (do NOT cache/save before verification)
                var token = await _emailService.GetAccessTokenAsync(request);

                // 2️⃣ Create or update subscription immediately
                await _webhookService.CreateOrUpdateSubscriptionAsync(token, request.UserEmail);

                // 3️⃣ Persist credentials in MailBox only after successful verification
                // Check if mailbox already exists for this email
                var existingMailbox = await _db.MailBoxes
                    .FirstOrDefaultAsync(m =>
                        m.Email == normalizedEmail &&
                        m.Type == "outlook" &&
                        m.UserId == effectiveUserId &&
                        m.AdministrationId == activeAdministrationId);

                if (existingMailbox != null)
                {
                    // Update existing mailbox info
                    existingMailbox.ClientId = request.ClientId;
                    existingMailbox.ClientSecret = request.ClientSecret;
                    existingMailbox.TenantId = request.TenantId;
                    existingMailbox.AdministrationId = activeAdministrationId;
                    existingMailbox.Status = "active";
                    existingMailbox.UpdatedAt = DateTime.UtcNow;
                    _db.MailBoxes.Update(existingMailbox);
                }
                else
                {
                    var mailboxInUse = await _db.MailBoxes
                        .AsNoTracking()
                        .AnyAsync(m => m.Email == normalizedEmail && m.Type == "outlook" && m.UserId != effectiveUserId);
                    if (mailboxInUse)
                        return ApiErrorHelper.BadRequest("MailboxInUse", "This Outlook account is already connected to another administrator.");

                    // Create new mailbox entry
                    var mailbox = new MailBox
                    {
                        Type = "outlook",
                        ClientId = request.ClientId,
                        ClientSecret = request.ClientSecret,
                        TenantId = request.TenantId,
                        Email = normalizedEmail,
                        AdministrationId = activeAdministrationId,
                        CreatedAt = DateTime.UtcNow,
                        Status = "active",
                        UserId = effectiveUserId
                    };

                    await _db.MailBoxes.AddAsync(mailbox);
                }

                await _db.SaveChangesAsync();
                // 4️⃣ Cache in-memory only after DB save succeeded
                _emailService.SetOutlookCredentials(request);

                return Ok($"✅ Credentials set and subscription created/updated for {normalizedEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting Outlook credentials or creating subscription.");

                var message = ex.Message ?? string.Empty;
                var isCredentialError =
                    message.Contains("AADSTS", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("invalid_client", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("invalid_grant", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("unauthorized_client", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("authentication", StringComparison.OrdinalIgnoreCase) ||
                    message.Contains("invalid tenant", StringComparison.OrdinalIgnoreCase);

                if (isCredentialError)
                {
                    return ApiErrorHelper.BadRequest(
                        "InvalidCredentials",
                        "Invalid Outlook credentials. Please check client ID, tenant ID, client secret, and mailbox email.");
                }

                return ApiErrorHelper.ServerError(
                    "ConnectOutlookFailed",
                    "Failed to connect Outlook. Please try again.",
                    ex.Message);
            }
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


        // ------------------- MAILBOX DATA -------------------

        [HttpGet("folders/{userPrincipalName}")]
        public async Task<IActionResult> GetFolders(string userPrincipalName)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            try
            {
                var mailbox = await GetOutlookMailboxForScopedUserAsync(userPrincipalName, effectiveUserId, activeAdministrationId);
                if (mailbox == null)
                    return ApiErrorHelper.BadRequest("NotAuthorized", "Outlook is not connected for this account.");

                var folders = await _emailService.GetAllMailFoldersAsync(mailbox.Email);
                mailbox.Folders = JsonSerializer.Serialize(folders);
                mailbox.UpdatedAt = DateTime.UtcNow;
                _db.MailBoxes.Update(mailbox);
                await _db.SaveChangesAsync();

                return Ok(folders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Outlook folders failed for {User}.", userPrincipalName);
                return ApiErrorHelper.ServerError("LoadFoldersFailed", "Could not load Outlook folders. Check that Outlook is connected and you have permission to read folders. Try reconnecting if it keeps failing.", ex.Message);
            }
        }

        [HttpGet("emails/{userPrincipalName}/{folderId}")]
        public async Task<IActionResult> GetEmails(
            string userPrincipalName,
            string folderId,
            [FromQuery] int top = 20,
            [FromQuery] bool unprocessedOnly = false)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetOutlookMailboxForScopedUserAsync(userPrincipalName, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "Outlook is not connected for this account.");

            folderId = System.Web.HttpUtility.UrlDecode(folderId);

            // Folders and mails can be fetched as-is for browsing,
            // but only the configured import folder is persisted/processed by AI.
            bool processForAi = true;
            var importFolderId = mailbox.ImportFolderId?.Trim();
            if (!string.IsNullOrWhiteSpace(importFolderId) &&
                !string.Equals(importFolderId, folderId, StringComparison.OrdinalIgnoreCase))
            {
                processForAi = false;
            }

            try
            {
                var emails = await _emailService.GetEmailsByFolderAsync(mailbox.Email, folderId, top, processForAi);

                var baseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');

                var filtered = emails.Where(e => e.Attachments != null && e.Attachments.Any()).ToList();

                if (unprocessedOnly && filtered.Count > 0)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                    var processedMessageIds = await db.OutlookEmails
                        .Where(e => e.UserEmail == mailbox.Email && db.Invoices.Any(i => i.EmailId == e.Id && i.EmailType == "outlook" && (i.InvoiceItemsJson != null || i.HeaderInfoJson != null)))
                        .Select(e => e.MessageId)
                        .ToListAsync();
                    var processedSet = new HashSet<string>(processedMessageIds, StringComparer.OrdinalIgnoreCase);
                    filtered = filtered.Where(e => e.Id != null && !processedSet.Contains(e.Id)).ToList();
                }

                var safeEmails = filtered.Select(e => new
                {
                    e.Id,
                    e.Subject,
                    e.From,
                    e.Message,
                    e.ReceivedAt,
                    e.SentAt,
                    Attachments = e.Attachments.Select(a => new
                    {
                        a.Id,
                        a.Name,
                        a.ContentType,
                        a.Size,
                        FileUrl = string.IsNullOrEmpty(a.FileUrl) ? a.FileUrl : (baseUrl + (a.FileUrl.StartsWith("/") ? a.FileUrl : "/" + a.FileUrl)),
                        a.IsInline
                    }).ToList()
                }).ToList();

                return Ok(safeEmails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Outlook emails failed for {User} folder {FolderId}.", userPrincipalName, folderId);
                return ApiErrorHelper.ServerError("LoadEmailsFailed", "Could not load emails from this folder. Check that Outlook is connected and the folder exists. Try again or reconnect Outlook.", ex.Message);
            }
        }


        // ------------------- All Mails (Invoice Emails Only) -------------------
        [HttpGet("all-emails/{userEmail}")]
        public async Task<IActionResult> GetAllEmails(string userEmail)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetOutlookMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "Outlook is not connected for this account.");

            var baseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');

            // ✅ Only return emails with PDF attachments (invoice emails)
            // Use EF.Functions.Like so the predicate translates to SQL (EndsWith/Contains with StringComparison can fail in correlated Any())
            var emails = await _db.OutlookEmails
                .Include(e => e.OutlookAttachments)
                .Where(e => e.UserEmail == mailbox.Email &&
                    e.OutlookAttachments.Any(a =>
                        (a.Name != null && EF.Functions.Like(a.Name, "%.pdf")) ||
                        (a.ContentType != null && EF.Functions.Like(a.ContentType, "%pdf%"))
                    ))
                .OrderByDescending(e => e.ReceivedDateTime)
                .Select(e => new
                {
                    e.Id,
                    e.Subject,
                    e.From,
                    e.ReceivedDateTime,
                    Attachments = e.OutlookAttachments.Select(a => new
                    {
                        a.Id,
                        a.Name,
                        a.ContentType,
                        a.Size,
                        Url = string.IsNullOrEmpty(a.FileUrl) ? a.FileUrl : (baseUrl + (a.FileUrl.StartsWith("/") ? a.FileUrl : "/" + a.FileUrl)),
                        DownloadUrl = $"/api/Outlook/attachment/by-id/{Uri.EscapeDataString(userEmail)}/{e.Id}/{a.Id}"
                    })
                })
                .ToListAsync();

            return Ok(emails);
        }

        // ------------------- ATTACHMENT DOWNLOAD -------------------

        /// <summary>
        /// Get attachment by our DB email id and attachment id (same pattern as IMAP).
        /// Use this when listing comes from our DB (e.g. all-emails). Serves file from stored path.
        /// </summary>
        [HttpGet("attachment/by-id/{userEmail}/{emailId}/{attachmentId}")]
        public async Task<IActionResult> GetAttachmentById(string userEmail, int emailId, int attachmentId)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            userEmail = System.Web.HttpUtility.UrlDecode(userEmail) ?? userEmail;
            if (string.IsNullOrEmpty(userEmail))
                return BadRequest("userEmail is required.");

            var mailbox = await GetOutlookMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");

            var attachment = await _db.OutlookAttachments
                .AsNoTracking()
                .Include(a => a.OutlookEmailEntity)
                .FirstOrDefaultAsync(a => a.Id == attachmentId && a.OutlookEmailEntityId == emailId);

            if (attachment?.OutlookEmailEntity == null)
                return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");

            if (!string.Equals(attachment.OutlookEmailEntity.UserEmail, mailbox.Email, StringComparison.OrdinalIgnoreCase))
                return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");

            if (string.IsNullOrEmpty(attachment.FileUrl))
                return ApiErrorHelper.NotFound("AttachmentNotFound", "Attachment file path is not available.");

            var filePath = ResolveAttachmentPath(attachment.FileUrl);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                _logger.LogWarning("Outlook attachment file not found on disk: {FileUrl} -> {Path}", attachment.FileUrl, filePath);
                return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");
            }

            var contentType = string.IsNullOrEmpty(attachment.ContentType) ? "application/octet-stream" : attachment.ContentType;
            var fileName = string.IsNullOrEmpty(attachment.Name) ? "attachment" : attachment.Name;
            return PhysicalFile(filePath, contentType, fileName);
        }

        /// <summary>
        /// Get attachment by user email, Graph message id, and Graph attachment id.
        /// Used when frontend has message/attachment ids from Microsoft Graph.
        /// </summary>
        [HttpGet("attachment/{userEmail}/{messageId}/{attachmentId}")]
        public async Task<IActionResult> GetAttachment(
            string userEmail,
            string messageId,
            string attachmentId)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            userEmail = System.Web.HttpUtility.UrlDecode(userEmail) ?? userEmail;
            messageId = System.Web.HttpUtility.UrlDecode(messageId) ?? messageId;
            attachmentId = System.Web.HttpUtility.UrlDecode(attachmentId) ?? attachmentId;

            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(messageId) || string.IsNullOrEmpty(attachmentId))
                return BadRequest("userEmail, messageId, and attachmentId are required.");

            var mailbox = await GetOutlookMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");

            var result = await _emailService.GetAttachmentAsync(mailbox.Email, messageId, attachmentId);
            if (result == null)
                return ApiErrorHelper.NotFound("AttachmentNotFound", "This attachment was not found. The file may have been moved or deleted.");

            var (content, contentType, fileName) = result.Value;
            return File(content, contentType, fileName);
        }

        private static string ResolveAttachmentPath(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return string.Empty;
            if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri))
            {
                var urlPath = uri.AbsolutePath.TrimStart('/');
                var relativePath = urlPath.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase) ? urlPath.Substring("attachments/".Length) : urlPath;
                var pathSegments = relativePath.Split('/');
                var decodedSegments = pathSegments.Select(segment => Uri.UnescapeDataString(segment)).ToArray();
                return Path.Combine(new[] { Directory.GetCurrentDirectory(), "Attachments" }.Concat(decodedSegments).ToArray());
            }
            var rel = fileUrl.TrimStart('/');
            if (rel.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase)) rel = rel.Substring("attachments/".Length);
            var segs = rel.Split('/').Select(s => Uri.UnescapeDataString(s)).ToArray();
            return Path.Combine(new[] { Directory.GetCurrentDirectory(), "Attachments" }.Concat(segs).ToArray());
        }

        /// <summary>
        /// Proxy download from a Microsoft Graph attachment URL (e.g. .../attachments/{id}/$value).
        /// Adds Bearer token for the given user and streams the response.
        /// </summary>
        [HttpGet("download-attachment")]
        public async Task<IActionResult> DownloadAttachmentByUrl([FromQuery] string url, [FromQuery] string userEmail)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(userEmail))
                return BadRequest("url and userEmail are required.");

            if (!url.StartsWith("https://graph.microsoft.com/", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only Microsoft Graph URLs are allowed.");

            var mailbox = await GetOutlookMailboxForScopedUserAsync(userEmail, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return Unauthorized("Credentials not found for this user.");

            var creds = _emailService.GetCredentialsForUser(mailbox.Email);
            if (creds == null)
                return Unauthorized("Credentials not found for this user.");
            var token = await _emailService.GetAccessTokenAsync(creds);
            if (string.IsNullOrEmpty(token))
                return Unauthorized("Could not get access token.");

            try
            {
                using var http = new System.Net.Http.HttpClient();
                var req = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, url);
                req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                var res = await http.SendAsync(req);
                if (!res.IsSuccessStatusCode)
                    return StatusCode((int)res.StatusCode, "Failed to fetch attachment from Microsoft Graph.");
                var contentType = res.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
                var bytes = await res.Content.ReadAsByteArrayAsync();
                var fileName = "attachment";
                if (res.Content.Headers.ContentDisposition?.FileName != null)
                    fileName = res.Content.Headers.ContentDisposition.FileName.Trim('"');
                return File(bytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DownloadAttachmentByUrl failed for {UserEmail}", userEmail);
                return StatusCode(500, "Failed to download attachment.");
            }
        }

        // ------------------- WEBHOOK -------------------

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> ReceiveWebhook()
        {
            try
            {
                // ✅ Microsoft Graph validation token (first call)
                if (Request.Query.TryGetValue("validationToken", out var validationToken))
                    return Content(validationToken, "text/plain");

                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();
                Console.WriteLine($"📩 Webhook body received: {body.Length} chars");

                if (!string.IsNullOrEmpty(body))
                    await ProcessWebhook(body);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Webhook receive error: {ex.Message}");
                return Ok();
            }
        }

        // ------------------- WEBHOOK PROCESSING -------------------

        private async System.Threading.Tasks.Task ProcessWebhook(string body)
        {
            try
            {
                using var json = JsonDocument.Parse(body);
                if (!json.RootElement.TryGetProperty("value", out var notifications))
                    return;

                foreach (var notif in notifications.EnumerateArray())
                {
                    if (!notif.TryGetProperty("resourceData", out var resourceData))
                        continue;

                    var messageId = resourceData.GetProperty("id").GetString();
                    var clientState = notif.GetProperty("clientState").GetString();

                    if (string.IsNullOrEmpty(messageId) || string.IsNullOrEmpty(clientState))
                        continue;

                    Console.WriteLine($"📨 New mail detected for {clientState}: {messageId}");

                    using var scope = _serviceProvider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                    var emailService = scope.ServiceProvider.GetRequiredService<OutlookEmailService>();

                    // ✅ Step 1: Thread-safe duplication check
                    var existingEmail = await db.OutlookEmails
                        .Include(e => e.OutlookAttachments)
                        .FirstOrDefaultAsync(e => e.MessageId == messageId);
                    
                    if (existingEmail != null)
                    {
                        // Only process/move if the message is in the user's import folder
                        var mailboxForExisting = await db.MailBoxes
                            .AsNoTracking()
                            .FirstOrDefaultAsync(m => m.Type == "outlook" && m.Email == clientState);
                        var importIdForExisting = mailboxForExisting?.ImportFolderId?.Trim();
                        if (!string.IsNullOrWhiteSpace(importIdForExisting))
                        {
                            var parentId = await emailService.GetMessageParentFolderIdAsync(clientState, messageId);
                            if (string.IsNullOrEmpty(parentId) || !string.Equals(importIdForExisting, parentId, StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine($"⛔ Existing email {messageId} not in import folder, skipping.");
                                continue;
                            }
                        }
                        Console.WriteLine($"⚠️ Email {messageId} already exists, checking for unprocessed invoices...");
                        await ProcessInvoicesForExistingOutlookEmail(existingEmail, clientState, scope);
                        continue;
                    }

                    // ✅ Step 2: Fetch email from Microsoft Graph
                    var email = await emailService.GetEmailByIdAsync(clientState, messageId);
                    if (email == null)
                    {
                        Console.WriteLine("⚠️ Failed to fetch email content.");
                        continue;
                    }

                    // ✅ Step 2.2: Only process emails that are in the user-selected import folder
                    var mailbox = await db.MailBoxes
                        .AsNoTracking()
                        .FirstOrDefaultAsync(m => m.Type == "outlook" && m.Email == clientState);
                    var importFolderId = mailbox?.ImportFolderId?.Trim();
                    if (!string.IsNullOrWhiteSpace(importFolderId))
                    {
                        var parentFolderId = await emailService.GetMessageParentFolderIdAsync(clientState, messageId);
                        if (string.IsNullOrEmpty(parentFolderId) || !string.Equals(importFolderId, parentFolderId, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"⛔ Skipping email not in import folder: {email.Subject} (folder {parentFolderId ?? "?"})");
                            continue;
                        }
                    }

                    // ✅ Step 2.5: Check if email is likely an invoice BEFORE saving
                    var detectionService = scope.ServiceProvider.GetService<InvoiceDetectionService>();
                    if (detectionService != null)
                    {
                        // Check if any PDF/XML attachment suggests it's an invoice
                        bool isLikelyInvoice = email.Attachments != null && 
                            email.Attachments.Any(att => 
                                (att.Name?.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) == true ||
                                 att.Name?.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) == true) &&
                                detectionService.IsLikelyInvoice(
                                    email.Subject, 
                                    email.From, 
                                    att.Name
                                )
                            );

                        if (!isLikelyInvoice)
                        {
                            Console.WriteLine($"⛔ Skipping non-invoice email: {email.Subject}");
                            Console.WriteLine($"   💡 This email didn't match invoice patterns. If this is actually an invoice, check subject/filename patterns in appsettings.json");
                            continue; // Skip this email - don't save it
                        }

                        Console.WriteLine($"✅ Invoice email detected: {email.Subject}");
                    }
                    else
                    {
                        // If detection service is not available, log a warning but continue processing
                        Console.WriteLine($"⚠️ InvoiceDetectionService not available - processing email anyway: {email.Subject}");
                    }

                    // ✅ Step 3: Save new email and all attachments to DB (OutlookAttachments table)
                    var entity = new OutlookEmailEntity
                    {
                        Subject = email.Subject ?? "",
                        From = email.From ?? "",
                        ReceivedDateTime = email.ReceivedAt ?? DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow,
                        UserEmail = clientState,
                        MessageId = messageId,
                        OutlookAttachments = new List<OutlookAttachmentEntity>()
                    };

                    var helper = scope.ServiceProvider.GetRequiredService<AttachmentHelper>();

                    foreach (var att in email.Attachments ?? new List<AttachmentDto>())
                    {
                        if (string.IsNullOrEmpty(att.Name))
                            continue;

                        bool alreadyExists = await db.OutlookAttachments
                            .AnyAsync(a => a.Name == att.Name && a.OutlookEmailEntity.MessageId == messageId);
                        if (alreadyExists)
                            continue;

                        string fileUrl;
                        if (!string.IsNullOrEmpty(att.Base64Content))
                            fileUrl = await helper.SaveAttachmentToFileAsync(clientState, att.Name, att.Base64Content);
                        else
                            fileUrl = att.FileUrl ?? "";

                        entity.OutlookAttachments.Add(new OutlookAttachmentEntity
                        {
                            Name = att.Name,
                            ContentType = att.ContentType ?? "application/octet-stream",
                            Base64Content = "",
                            FileUrl = fileUrl,
                            Size = att.Size
                        });
                    }

                    try
                    {
                        db.OutlookEmails.Add(entity);
                        await db.SaveChangesAsync();
                        Console.WriteLine($"✅ Email saved in DB: {email.Subject}");

                        // ✅ Get the email back from DB (with attachments)
                        var savedEmail = await db.OutlookEmails
                            .Include(e => e.OutlookAttachments)
                            .FirstOrDefaultAsync(e => e.Id == entity.Id);

                        if (savedEmail == null)
                        {
                            Console.WriteLine("⚠️ Saved email not found in DB.");
                            return;
                        }

                        // ✅ Prepare attachments data
                        var attachmentData = savedEmail.OutlookAttachments
                            .Select(a => new
                            {
                                a.Name,
                                a.ContentType,
                                a.Size,
                                Url = a.FileUrl
                            }).ToList();

                        // ✅ Send email to frontend using SignalR
                        var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<OutlookEmailHub>>();
                        await hubContext.Clients.All.SendAsync("ReceiveEmail", new
                        {
                            Id = savedEmail.Id,
                            Subject = savedEmail.Subject,
                            From = savedEmail.From,
                            ReceivedDateTime = savedEmail.ReceivedDateTime,
                            Attachments = attachmentData
                        });

                        Console.WriteLine("📩 Email sent to frontend via SignalR.");

                        // ✅ Process PDF attachments for invoice extraction (async, non-blocking)
                        var invoiceService = scope.ServiceProvider.GetService<InvoiceProcessingService>();
                        if (invoiceService != null && savedEmail.OutlookAttachments.Any(a => 
                            a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
                        {
                            foreach (var attachment in savedEmail.OutlookAttachments.Where(a => 
                                a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
                            {
                                if (!string.IsNullOrEmpty(attachment.FileUrl))
                                {
                                    // Extract file path from URL (FileUrl is like: http://localhost:5271/attachments/user@email.com/filename.pdf)
                                    string filePath;
                                    if (Uri.TryCreate(attachment.FileUrl, UriKind.Absolute, out var uri))
                                    {
                                        // Extract the path part from URL (e.g., /attachments/user@email.com/filename.pdf)
                                        var urlPath = uri.AbsolutePath.TrimStart('/');
                                        // Remove 'attachments/' prefix if present, then combine with current directory
                                        var relativePath = urlPath.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase) 
                                            ? urlPath.Substring("attachments/".Length) 
                                            : urlPath;
                                        filePath = Path.Combine(Directory.GetCurrentDirectory(), "Attachments", relativePath);
                                    }
                                    else
                                    {
                                        // Fallback: treat as relative path
                                        filePath = Path.Combine(
                                            Directory.GetCurrentDirectory(),
                                            "Attachments",
                                            clientState,
                                            Path.GetFileName(attachment.FileUrl)
                                        );
                                    }

                                    if (System.IO.File.Exists(filePath))
                                    {
                                        // Capture email metadata for invoice detection
                                        var emailSubject = savedEmail.Subject;
                                        var senderEmail = savedEmail.From;
                                        var attachmentName = attachment.Name;

                                        Console.WriteLine($"   📄 File found at: {filePath}");
                                        Console.WriteLine($"   📏 File size: {new FileInfo(filePath).Length} bytes");

                                        // Process invoice asynchronously with its own scope (don't block email saving)
                                        _ = System.Threading.Tasks.Task.Run(async () =>
                                        {
                                            try
                                            {
                                                // Create a new scope for invoice processing to avoid scope disposal issues
                                                using var invoiceScope = _serviceProvider.CreateScope();
                                                var invoiceProcessingService = invoiceScope.ServiceProvider.GetRequiredService<InvoiceProcessingService>();
                                                
                                                Console.WriteLine($"🔄 Starting invoice processing for attachment: {attachmentName} (EmailId: {savedEmail.Id}, AttachmentId: {attachment.Id})");
                                                
                                                var result = await invoiceProcessingService.ProcessInvoiceAttachmentAsync(
                                                    savedEmail.Id,
                                                    "outlook",
                                                    attachment.Id,
                                                    filePath,
                                                    emailSubject,
                                                    senderEmail,
                                                    attachmentName
                                                );
                                                if (result)
                                                {
                                                    Console.WriteLine($"✅ Invoice processing completed successfully for: {attachmentName}");
                                                    var emailMoveService = invoiceScope.ServiceProvider.GetService<IEmailMoveService>();
                                                    if (emailMoveService != null)
                                                        await emailMoveService.MoveToProcessedFolderAsync("outlook", clientState, savedEmail.MessageId, null);
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"⚠️ Invoice processing returned false for: {attachmentName}");
                                                    Console.WriteLine($"   💡 Check logs above for validation or detection failures");
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"❌ Error processing invoice for attachment {attachment.Id}: {ex.Message}");
                                                Console.WriteLine($"   Stack trace: {ex.StackTrace}");
                                                if (ex.InnerException != null)
                                                {
                                                    Console.WriteLine($"   Inner exception: {ex.InnerException.Message}");
                                                }
                                            }
                                        });
                                    }
                                    else
                                    {
                                        Console.WriteLine($"   ⚠️ File not found at: {filePath}");
                                        Console.WriteLine($"   💡 Expected file path: {filePath}");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error saving/sending email: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Processing error: {ex.Message}");
            }
        }

        /// <summary>
        /// Process invoices for an existing Outlook email that may not have been processed before
        /// </summary>
        private async System.Threading.Tasks.Task ProcessInvoicesForExistingOutlookEmail(OutlookEmailEntity emailEntity, string userEmail, IServiceScope scope)
        {
            try
            {
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();
                var invoiceService = scope.ServiceProvider.GetService<InvoiceProcessingService>();
                
                if (invoiceService == null)
                {
                    Console.WriteLine("⚠️ InvoiceProcessingService not available");
                    return;
                }

                // Reload email with attachments to ensure they're loaded
                var emailWithAttachments = await db.OutlookEmails
                    .Include(e => e.OutlookAttachments)
                    .FirstOrDefaultAsync(e => e.Id == emailEntity.Id);

                if (emailWithAttachments == null)
                {
                    Console.WriteLine($"   ⚠️ Email {emailEntity.Id} not found in database");
                    return;
                }

                Console.WriteLine($"   📎 Email has {emailWithAttachments.OutlookAttachments?.Count ?? 0} total attachment(s)");

                // Check for PDF attachments
                var pdfAttachments = emailWithAttachments.OutlookAttachments?
                    .Where(a => a.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (pdfAttachments == null || !pdfAttachments.Any())
                {
                    Console.WriteLine($"   ⚠️ No PDF attachments found for email {emailEntity.Id}");
                    if (emailWithAttachments.OutlookAttachments != null && emailWithAttachments.OutlookAttachments.Any())
                    {
                        Console.WriteLine($"   📋 Available attachments: {string.Join(", ", emailWithAttachments.OutlookAttachments.Select(a => a.Name))}");
                    }
                    return;
                }

                Console.WriteLine($"   ✅ Found {pdfAttachments.Count} PDF attachment(s), checking if invoices need processing...");

                foreach (var attachment in pdfAttachments)
                {
                    Console.WriteLine($"   📄 Checking attachment: {attachment.Name} (ID: {attachment.Id})");
                    
                    // Check if invoice already exists and has extracted data
                    var existingInvoice = await db.Invoices
                        .FirstOrDefaultAsync(i => i.EmailId == emailWithAttachments.Id && i.AttachmentId == attachment.Id);

                    // Check if invoice exists and has extracted data (to avoid unnecessary re-processing)
                    bool hasExtractedData = existingInvoice != null && 
                        (!string.IsNullOrEmpty(existingInvoice.InvoiceItemsJson) ||
                         !string.IsNullOrEmpty(existingInvoice.HeaderInfoJson));

                    if (existingInvoice != null && hasExtractedData)
                    {
                        Console.WriteLine($"   ✅ Invoice already processed with data for attachment: {attachment.Name}");
                        continue;
                    }

                    if (existingInvoice != null && !hasExtractedData)
                    {
                        Console.WriteLine($"   🔄 Invoice exists but lacks data for attachment: {attachment.Name} - will re-extract");
                    }

                    // Get full file path
                    if (string.IsNullOrEmpty(attachment.FileUrl))
                    {
                        Console.WriteLine($"   ⚠️ Attachment file URL is empty: {attachment.Name}");
                        continue;
                    }

                    // Extract file path from FileUrl
                    // FileUrl can be either:
                    // 1. Relative path: "attachments/user@email.com/filename.pdf" (new format)
                    // 2. Full URL: "https://localhost:5001/attachments/user@email.com/filename.pdf" (old format for backward compatibility)
                    string filePath;
                    if (string.IsNullOrEmpty(attachment.FileUrl))
                    {
                        Console.WriteLine($"   ⚠️ Attachment file URL is empty: {attachment.Name}");
                        continue;
                    }

                    if (Uri.TryCreate(attachment.FileUrl, UriKind.Absolute, out var uri))
                    {
                        // Full URL format (old format - for backward compatibility)
                        var urlPath = uri.AbsolutePath.TrimStart('/');
                        var relativePath = urlPath.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase) 
                            ? urlPath.Substring("attachments/".Length) 
                            : urlPath;
                        
                        // URL-decode the path segments to handle %20 (spaces) and other encoded characters
                        var pathSegments = relativePath.Split('/');
                        var decodedSegments = pathSegments.Select(segment => Uri.UnescapeDataString(segment)).ToArray();
                        
                        // Combine with current directory and decoded segments
                        filePath = Path.Combine(new[] { Directory.GetCurrentDirectory(), "Attachments" }.Concat(decodedSegments).ToArray());
                    }
                    else
                    {
                        // Relative path format (new format: "/attachments/user@email.com/filename.pdf" or "attachments/user@email.com/filename.pdf")
                        var relativePath = attachment.FileUrl.TrimStart('/');
                        if (relativePath.StartsWith("attachments/", StringComparison.OrdinalIgnoreCase))
                        {
                            relativePath = relativePath.Substring("attachments/".Length);
                        }
                        
                        // URL-decode the path segments to handle %20 (spaces) and other encoded characters
                        var pathSegments = relativePath.Split('/');
                        var decodedSegments = pathSegments.Select(segment => Uri.UnescapeDataString(segment)).ToArray();
                        
                        // Combine with current directory and decoded segments
                        filePath = Path.Combine(new[] { Directory.GetCurrentDirectory(), "Attachments" }.Concat(decodedSegments).ToArray());
                    }

                    if (System.IO.File.Exists(filePath))
                    {
                        Console.WriteLine($"   📄 Processing invoice for attachment: {attachment.Name}");
                        
                        // Capture email metadata for invoice detection
                        var emailSubject = emailWithAttachments.Subject;
                        var senderEmail = emailWithAttachments.From;
                        var attachmentName = attachment.Name;

                        // Process invoice asynchronously (don't block)
                        _ = System.Threading.Tasks.Task.Run(async () =>
                        {
                            try
                            {
                                var invoiceResult = await invoiceService.ProcessInvoiceAttachmentAsync(
                                    emailWithAttachments.Id,
                                    "outlook",
                                    attachment.Id,
                                    filePath,
                                    emailSubject,
                                    senderEmail,
                                    attachmentName
                                );
                                if (invoiceResult)
                                {
                                    var emailMoveService = scope.ServiceProvider.GetService<IEmailMoveService>();
                                    if (emailMoveService != null)
                                        await emailMoveService.MoveToProcessedFolderAsync("outlook", userEmail, emailWithAttachments.MessageId, null);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Error processing invoice for attachment {attachment.Id}: {ex.Message}");
                            }
                        });
                    }
                    else
                    {
                        Console.WriteLine($"   ⚠️ Attachment file not found: {filePath}");
                        Console.WriteLine($"   💡 FileUrl from DB: {attachment.FileUrl}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error processing invoices for existing Outlook email: {ex.Message}");
            }
        }

        private async Task<MailBox?> GetOutlookMailboxForScopedUserAsync(string email, Guid scopedUserId, int? activeAdministrationId)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var mailbox = await _db.MailBoxes
                .FirstOrDefaultAsync(m =>
                    m.Type == "outlook" &&
                    m.UserId == scopedUserId &&
                    m.AdministrationId == activeAdministrationId &&
                    m.Email == normalizedEmail);

            if (mailbox != null)
                return mailbox;

            // Fallback for alias/casing mismatch from frontend:
            // if scoped user has an Outlook mailbox, use the most recently updated one.
            mailbox = await _db.MailBoxes
                .Where(m =>
                    m.Type == "outlook" &&
                    m.UserId == scopedUserId &&
                    m.AdministrationId == activeAdministrationId)
                .OrderByDescending(m => m.UpdatedAt == default ? m.CreatedAt : m.UpdatedAt)
                .FirstOrDefaultAsync();

            return mailbox;
        }
    }
}



