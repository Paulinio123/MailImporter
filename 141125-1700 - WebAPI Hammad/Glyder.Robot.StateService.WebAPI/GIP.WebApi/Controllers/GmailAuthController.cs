using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Google;
using Google.Apis.Gmail.v1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services.Gmail;
using GIP.WebApi.Helpers;
using static GIP.Core.Services.Gmail.GmailEmailService;

namespace GIP.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GmailAuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly DataContext _db;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GmailAuthController> _logger;

        public GmailAuthController(IConfiguration configuration, DataContext db, IServiceProvider serviceProvider, ILogger<GmailAuthController> logger)
        {
            _configuration = configuration;
            _db = db;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        // Step 1: Save Gmail credentials
        [HttpPost("set-credentials")]
        public async Task<IActionResult> SetCredentials([FromBody] GmailCredentialsDto dto)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            if (string.IsNullOrWhiteSpace(dto.ClientId) ||
                string.IsNullOrWhiteSpace(dto.ClientSecret) ||
                string.IsNullOrWhiteSpace(dto.Email))
            {
                return ApiErrorHelper.BadRequest("MissingCredentials", "Client ID, client secret, and email are required to connect Gmail.");
            }

            // Gmail OAuth is configured centrally on server.
            // Reject mismatched credentials so wrong values are never stored in DB.
            var configuredClientId = _configuration["GoogleAuth:ClientId"]?.Trim();
            var configuredClientSecret = _configuration["GoogleAuth:ClientSecret"]?.Trim();
            if (string.IsNullOrWhiteSpace(configuredClientId) || string.IsNullOrWhiteSpace(configuredClientSecret))
            {
                return ApiErrorHelper.BadRequest("OAuthNotConfigured", "Google OAuth is not configured on the server.");
            }
            if (!string.Equals(dto.ClientId.Trim(), configuredClientId, StringComparison.Ordinal) ||
                !string.Equals(dto.ClientSecret.Trim(), configuredClientSecret, StringComparison.Ordinal))
            {
                return ApiErrorHelper.BadRequest(
                    "InvalidCredentials",
                    "Invalid Gmail credentials. Please enter the correct client ID and client secret.");
            }

            var administrationGuard = await EnsureAdministrationConfiguredForConnectionAsync(effectiveUserId, activeAdministrationId);
            if (administrationGuard != null)
                return administrationGuard;

            var singleProviderError = await EnsureSingleProviderPerAdministrationAsync(effectiveUserId, activeAdministrationId, "gmail");
            if (singleProviderError != null)
                return singleProviderError;

            var normalizedEmail = dto.Email.ToLowerInvariant();
            var mailbox = await _db.MailBoxes
                .FirstOrDefaultAsync(m =>
                    m.Type == "gmail" &&
                    m.Email == normalizedEmail &&
                    m.UserId == effectiveUserId &&
                    m.AdministrationId == activeAdministrationId);

            if (mailbox == null)
            {
                var mailboxInUse = await _db.MailBoxes
                    .AsNoTracking()
                    .AnyAsync(m => m.Type == "gmail" && m.Email == normalizedEmail && m.UserId != effectiveUserId);
                if (mailboxInUse)
                    return ApiErrorHelper.BadRequest("MailboxInUse", "This Gmail account is already connected to another administrator.");

                mailbox = new MailBox
                {
                    Type = "gmail",
                    Email = normalizedEmail,
                    Status = "active",
                    UserId = effectiveUserId,
                    AdministrationId = activeAdministrationId,
                    CreatedAt = DateTime.UtcNow,
                };
                _db.MailBoxes.Add(mailbox);
            }

            mailbox.ClientId = dto.ClientId;
            mailbox.ClientSecret = dto.ClientSecret;
            mailbox.GmailAccessToken = null;
            mailbox.GmailRefreshToken = null;
            mailbox.GmailTokenExpiry = null;
            mailbox.AdministrationId = activeAdministrationId;
            mailbox.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(new { message = "Credentials saved. Please connect to Gmail to authorize." });
        }

        // Returns the Google OAuth URL as JSON so the frontend can redirect (avoids IIS rewriting Location header)
        [HttpGet("connect-url")]
        public async Task<IActionResult> GetConnectUrl([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var administrationGuard = await EnsureAdministrationConfiguredForConnectionAsync(
                scoped.scopedUserId!.Value,
                scoped.activeAdministrationId);
            if (administrationGuard != null)
                return administrationGuard;

            var (authUrl, error) = BuildGoogleAuthUrl(scoped.scopedUserId!.Value);
            if (error != null)
                return ApiErrorHelper.BadRequest("OAuthNotConfigured", error);
            return Ok(new { url = authUrl });
        }

        // Step 2: Gmail OAuth consent redirect (Use centralized credentials)
        [HttpGet("connect")]
        public async Task<IActionResult> Connect([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var administrationGuard = await EnsureAdministrationConfiguredForConnectionAsync(
                scoped.scopedUserId!.Value,
                scoped.activeAdministrationId);
            if (administrationGuard != null)
                return administrationGuard;

            var (authUrl, error) = BuildGoogleAuthUrl(scoped.scopedUserId!.Value);
            if (error != null)
                return ApiErrorHelper.BadRequest("OAuthNotConfigured", error);
            return Redirect(authUrl);
        }

        private (string? authUrl, string? error) BuildGoogleAuthUrl(Guid userId)
        {
            var clientId = _configuration["GoogleAuth:ClientId"];
            var clientSecret = _configuration["GoogleAuth:ClientSecret"];
            var redirectUri = _configuration["GoogleAuth:RedirectUri"] ?? "";
            var scope = _configuration["GoogleAuth:Scopes"] ?? "";

            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
                return (null, "Google OAuth is not configured on the server. Please contact administrator.");

            var state = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{userId}"));
            var authUrl =
                "https://accounts.google.com/o/oauth2/v2/auth" +
                $"?client_id={Uri.EscapeDataString(clientId)}" +
                $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                $"&response_type=code" +
                $"&scope={Uri.EscapeDataString(scope)}" +
                "&access_type=offline" +
                "&prompt=consent" +
                $"&state={state}";
            return (authUrl, null);
        }

        // Step 3: OAuth callback
        [HttpGet("callback")]
        [AllowAnonymous]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
        {
            if (string.IsNullOrEmpty(code))
                return ApiErrorHelper.BadRequest("MissingCode", "Google did not return an authorization code. Try connecting Gmail again.");

            var decodedState = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(state));
            Guid userId = Guid.Empty;
            try
            {
                userId = Guid.Parse(decodedState);
            }
            catch
            {
                return ApiErrorHelper.BadRequest("InvalidState", "Invalid Gmail authorization state.");
            }

            // State user may be scoped mailbox owner; infer default administration if never persisted (OAuth runs without JWT).
            var callbackActiveAdministrationId = await UserScopeResolver.GetOrAssignDefaultActiveAdministrationAsync(_db, userId);

            var callbackAdministrationGuard = await EnsureAdministrationConfiguredForConnectionAsync(
                userId,
                callbackActiveAdministrationId);
            if (callbackAdministrationGuard != null)
                return callbackAdministrationGuard;

            var singleProviderCallbackError = await EnsureSingleProviderPerAdministrationAsync(userId, callbackActiveAdministrationId, "gmail");
            if (singleProviderCallbackError != null)
                return singleProviderCallbackError;
            
            // Use centralized OAuth credentials from appsettings.json
            var clientId = _configuration["GoogleAuth:ClientId"];
            var clientSecret = _configuration["GoogleAuth:ClientSecret"];
            var redirectUri = _configuration["GoogleAuth:RedirectUri"] ?? "";
            
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            {
                return BadRequest("Google OAuth is not configured on the server.");
            }

            var payload = new Dictionary<string, string>
            {
                { "code", code },
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "redirect_uri", redirectUri },
                { "grant_type", "authorization_code" }
            };

            using var http = new HttpClient();
            var response = await http.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(payload));
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gmail OAuth code exchange failed. Status={StatusCode}, Response={Response}", response.StatusCode, json);

                var normalizedError = json?.ToLowerInvariant() ?? string.Empty;
                var isCredentialError =
                    normalizedError.Contains("invalid_client") ||
                    normalizedError.Contains("unauthorized_client") ||
                    normalizedError.Contains("invalid_grant") ||
                    normalizedError.Contains("client_secret") ||
                    normalizedError.Contains("client_id");

                if (isCredentialError)
                {
                    return ApiErrorHelper.BadRequest(
                        "InvalidCredentials",
                        "Invalid Gmail credentials or authorization code. Please reconnect Gmail and try again.");
                }

                return ApiErrorHelper.BadRequest(
                    "OAuthExchangeFailed",
                    "Failed to authorize Gmail. Please try reconnecting.");
            }

            var tokenData = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            var accessToken = tokenData?["access_token"]?.ToString(); 
            var refreshToken = tokenData?.ContainsKey("refresh_token") == true
                ? tokenData["refresh_token"]?.ToString()
                : null;
            
            // Log if refresh token is missing (important for debugging)
            if (string.IsNullOrEmpty(refreshToken))
            {
                _logger.LogWarning("⚠️ Google OAuth callback did not return a refresh token. This may happen if the user has already authorized the app before.");
                if (tokenData != null)
                {
                    var keys = tokenData.Keys.ToList();
                    _logger.LogInformation($"   Token response keys: {string.Join(", ", keys)}");
                }
            }
            else
            {
                _logger.LogInformation($"✅ Refresh token received from Google OAuth callback");
            }
            
            var expiresIn = 3600;
            if (tokenData?.TryGetValue("expires_in", out var expiresRaw) == true)
            {
                if (expiresRaw is JsonElement element && element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var parsed))
                {
                    expiresIn = parsed;
                }
                else
                {
                    expiresIn = Convert.ToInt32(expiresRaw?.ToString());
                }
            }
            var idToken = tokenData?["id_token"]?.ToString();

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(idToken);
            var userEmail = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value?.ToLower();

            if (string.IsNullOrEmpty(userEmail))
                return BadRequest("Failed to extract email from Google token.");

            var normalizedEmail = userEmail.ToLowerInvariant();
            var mailbox = await _db.MailBoxes
                .FirstOrDefaultAsync(m =>
                    m.Type == "gmail" &&
                    m.Email == normalizedEmail &&
                    m.UserId == userId &&
                    m.AdministrationId == callbackActiveAdministrationId);

            if (mailbox == null)
            {
                mailbox = new MailBox
                {
                    Type = "gmail",
                    Email = normalizedEmail,
                    Status = "active",
                    UserId = userId,
                    AdministrationId = callbackActiveAdministrationId,
                    CreatedAt = DateTime.UtcNow,
                    // Store centralized credentials (for compatibility)
                    ClientId = clientId,
                    ClientSecret = clientSecret
                };
                _db.MailBoxes.Add(mailbox);
                _logger.LogInformation($"   Creating new mailbox for: {normalizedEmail}");
            }
            else
            {
                _logger.LogInformation($"   Updating existing mailbox for: {normalizedEmail}");
                // Update userId if it was missing
                if (userId != Guid.Empty && mailbox.UserId == Guid.Empty)
                {
                    mailbox.UserId = userId;
                }
                mailbox.AdministrationId = callbackActiveAdministrationId;
            }

            // Update tokens and centralized credentials
            mailbox.ClientId = clientId;
            mailbox.ClientSecret = clientSecret;
            mailbox.GmailAccessToken = accessToken;
            
            // Only update refresh token if we received one, otherwise keep existing one
            if (!string.IsNullOrEmpty(refreshToken))
            {
                mailbox.GmailRefreshToken = refreshToken;
                _logger.LogInformation($"   ✅ Refresh token saved for: {normalizedEmail}");
            }
            else if (string.IsNullOrEmpty(mailbox.GmailRefreshToken))
            {
                _logger.LogWarning($"   ⚠️ No refresh token available for: {normalizedEmail}. User may need to reconnect with prompt=consent.");
            }
            else
            {
                _logger.LogInformation($"   ℹ️ Keeping existing refresh token for: {normalizedEmail}");
            }
            
            mailbox.GmailTokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn);
            mailbox.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            _logger.LogInformation($"✅ Gmail authorization completed for: {normalizedEmail}");

            return Ok(new
            {
                message = "Authorization successful",
                userEmail,
                access_token = accessToken,
                refresh_token = refreshToken,
                expires_in = expiresIn
            });
        }

        // Step 4: Fetch labels
        [HttpGet("labels/{userEmail}")]
        public async Task<IActionResult> GetLabels(string userEmail)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetAuthorizedMailbox(userEmail, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "Gmail is not connected for this account. Please connect Gmail first.");

            var accessToken = await EnsureValidAccessToken(mailbox);
            if (accessToken == null)
                return ApiErrorHelper.BadRequest("TokenExpired", "Your Gmail session expired. Please reconnect Gmail to continue.");

            try
            {
                var gmailService = new GmailEmailService(_configuration, _serviceProvider);
                var labels = await gmailService.GetAllLabelsAsync(accessToken, userEmail);
                return Ok(labels);
            }
            catch (GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Forbidden &&
                (ex.Message?.Contains("insufficient", StringComparison.OrdinalIgnoreCase) == true ||
                 ex.Message?.Contains("insufficientPermissions", StringComparison.OrdinalIgnoreCase) == true))
            {
                _logger.LogWarning("Gmail insufficient scopes for {Email}. Clearing tokens – user must reconnect Gmail.", userEmail);
                var mb = await _db.MailBoxes.FirstOrDefaultAsync(m =>
                    m.Type == "gmail" &&
                    m.Email == userEmail.Trim().ToLowerInvariant() &&
                    m.UserId == effectiveUserId &&
                    m.AdministrationId == activeAdministrationId);
                if (mb != null)
                {
                    mb.GmailAccessToken = null;
                    mb.GmailRefreshToken = null;
                    mb.GmailTokenExpiry = null;
                    mb.UpdatedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                }
                return ApiErrorHelper.Forbidden("InsufficientPermission", "Gmail does not have enough permission to read your folders. Disconnect Gmail and connect again, then accept all requested permissions when Google asks.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Gmail labels failed for {Email}.", userEmail);
                return ApiErrorHelper.ServerError("LoadLabelsFailed", "Could not load Gmail folders. Please try again. If it keeps failing, disconnect and reconnect Gmail.", ex.Message);
            }
        }

        // Step 5: Fetch emails (top 20 with attachments, no pagination in API surface)
        [HttpGet("emails/{userEmail}/{labelId}")]
        public async Task<IActionResult> GetEmails(
            string userEmail,
            string labelId)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetAuthorizedMailbox(userEmail, effectiveUserId, activeAdministrationId);
            if (mailbox == null)
                return ApiErrorHelper.BadRequest("NotAuthorized", "Gmail is not connected for this account. Please connect Gmail first.");

            var accessToken = await EnsureValidAccessToken(mailbox);
            if (accessToken == null)
                return ApiErrorHelper.BadRequest("TokenExpired", "Your Gmail session expired. Please reconnect Gmail to continue.");

            try
            {
                var importFolderId = mailbox.ImportFolderId?.Trim();
                var processForAi = string.IsNullOrWhiteSpace(importFolderId) ||
                    string.Equals(importFolderId, labelId, StringComparison.OrdinalIgnoreCase);

                var gmailService = new GmailEmailService(_configuration, _serviceProvider);
                var (emails, _) = await gmailService.GetEmailsByLabelAsync(
                    accessToken,
                    labelId,
                    userEmail,
                    page: 1,
                    pageSize: 20,
                    pageToken: null,
                    processForAi: processForAi);

                return Ok(emails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Gmail emails failed for {Email} label {LabelId}.", userEmail, labelId);
                return ApiErrorHelper.ServerError("LoadEmailsFailed", "Could not load emails from this folder. Please try again. If it keeps failing, reconnect Gmail.", ex.Message);
            }
        }

        // Step 6: Manual refresh endpoint
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] GmailRefreshRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            try
            {
                if (string.IsNullOrEmpty(request.Email))
                {
                    _logger.LogWarning("⚠️ Refresh request received with empty email");
                    return ApiErrorHelper.BadRequest("EmailRequired", "Please provide a valid email address.");
                }

                _logger.LogInformation($"🔄 Token refresh requested for: {request.Email}");

                var mailbox = await GetAuthorizedMailbox(request.Email, effectiveUserId, activeAdministrationId);
                if (mailbox == null)
                {
                    _logger.LogWarning($"⚠️ Mailbox not found for email: {request.Email}");
                    // Check if any mailboxes exist for debugging
                    var allMailboxes = await _db.MailBoxes
                        .Where(m =>
                            m.Type == "gmail" &&
                            m.UserId == effectiveUserId &&
                            m.AdministrationId == activeAdministrationId)
                        .Select(m => m.Email)
                        .ToListAsync();
                    _logger.LogInformation($"   Available Gmail mailboxes: {string.Join(", ", allMailboxes)}");
                    return ApiErrorHelper.BadRequest("MailboxNotFound", "No Gmail account found for this email. Please reconnect Gmail.");
                }

                _logger.LogInformation($"   Mailbox found. Checking tokens...");

                if (string.IsNullOrEmpty(mailbox.GmailRefreshToken))
                {
                    _logger.LogWarning($"⚠️ Refresh token not available for: {request.Email}");
                    return ApiErrorHelper.BadRequest("RefreshTokenMissing", "Your Gmail connection is incomplete. Please disconnect and reconnect Gmail.");
                }

                if (string.IsNullOrEmpty(mailbox.ClientId) || string.IsNullOrEmpty(mailbox.ClientSecret))
                {
                    _logger.LogError($"❌ Client credentials missing for: {request.Email}");
                    return ApiErrorHelper.BadRequest("ClientCredentialsMissing", "Gmail app credentials are missing. Please reconnect Gmail with valid client ID and secret.");
                }

                _logger.LogInformation($"   Refresh token exists. Attempting refresh...");
                var refreshResult = await RefreshTokenInternal(mailbox);
                if (refreshResult == null)
                {
                    _logger.LogError($"❌ Token refresh failed for: {request.Email}");
                    return ApiErrorHelper.BadRequest("TokenRefreshFailed", "Could not refresh your Gmail session. Please disconnect and reconnect Gmail.");
                }

                _logger.LogInformation($"✅ Token refresh successful for: {request.Email}");
                return Ok(refreshResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Exception in refresh endpoint for: {request.Email}");
                return ApiErrorHelper.ServerError("RefreshFailed", "An error occurred while refreshing your Gmail session. Please try again or reconnect Gmail.");
            }
        }

        // Step 7: Force re-authentication (clears tokens and redirects to OAuth)
        [HttpPost("reconnect")]
        public async Task<IActionResult> Reconnect([FromBody] GmailReconnectRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            var mailbox = await GetAuthorizedMailbox(request.Email, effectiveUserId, activeAdministrationId);
            if (mailbox != null)
            {
                // Clear existing tokens to force re-authentication
                mailbox.GmailAccessToken = null;
                mailbox.GmailRefreshToken = null;
                mailbox.GmailTokenExpiry = null;
                mailbox.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }

            // Redirect to OAuth flow with prompt=consent to force re-authorization
            var (authUrl, error) = BuildGoogleAuthUrl(effectiveUserId);
            if (error != null)
                return ApiErrorHelper.BadRequest("OAuthNotConfigured", error);
            return Redirect(authUrl);
        }

        // Helpers
        private async Task<MailBox?> GetAuthorizedMailbox(string email, Guid scopedUserId, int? activeAdministrationId)
        {
            if (string.IsNullOrEmpty(email))
                return null;

            var normalizedEmail = email.ToLowerInvariant().Trim();
            _logger.LogInformation($"   Looking up mailbox for normalized email: {normalizedEmail}");
            
            var mailbox = await _db.MailBoxes
                .FirstOrDefaultAsync(m =>
                    m.Type == "gmail" &&
                    m.Email == normalizedEmail &&
                    m.UserId == scopedUserId &&
                    m.AdministrationId == activeAdministrationId);
            
            if (mailbox == null)
            {
                // Try case-insensitive search as fallback
                mailbox = await _db.MailBoxes
                    .FirstOrDefaultAsync(m =>
                        m.Type == "gmail" &&
                        m.UserId == scopedUserId &&
                        m.AdministrationId == activeAdministrationId &&
                        m.Email != null &&
                        m.Email.ToLower() == normalizedEmail);
            }
            
            return mailbox;
        }

        private async Task<string?> EnsureValidAccessToken(MailBox mailbox)
        {
            if (!string.IsNullOrEmpty(mailbox.GmailAccessToken) &&
                mailbox.GmailTokenExpiry.HasValue &&
                mailbox.GmailTokenExpiry.Value > DateTime.UtcNow.AddMinutes(5))
            {
                return mailbox.GmailAccessToken;
            }

            if (string.IsNullOrEmpty(mailbox.GmailRefreshToken))
                return null;

            var refreshResult = await RefreshTokenInternal(mailbox);
            return refreshResult?.access_token;
        }

        private async Task<RefreshResult?> RefreshTokenInternal(MailBox mailbox)
        {
            try
            {
                var payload = new Dictionary<string, string>
                {
                    { "client_id", mailbox.ClientId },
                    { "client_secret", mailbox.ClientSecret },
                    { "refresh_token", mailbox.GmailRefreshToken ?? "" },
                    { "grant_type", "refresh_token" }
                };

                using var http = new HttpClient();
                var response = await http.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(payload));
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // Log the actual error from Google
                    _logger.LogError($"❌ Gmail token refresh failed for {mailbox.Email}. Status: {response.StatusCode}, Response: {json}");
                    
                    // Try to parse error details
                    try
                    {
                        var errorData = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                        var error = errorData?.TryGetValue("error", out var errorObj) == true ? errorObj?.ToString() : "unknown_error";
                        var errorDescription = errorData?.TryGetValue("error_description", out var descObj) == true ? descObj?.ToString() : "";
                        
                        _logger.LogError($"   Error: {error}, Description: {errorDescription}");
                        
                        // If refresh token is invalid/expired, clear it so user can reconnect
                        if (error == "invalid_grant" || error == "invalid_request")
                        {
                            _logger.LogWarning($"⚠️ Refresh token invalid for {mailbox.Email}. Clearing tokens.");
                            mailbox.GmailAccessToken = null;
                            mailbox.GmailRefreshToken = null;
                            mailbox.GmailTokenExpiry = null;
                            mailbox.UpdatedAt = DateTime.UtcNow;
                            await _db.SaveChangesAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to parse error response");
                    }
                    
                    return null;
                }

                var tokenData = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                var accessToken = tokenData?["access_token"]?.ToString();
                var newRefreshToken = tokenData?.ContainsKey("refresh_token") == true ? tokenData["refresh_token"]?.ToString() : null;
                var expiresIn = 3600;
                if (tokenData?.TryGetValue("expires_in", out var expiresRaw) == true)
                {
                    if (expiresRaw is JsonElement element && element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var parsed))
                    {
                        expiresIn = parsed;
                    }
                    else
                    {
                        expiresIn = Convert.ToInt32(expiresRaw?.ToString());
                    }
                }

                if (string.IsNullOrEmpty(accessToken))
                {
                    _logger.LogError($"❌ Gmail token refresh returned empty access token for {mailbox.Email}");
                    return null;
                }

                mailbox.GmailAccessToken = accessToken;
                mailbox.GmailTokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn);
                mailbox.UpdatedAt = DateTime.UtcNow;

                if (!string.IsNullOrEmpty(newRefreshToken))
                {
                    mailbox.GmailRefreshToken = newRefreshToken;
                }

                await _db.SaveChangesAsync();

                _logger.LogInformation($"✅ Gmail token refreshed successfully for {mailbox.Email}");

                return new RefreshResult
                {
                    access_token = accessToken,
                    refresh_token = newRefreshToken ?? mailbox.GmailRefreshToken,
                    expires_in = expiresIn
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Exception during Gmail token refresh for {mailbox.Email}");
                return null;
            }
        }

        // DTOs
        public class GmailCredentialsDto
        {
            public string ClientId { get; set; } = "";
            public string ClientSecret { get; set; } = "";
            public string Email { get; set; } = "";
            public int UserId { get; set; }
        }

        public class GmailRefreshRequest
        {
            public string Email { get; set; } = "";
        }

        public class GmailReconnectRequest
        {
            public string Email { get; set; } = "";
            public int UserId { get; set; }
        }

        public class RefreshResult
        {
            public string? access_token { get; set; }
            public string? refresh_token { get; set; }
            public int expires_in { get; set; }
        }

        private async Task<IActionResult?> EnsureSingleProviderPerAdministrationAsync(Guid scopedUserId, int? activeAdministrationId, string requestedProvider)
        {
            if (scopedUserId == Guid.Empty)
                return ApiErrorHelper.BadRequest("InvalidUser", "Invalid user context for provider connection.");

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
            if (scopedUserId == Guid.Empty)
                return ApiErrorHelper.BadRequest("InvalidUser", "Invalid user context for provider connection.");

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
    }
}