using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.WebApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace GIP.WebApi.Controllers
{
    /// <summary>
    /// Account settings for a Scansys user (company).
    /// Allows managing basic profile info and changing password using userId.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly DataContext _db;

        public SettingsController(DataContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Get account information (email, company name) for the given userId.
        /// </summary>
        [HttpGet("account")]
        public async Task<IActionResult> GetAccount([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;

            var user = await _db.ScansysUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == effectiveUserId);

            if (user == null)
                return ApiErrorHelper.NotFound("UserNotFound", "We could not find this account.");

            return Ok(new
            {
                user.Id,
                user.Email,
                user.CompanyName
            });
        }

        /// <summary>
        /// Update account information (email and/or company name) for the given userId.
        /// </summary>
        [HttpPut("account")]
        public async Task<IActionResult> UpdateAccount([FromQuery] int? userId, [FromBody] UpdateAccountRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;

            if (request == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Please provide account details to update.");

            var user = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == effectiveUserId);
            if (user == null)
                return ApiErrorHelper.NotFound("UserNotFound", "We could not find this account.");

            if (!string.IsNullOrWhiteSpace(request.Email) && !string.Equals(request.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                var emailInUse = await _db.ScansysUsers
                    .AnyAsync(u => u.Email == request.Email && u.Id != user.Id);
                if (emailInUse)
                    return ApiErrorHelper.BadRequest("EmailInUse", "This email is already used by another account. Please choose a different email.");

                user.Email = request.Email.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.CompanyName) && !string.Equals(request.CompanyName, user.CompanyName, StringComparison.Ordinal))
            {
                user.CompanyName = request.CompanyName.Trim();
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Account updated successfully.",
                user.Id,
                user.Email,
                user.CompanyName
            });
        }

        /// <summary>
        /// Change password for the given userId.
        /// Requires current password and new password.
        /// </summary>
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromQuery] int? userId, [FromBody] ChangePasswordRequest request)
        {
            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;

            if (request == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Please provide current and new password.");

            if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
                string.IsNullOrWhiteSpace(request.NewPassword) ||
                string.IsNullOrWhiteSpace(request.ConfirmNewPassword))
            {
                return ApiErrorHelper.BadRequest("MissingFields", "Current password, new password, and confirmation are required.");
            }

            if (!string.Equals(request.NewPassword, request.ConfirmNewPassword, StringComparison.Ordinal))
            {
                return ApiErrorHelper.BadRequest("PasswordsDoNotMatch", "New password and confirmation do not match.");
            }

            var user = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == effectiveUserId);
            if (user == null)
                return ApiErrorHelper.NotFound("UserNotFound", "We could not find this account.");

            // Verify current password
            var currentHashed = HashPassword(request.CurrentPassword);
            if (!string.Equals(user.PasswordHashed, currentHashed, StringComparison.Ordinal))
            {
                return ApiErrorHelper.BadRequest("InvalidCurrentPassword", "The current password you entered is incorrect.");
            }

            user.PasswordHashed = HashPassword(request.NewPassword);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Password changed successfully." });
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }

    public class UpdateAccountRequest
    {
        public string Email { get; set; }
        public string CompanyName { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
    }
}

