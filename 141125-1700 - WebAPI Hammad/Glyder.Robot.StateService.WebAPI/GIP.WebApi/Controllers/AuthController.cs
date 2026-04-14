using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using GIP.Core.DataAccess;
using GIP.Core.Services;
using GIP.Core.DataModels.Entities;
using GIP.Core.ViewModels.Dto.Request;
using GIP.WebApi.Helpers;
using GIP.WebApi.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GIP.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly AuthenicationSettings _authSettings;
        private readonly DataContext _db;

        public AuthController(IAuthService authService, IOptions<AuthenicationSettings> authSettings, DataContext db)
        {
            _authService = authService;
            _authSettings = authSettings?.Value ?? new AuthenicationSettings();
            _db = db;
        }

        /// <summary>
        /// Register a new customer/company.
        /// Allowed: anonymous self-registration (new org, role User); anonymous or authenticated invitee with <see cref="CompanyRegisterRequest.InvitationToken"/> (joins inviter's org, role User); or platform <see cref="UserRole.Administrator"/> (including legacy <see cref="UserRole.SuperAdmin"/> stored value) provisioning a customer while signed in.
        /// </summary>
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CompanyRegisterRequest register)
        {
            try
            {
                if (register == null)
                    return ApiErrorHelper.BadRequest("InvalidRequest", "Please provide email, company name, and password.");

                bool isAuthenticated = User?.Identity?.IsAuthenticated == true;
                bool isPlatformAdmin = isAuthenticated && await IsPlatformAdminByDbAsync();
                bool hasInvitationToken = !string.IsNullOrWhiteSpace(register.InvitationToken?.Trim());

                // Logged-in users without platform admin role may only complete invite signup (invitation token); platform admins may register customers on behalf of others.
                if (isAuthenticated && !isPlatformAdmin && !hasInvitationToken)
                    return ApiErrorHelper.Forbidden("SuperAdminOnly", "Only an Administrator can register customers while signed in. Sign out to self-register, or use your invitation link including the token.");

                var (success, message, user) = await _authService.RegisterCompanyAsync(register);

                if (!success)
                {
                    var (errorCode, userMessage) = MapRegisterError(message);
                    return ApiErrorHelper.BadRequest(errorCode, userMessage);
                }

                // When a platform admin creates the account, send the password to the customer's email
                if (isPlatformAdmin && !string.IsNullOrWhiteSpace(register.Password))
                {
                    try
                    {
                        await _authService.SendNewCustomerPasswordEmailAsync(user!.Email, user.CompanyName, register.Password);
                    }
                    catch
                    {
                        // Don't fail registration if email fails; customer is already created
                    }
                }

                var usedInvitation = !string.IsNullOrWhiteSpace(register.InvitationToken?.Trim());
                return Ok(new
                {
                    message,
                    userId = user!.Id,
                    userEmail = user.Email,
                    companyName = user.CompanyName,
                    organizationId = user.OrganizationId,
                    role = user.Role.ToString(),
                    organizationRole = user.OrganizationRole,
                    invitationAccepted = usedInvitation
                });
            }
            catch (Exception ex)
            {
                return ApiErrorHelper.ServerError("RegistrationFailed", "We could not complete registration. Please try again or contact support.", ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            try
            {
                if (login == null)
                    return ApiErrorHelper.BadRequest("InvalidRequest", "Please provide email and password.");

                var (success, message, user) = await _authService.LoginCompanyAsync(login);

                if (!success)
                    return ApiErrorHelper.Unauthorized("InvalidCredentials", "Invalid email or password. Please check and try again.");

                if (user!.TwoFactorEnabled)
                {
                    var tempToken = _authService.GenerateTwoFactorPendingToken(user.Id, user.Email);
                    return Ok(new
                    {
                        requiresTwoFactor = true,
                        message = "Enter the 6-digit code from your authenticator app.",
                        tempToken
                    });
                }

                var token = _authService.GenerateJwtToken(user);

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.UtcNow.AddHours(8)
                };

                Response.Cookies.Append("auth_token", token, cookieOptions);

                // isSuperAdmin: legacy JSON name; true for platform Administrator (includes legacy SuperAdmin enum value).
                bool isPlatformAdministrator = user.Role.IsPlatformAdministrator();

                return Ok(new
                {
                    message = "Login successful",
                    userId = user.Id,
                    isSuperAdmin = isPlatformAdministrator,
                    organizationId = user.OrganizationId,
                    role = user.Role.ToString(),
                    organizationRole = user.OrganizationRole
                });
            }
            catch (Exception ex)
            {
                return ApiErrorHelper.ServerError("LoginFailed", "We could not sign you in. Please try again or contact support.", ex.Message);
            }
        }

        /// <summary>Complete login when 2FA is enabled. Send tempToken and code from authenticator app.</summary>
        [AllowAnonymous]
        [HttpPost("verify-2fa")]
        public async Task<IActionResult> VerifyTwoFactor([FromBody] VerifyTwoFactorRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.TempToken) || string.IsNullOrWhiteSpace(request.Code))
                    return ApiErrorHelper.BadRequest("InvalidRequest", "tempToken and code are required.");

                var (userId, email) = _authService.ValidateTwoFactorPendingToken(request.TempToken.Trim());
                if (userId == null)
                    return ApiErrorHelper.Unauthorized("InvalidOrExpiredToken", "Invalid or expired login. Please sign in again.");

                var valid = await _authService.VerifyTwoFactorCodeAsync(userId.Value, request.Code.Trim());
                if (!valid)
                    return ApiErrorHelper.Unauthorized("InvalidCode", "Invalid or expired code. Please try again.");

                var user = await _authService.GetCompanyByIdAsync(userId.Value);
                if (user == null)
                    return ApiErrorHelper.Unauthorized("UserNotFound", "User not found.");

                var token = _authService.GenerateJwtToken(user);
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.UtcNow.AddHours(8)
                };
                Response.Cookies.Append("auth_token", token, cookieOptions);

                bool isPlatformAdministrator = user.Role.IsPlatformAdministrator();
                return Ok(new
                {
                    message = "Login successful",
                    userId = user.Id,
                    isSuperAdmin = isPlatformAdministrator,
                    organizationId = user.OrganizationId,
                    role = user.Role.ToString(),
                    organizationRole = user.OrganizationRole
                });
            }
            catch (Exception ex)
            {
                return ApiErrorHelper.ServerError("Verify2FAFailed", "Verification failed. Please try again.", ex.Message);
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                if (request?.Email == null)
                    return ApiErrorHelper.BadRequest("InvalidRequest", "Please provide your email address.");

                var (success, message) = await _authService.ForgotPasswordAsync(request);
                if (!success)
                    return ApiErrorHelper.BadRequest("NoAccountFound", "No account found with this email. Please check the address or register.");
                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return ApiErrorHelper.ServerError("ForgotPasswordFailed", "We could not process your request. Please try again later.", ex.Message);
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                if (request == null)
                    return ApiErrorHelper.BadRequest("InvalidRequest", "Please provide token and new password.");

                var (success, message) = await _authService.ResetPasswordAsync(request);
                if (!success)
                {
                    var (errorCode, userMessage) = MapResetPasswordError(message);
                    return ApiErrorHelper.BadRequest(errorCode, userMessage);
                }
                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return ApiErrorHelper.ServerError("ResetPasswordFailed", "We could not reset your password. Please try again or use the link from your email again.", ex.Message);
            }
        }

        /// <summary>Start 2FA setup. Returns secret and QR URL to scan with authenticator app. Then call POST 2fa/enable with the 6-digit code.</summary>
        [HttpGet("2fa/setup")]
        [Authorize]
        public async Task<IActionResult> TwoFactorSetup()
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");
            var result = await _authService.StartTwoFactorSetupAsync(userId);
            if (result == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");
            return Ok(new { secretBase32 = result.Value.secretBase32, qrCodeUrl = result.Value.qrCodeUrl });
        }

        /// <summary>Enable 2FA after scanning QR. Body: { "code": "123456" }.</summary>
        [HttpPost("2fa/enable")]
        [Authorize]
        public async Task<IActionResult> TwoFactorEnable([FromBody] TwoFactorCodeRequest request)
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");
            if (request?.Code == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "code is required.");
            var (success, message) = await _authService.EnableTwoFactorAsync(userId, request.Code.Trim());
            if (!success)
                return ApiErrorHelper.BadRequest("Enable2FAFailed", message);
            return Ok(new { message });
        }

        /// <summary>Disable 2FA for the current user.</summary>
        [HttpPost("2fa/disable")]
        [Authorize]
        public async Task<IActionResult> TwoFactorDisable()
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");
            await _authService.DisableTwoFactorAsync(userId);
            return Ok(new { message = "Two-factor authentication disabled." });
        }

        [HttpGet("me")]
        [Authorize]
        public async System.Threading.Tasks.Task<IActionResult> Me()
        {
            // Company JWTs (Auth/login) store numeric user id in custom claim "UserId" and email in ClaimTypes.Email/sub.
            var userIdStr = User.FindFirstValue("UserId");
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("sub");
            var name = User.Identity?.Name ?? email;

            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var user = await _authService.GetCompanyByIdAsync(userId);
            if (user == null)
                return ApiErrorHelper.Unauthorized("UserNotFound", "User not found.");

            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;
            var scopedUserId = scoped.scopedUserId ?? user.Id;
            var scopedUser = scopedUserId == user.Id ? user : await _authService.GetCompanyByIdAsync(scopedUserId);
            var scopedUserEmail = scopedUser?.Email ?? user.Email;

            bool isPlatformAdministrator = user.Role.IsPlatformAdministrator();
            bool twoFactorEnabled = user.TwoFactorEnabled;

            return Ok(new
            {
                userId = user.Id,
                email = user.Email,
                name = user.CompanyName ?? name,
                isSuperAdmin = isPlatformAdministrator,
                twoFactorEnabled,
                organizationId = user.OrganizationId,
                role = user.Role.ToString(),
                organizationRole = user.OrganizationRole,
                activeAdministrationId = user.ActiveAdministrationId,
                scopedUserId,
                scopedUserEmail
            });
        }

        // ---------- Platform Administrator: customer management (add = register above; list, get, update, delete below) ----------

        /// <summary>
        /// List users with optional search and pagination.
        /// Platform Administrators (<see cref="UserRole.Administrator"/>, including legacy <see cref="UserRole.SuperAdmin"/>) see all users across organizations.
        /// Everyone else is limited to their own organization. Normal users are read-only; use <see cref="CanManageCustomers"/> for management actions.
        /// Only administrators may use status filters other than active (deleted / all).
        /// </summary>
        /// <param name="search">Filter by company name or email (partial match).</param>
        /// <param name="status">Optional status filter: active, deleted, or all.</param>
        /// <param name="page">Page number (1-based). Default 1.</param>
        /// <param name="pageSize">Items per page. Default 10.</param>
        [HttpGet("customers")]
        [Authorize]
        public async Task<IActionResult> ListCustomers([FromQuery] string search = null, [FromQuery] string status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var actor = await GetCurrentActorAsync();
            if (actor.errorResult != null)
                return actor.errorResult;

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "active" : status.Trim().ToLowerInvariant();
            if (normalizedStatus != "active" && normalizedStatus != "deleted" && normalizedStatus != "all")
            {
                return ApiErrorHelper.BadRequest("InvalidStatus", "status must be one of: active, deleted, all.");
            }

            if (!CanManageCustomers(actor.user!) && normalizedStatus != "active")
            {
                return ApiErrorHelper.Forbidden(
                    "StatusFilterNotAllowed",
                    "Only administrators can filter by deactivated or all users.");
            }

            var usersQuery = _db.ScansysUsers.AsNoTracking().AsQueryable();
            if (normalizedStatus == "active")
            {
                usersQuery = usersQuery.Where(u => !u.IsDeleted);
            }
            else if (normalizedStatus == "deleted")
            {
                usersQuery = usersQuery.Where(u => u.IsDeleted);
            }
            if (!IsPlatformWideCustomerAdmin(actor.user!))
            {
                if (!actor.user.OrganizationId.HasValue)
                    return ApiErrorHelper.Forbidden("OrganizationRequired", "Your account is not linked to an organization.");
                var orgId = actor.user.OrganizationId.Value;
                var orgIsDeleted = await _db.Organizations.AsNoTracking()
                    .AnyAsync(o => o.Id == orgId && o.DeletedAt != null);
                if (orgIsDeleted)
                    return ApiErrorHelper.Forbidden("OrganizationInactive", "Your organization is inactive.");
                usersQuery = usersQuery.Where(u => u.OrganizationId == orgId);
            }

            if (normalizedStatus != "deleted")
            {
                usersQuery = usersQuery.Where(u =>
                    !u.OrganizationId.HasValue ||
                    _db.Organizations.Any(o => o.Id == u.OrganizationId.Value && o.DeletedAt == null));
            }

            var term = (search ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(term))
            {
                usersQuery = usersQuery.Where(u =>
                    (u.Email != null && u.Email.Contains(term)) ||
                    (u.CompanyName != null && u.CompanyName.Contains(term)));
            }

            var totalCount = await usersQuery.CountAsync();
            var users = await usersQuery
                .OrderBy(u => u.Email)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var creatorIds = users
                .Where(u => u.CreatedByUserId.HasValue)
                .Select(u => u.CreatedByUserId!.Value)
                .Distinct()
                .ToList();
            var creators = await _db.ScansysUsers.AsNoTracking()
                .Where(u => creatorIds.Contains(u.Id) && !u.IsDeleted)
                .Select(u => new { u.Id, u.Email, u.CompanyName, u.OrganizationRole })
                .ToDictionaryAsync(x => x.Id, x => new
                {
                    x.Email,
                    x.CompanyName,
                    role = x.OrganizationRole
                });

            var organizationIds = users
                .Where(u => u.OrganizationId.HasValue)
                .Select(u => u.OrganizationId!.Value)
                .Distinct()
                .ToList();
            var organizations = await _db.Organizations.AsNoTracking()
                .Where(o => organizationIds.Contains(o.Id) && o.DeletedAt == null)
                .Select(o => new { o.Id, o.Name, o.Status })
                .ToDictionaryAsync(x => x.Id, x => new { x.Name, x.Status });

            int totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
            return Ok(new
            {
                items = users.Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.CompanyName,
                    role = u.Role.ToString(),
                    organizationRole = u.OrganizationRole,
                    u.OrganizationId,
                    organization = u.OrganizationId.HasValue && organizations.ContainsKey(u.OrganizationId.Value)
                        ? organizations[u.OrganizationId.Value]
                        : null,
                    u.CreatedByUserId,
                    createdBy = u.CreatedByUserId.HasValue && creators.ContainsKey(u.CreatedByUserId.Value)
                        ? creators[u.CreatedByUserId.Value]
                        : null,
                }),
                totalCount,
                page,
                pageSize,
                totalPages
            });
        }

        /// <summary>Get user by ID. Platform admins can access any user; others only within their organization.</summary>
        [HttpGet("customers/{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetCustomer(Guid id)
        {
            var actor = await GetCurrentActorAsync();
            if (actor.errorResult != null)
                return actor.errorResult;

            var user = await _authService.GetCompanyByIdAsync(id);
            if (user == null)
                return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            if (user.OrganizationId.HasValue)
            {
                var orgIsDeleted = await _db.Organizations.AsNoTracking()
                    .AnyAsync(o => o.Id == user.OrganizationId.Value && o.DeletedAt != null);
                if (orgIsDeleted)
                    return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            }

            if (!IsPlatformWideCustomerAdmin(actor.user!))
            {
                if (!actor.user.OrganizationId.HasValue || actor.user.OrganizationId != user.OrganizationId)
                    return ApiErrorHelper.Forbidden("AccessDenied", "You can only view users within your organization.");
            }

            object? createdBy = null;
            if (user.CreatedByUserId.HasValue)
            {
                var creator = await _db.ScansysUsers.AsNoTracking()
                    .Where(u => u.Id == user.CreatedByUserId.Value)
                    .Select(u => new { u.Email, u.CompanyName, role = u.OrganizationRole })
                    .FirstOrDefaultAsync();
                createdBy = creator;
            }

            object? organization = null;
            if (user.OrganizationId.HasValue)
            {
                var org = await _db.Organizations.AsNoTracking()
                    .Where(o => o.Id == user.OrganizationId.Value && o.DeletedAt == null)
                    .Select(o => new { o.Name, o.Status })
                    .FirstOrDefaultAsync();
                organization = org;
            }

            return Ok(new
            {
                user.Id,
                user.Email,
                user.CompanyName,
                role = user.Role.ToString(),
                organizationRole = user.OrganizationRole,
                user.OrganizationId,
                organization,
                user.CreatedByUserId,
                createdBy
            });
        }

        /// <summary>Update customer. Organization admins can manage users within their own organization; platform Administrators can manage all.</summary>
        [HttpPut("customers/{id:guid}")]
        [Authorize]
        public async Task<IActionResult> UpdateCustomer(Guid id, [FromBody] UpdateCompanyRequest request)
        {
            var actor = await GetCurrentActorAsync();
            if (actor.errorResult != null)
                return actor.errorResult;
            if (!CanManageCustomers(actor.user!))
                return ApiErrorHelper.Forbidden("AccessDenied", "Only administrators can update customers.");

            var target = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (target == null)
                return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            if (!IsPlatformWideCustomerAdmin(actor.user!))
            {
                if (!actor.user.OrganizationId.HasValue || target.OrganizationId != actor.user.OrganizationId)
                    return ApiErrorHelper.Forbidden("AccessDenied", "You can only update users within your organization.");
            }

            var (success, message) = await _authService.UpdateCompanyAsync(id, request);
            if (!success)
                return ApiErrorHelper.BadRequest("UpdateFailed", message);
            return Ok(new { message });
        }

        /// <summary>Update customer platform role (Administrator/User). Same access as <see cref="UpdateCustomer"/>: platform Administrator (any org); or organization Administrator for users in their organization.</summary>
        [HttpPut("customers/{id:guid}/platform-role")]
        [Authorize]
        public async Task<IActionResult> UpdateCustomerPlatformRole(Guid id, [FromBody] UpdateCustomerRoleRequest request)
        {
            var actor = await GetCurrentActorAsync();
            if (actor.errorResult != null)
                return actor.errorResult;
            if (!CanManageCustomers(actor.user!))
                return ApiErrorHelper.Forbidden("AccessDenied", "Only administrators can update customer roles.");

            if (request == null || string.IsNullOrWhiteSpace(request.Role))
                return ApiErrorHelper.BadRequest("InvalidRequest", "Role is required.");

            var actorIdStr = User?.FindFirstValue("UserId");
            if (Guid.TryParse(actorIdStr, out var actorId) && actorId == id)
                return ApiErrorHelper.BadRequest("InvalidRequest", "You cannot change your own platform role.");

            var target = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (target == null)
                return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            if (!IsPlatformWideCustomerAdmin(actor.user!))
            {
                if (!actor.user.OrganizationId.HasValue || target.OrganizationId != actor.user.OrganizationId)
                    return ApiErrorHelper.Forbidden("AccessDenied", "You can only update users within your organization.");
            }

            var (success, message) = await _authService.UpdateCompanyPlatformRoleAsync(id, request.Role.Trim());
            if (!success)
                return ApiErrorHelper.BadRequest("UpdateRoleFailed", message);
            return Ok(new { message });
        }

        /// <summary>Delete customer. Organization admins can manage users within their own organization; platform Administrators can manage all.</summary>
        [HttpDelete("customers/{id:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            var actor = await GetCurrentActorAsync();
            if (actor.errorResult != null)
                return actor.errorResult;
            if (!CanManageCustomers(actor.user!))
                return ApiErrorHelper.Forbidden("AccessDenied", "Only administrators can delete customers.");

            var actorIdStr = User?.FindFirstValue("UserId");
            if (Guid.TryParse(actorIdStr, out var actorId) && actorId == id)
                return ApiErrorHelper.BadRequest("InvalidRequest", "You cannot delete yourself via this endpoint.");

            var target = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (target == null)
                return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            if (!IsPlatformWideCustomerAdmin(actor.user!))
            {
                if (!actor.user.OrganizationId.HasValue || target.OrganizationId != actor.user.OrganizationId)
                    return ApiErrorHelper.Forbidden("AccessDenied", "You can only delete users within your organization.");
            }

            var deleted = await _authService.DeleteCompanyAsync(id);
            if (!deleted)
                return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            return NoContent();
        }

        /// <summary>Restore soft-deleted customer. Organization admins can restore users within their own organization; platform Administrators can restore all.</summary>
        [HttpPost("customers/{id:guid}/restore")]
        [Authorize]
        public async Task<IActionResult> RestoreCustomer(Guid id)
        {
            var actor = await GetCurrentActorAsync();
            if (actor.errorResult != null)
                return actor.errorResult;
            if (!CanManageCustomers(actor.user!))
                return ApiErrorHelper.Forbidden("AccessDenied", "Only administrators can restore customers.");

            var actorIdStr = User?.FindFirstValue("UserId");
            if (Guid.TryParse(actorIdStr, out var actorId) && actorId == id)
                return ApiErrorHelper.BadRequest("InvalidRequest", "You cannot restore yourself via this endpoint.");

            var target = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (target == null)
                return ApiErrorHelper.NotFound("NotFound", "Customer not found.");
            if (!IsPlatformWideCustomerAdmin(actor.user!))
            {
                if (!actor.user.OrganizationId.HasValue || target.OrganizationId != actor.user.OrganizationId)
                    return ApiErrorHelper.Forbidden("AccessDenied", "You can only restore users within your organization.");
            }

            var (success, message) = await _authService.RestoreCompanyAsync(id);
            if (!success)
                return ApiErrorHelper.BadRequest("RestoreFailed", message);
            return Ok(new { message });
        }

        /// <summary>Matches platform-wide admin used elsewhere (login <c>isSuperAdmin</c> flag, <see cref="IsPlatformWideCustomerAdmin"/>).</summary>
        private async Task<bool> IsPlatformAdminByDbAsync()
        {
            var userIdStr = User?.FindFirstValue("UserId");
            if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return false;

            var user = await _db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.Id == userId && !u.IsDeleted)
                .Select(u => new { u.Role })
                .FirstOrDefaultAsync();

            return user != null && user.Role.IsPlatformAdministrator();
        }

        private async Task<(IActionResult? errorResult, Users? user)> GetCurrentActorAsync()
        {
            var userIdStr = User?.FindFirstValue("UserId");
            if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return (ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue."), null);

            var user = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
            if (user == null)
                return (ApiErrorHelper.NotFound("UserNotFound", "User not found."), null);

            return (null, user);
        }

        private static bool CanManageCustomers(Users user)
        {
            if (user.Role.IsPlatformAdministrator())
                return true;
            return string.Equals(user.OrganizationRole, "Administrator", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Platform Administrator (including legacy <see cref="UserRole.SuperAdmin"/> value) — can list/get users across all organizations.</summary>
        private static bool IsPlatformWideCustomerAdmin(Users user) =>
            user.Role.IsPlatformAdministrator();

        private static (string errorCode, string userMessage) MapRegisterError(string serviceMessage)
        {
            if (serviceMessage.Contains("already registered", StringComparison.OrdinalIgnoreCase))
                return ("EmailAlreadyRegistered", "An account with this email already exists. Sign in or use a different email.");
            if (serviceMessage.Contains("Passwords do not match", StringComparison.OrdinalIgnoreCase))
                return ("PasswordsDoNotMatch", "Password and confirmation do not match. Please enter them again.");
            return ("RegistrationFailed", serviceMessage);
        }

        private static (string errorCode, string userMessage) MapResetPasswordError(string serviceMessage)
        {
            if (serviceMessage.Contains("token", StringComparison.OrdinalIgnoreCase))
                return ("InvalidOrExpiredToken", "This reset link is invalid or has expired. Request a new password reset.");
            if (serviceMessage.Contains("Passwords do not match", StringComparison.OrdinalIgnoreCase))
                return ("PasswordsDoNotMatch", "New password and confirmation do not match. Please enter them again.");
            return ("ResetPasswordFailed", serviceMessage);
        }

        public class UpdateCustomerRoleRequest
        {
            [Required]
            public string Role { get; set; } = string.Empty;
        }
    }
}
