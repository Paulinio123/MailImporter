using System;
using System.Linq;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.WebApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GIP.WebApi.Controllers
{
    /// <summary>
    /// Returns per-user connection status for Gmail, Outlook, and IMAP.
    /// Frontend calls this on login/app init so connection state is shared across browsers.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class IntegrationsController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly ILogger<IntegrationsController> _logger;

        public IntegrationsController(DataContext db, ILogger<IntegrationsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        /// <summary>
        /// Get connection status for all mail providers for a user.
        /// Example response:
        /// {
        ///   "gmailConnected": true,
        ///   "outlookConnected": false,
        ///   "imapConnected": true,
        ///   "emails": {
        ///     "gmail": "user@gmail.com",
        ///     "outlook": null,
        ///     "imap": "user@company.com"
        ///   }
        /// }
        /// </summary>
        [HttpGet("status")]
        public async Task<IActionResult> GetStatus([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopeContextAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;
            var activeAdministrationId = scoped.activeAdministrationId;

            try
            {
                var mailboxes = await _db.MailBoxes
                    .AsNoTracking()
                    .Where(m =>
                        m.UserId == effectiveUserId &&
                        m.Status == "active" &&
                        m.AdministrationId == activeAdministrationId)
                    .ToListAsync();

                // Normalize type matching: gmail / outlook / imap
                var gmail = mailboxes.FirstOrDefault(m => m.Type.ToLower() == "gmail");
                var outlook = mailboxes.FirstOrDefault(m => m.Type.ToLower() == "outlook");
                var imap = mailboxes.FirstOrDefault(m => m.Type.ToLower() == "imap");

                bool gmailConnected = gmail != null &&
                                      (!string.IsNullOrEmpty(gmail.GmailRefreshToken) ||
                                       !string.IsNullOrEmpty(gmail.GmailAccessToken));

                bool outlookConnected = outlook != null;

                bool imapConnected = imap != null &&
                                     !string.IsNullOrWhiteSpace(imap.ImapHost) &&
                                     !string.IsNullOrWhiteSpace(imap.ImapUsername) &&
                                     !string.IsNullOrWhiteSpace(imap.ImapPassword);

                var response = new
                {
                    gmailConnected,
                    outlookConnected,
                    imapConnected,
                    emails = new
                    {
                        gmail = gmail?.Email,
                        outlook = outlook?.Email,
                        imap = imap?.Email
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get integration status for effective user {UserId}.", effectiveUserId);
                return ApiErrorHelper.ServerError("GetStatusFailed", "Could not load integration status. Please try again.", ex.Message);
            }
        }
    }
}

