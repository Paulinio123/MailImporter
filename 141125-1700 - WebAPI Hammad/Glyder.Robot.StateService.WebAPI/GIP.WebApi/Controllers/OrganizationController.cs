using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services;
using GIP.WebApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GIP.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class OrganizationController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly OrganizationService _organizationService;
        private readonly IAuthService _authService;

        public OrganizationController(DataContext db, OrganizationService organizationService, IAuthService authService)
        {
            _db = db;
            _organizationService = organizationService;
            _authService = authService;
        }

        [HttpGet("context")]
        public async Task<IActionResult> GetContext()
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var user = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == currentUserId.Value);
            if (user == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");

            if (!user.OrganizationId.HasValue)
                return ApiErrorHelper.NotFound("OrganizationNotFound", "No organization is linked to this user.");

            var organization = await _db.Organizations.AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == user.OrganizationId.Value && o.DeletedAt == null);
            if (organization == null)
                return ApiErrorHelper.NotFound("OrganizationNotFound", "Organization not found.");

            Guid? activeAdministrationOwnerUserId = null;
            string? scopedUserEmail = null;
            if (user.ActiveAdministrationId.HasValue)
            {
                var selectedAdministrationId = user.ActiveAdministrationId.Value;

                var administratorByActiveAdministration = await _db.ScansysUsers.AsNoTracking()
                    .Where(u =>
                        u.OrganizationId == organization.Id &&
                        u.ActiveAdministrationId == selectedAdministrationId &&
                        u.OrganizationRole == "Administrator")
                    .OrderBy(u => u.Id)
                    .Select(u => new { u.Id, u.Email })
                    .FirstOrDefaultAsync();

                if (administratorByActiveAdministration != null)
                {
                    activeAdministrationOwnerUserId = administratorByActiveAdministration.Id;
                    scopedUserEmail = administratorByActiveAdministration.Email;
                }

                var activeAdministration = await _db.OrganizationalSettings.AsNoTracking()
                    .FirstOrDefaultAsync(a =>
                        a.Id == selectedAdministrationId &&
                        a.OrganizationId == organization.Id &&
                        a.DeletedAt == null);
                if (!activeAdministrationOwnerUserId.HasValue)
                {
                    activeAdministrationOwnerUserId = activeAdministration?.CreatedByUserId;

                    if (activeAdministrationOwnerUserId.HasValue)
                    {
                        scopedUserEmail = await _db.ScansysUsers.AsNoTracking()
                            .Where(u => u.Id == activeAdministrationOwnerUserId.Value)
                            .Select(u => u.Email)
                            .FirstOrDefaultAsync();
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(scopedUserEmail))
                scopedUserEmail = user.Email;

            return Ok(new
            {
                organizationId = organization.Id,
                organizationName = organization.Name,
                role = user.OrganizationRole,
                activeAdministrationId = user.ActiveAdministrationId,
                scopedUserId = activeAdministrationOwnerUserId ?? user.Id,
                scopedUserEmail,
                isPlatformAdministrator = user.Role.IsPlatformAdministrator()
            });
        }

        /// <summary>Platform administrators: list all organizations (for switching context).</summary>
        [HttpGet("platform/organizations")]
        public async Task<IActionResult> ListOrganizationsForPlatformAdmin([FromQuery] PlatformOrganizationListQuery query)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var actor = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == currentUserId.Value);
            if (actor == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");
            if (!actor.Role.IsPlatformAdministrator())
                return ApiErrorHelper.Forbidden("PlatformAdminOnly", "Only platform administrators can list all organizations.");

            var result = await _organizationService.ListAllOrganizationsSummaryAsync(
                query?.Search,
                query?.Role,
                query?.Status,
                query?.Page ?? 1,
                query?.PageSize ?? 10);

            return Ok(new
            {
                items = result.Items.Select(r => new
                {
                    r.Id,
                    r.Name,
                    role = r.Role,
                    r.Status,
                    r.UserCount,
                    r.AdministrationCount
                }),
                totalCount = result.TotalCount,
                page = result.Page,
                pageSize = result.PageSize,
                totalPages = result.TotalPages
            });
        }

        /// <summary>Platform administrators: set active organization (and default administration) so all org-scoped APIs apply there. Refreshes JWT cookie.</summary>
        [HttpPost("platform/switch-organization")]
        public async Task<IActionResult> SwitchOrganizationForPlatformAdmin([FromBody] SwitchPlatformOrganizationRequest request)
        {
            if (request == null || request.OrganizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("InvalidRequest", "organizationId is required.");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var (success, message) = await _organizationService.SetPlatformOrganizationContextAsync(
                currentUserId.Value,
                request.OrganizationId);
            if (!success)
                return ApiErrorHelper.BadRequest("SwitchOrganizationFailed", message);

            var user = await _authService.GetCompanyByIdAsync(currentUserId.Value);
            if (user == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");

            var token = _authService.GenerateJwtToken(user);
            Response.Cookies.Append("auth_token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(8)
            });

            return Ok(new
            {
                message,
                organizationId = user.OrganizationId,
                activeAdministrationId = user.ActiveAdministrationId
            });
        }

        /// <summary>Platform administrators: soft delete organization and its settings.</summary>
        [HttpDelete("platform/organizations/{organizationId:guid}")]
        public async Task<IActionResult> SoftDeleteOrganizationForPlatformAdmin(Guid organizationId)
        {
            if (organizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("InvalidRequest", "organizationId is required.");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var actor = await _db.ScansysUsers.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == currentUserId.Value && !u.IsDeleted);
            if (actor == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");
            if (!actor.Role.IsPlatformAdministrator())
                return ApiErrorHelper.Forbidden("PlatformAdminOnly", "Only platform administrators can delete organizations.");
            if (actor.OrganizationId == organizationId)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Switch to another organization before deleting your current one.");

            var organization = await _db.Organizations
                .FirstOrDefaultAsync(o => o.Id == organizationId && o.DeletedAt == null);
            if (organization == null)
                return ApiErrorHelper.NotFound("OrganizationNotFound", "Organization not found.");

            var now = DateTime.UtcNow;
            organization.Status = "deleted";
            organization.DeletedAt = now;
            organization.UpdatedAt = now;

            var settings = await _db.OrganizationalSettings
                .Where(s => s.OrganizationId == organizationId && s.DeletedAt == null)
                .ToListAsync();
            foreach (var item in settings)
            {
                item.Status = "deleted";
                item.DeletedAt = now;
                item.UpdatedAt = now;
            }

            var organizationUsers = await _db.ScansysUsers
                .Where(u => u.OrganizationId == organizationId && !u.IsDeleted)
                .ToListAsync();
            foreach (var user in organizationUsers)
            {
                user.IsDeleted = true;
                user.DeletedAt = now;
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = "Organization deleted successfully." });
        }

        /// <summary>Platform administrators: restore soft-deleted organization and related settings.</summary>
        [HttpPost("platform/organizations/{organizationId:guid}/restore")]
        public async Task<IActionResult> RestoreOrganizationForPlatformAdmin(Guid organizationId)
        {
            if (organizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("InvalidRequest", "organizationId is required.");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var actor = await _db.ScansysUsers.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == currentUserId.Value && !u.IsDeleted);
            if (actor == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");
            if (!actor.Role.IsPlatformAdministrator())
                return ApiErrorHelper.Forbidden("PlatformAdminOnly", "Only platform administrators can restore organizations.");

            var organization = await _db.Organizations
                .FirstOrDefaultAsync(o => o.Id == organizationId);
            if (organization == null)
                return ApiErrorHelper.NotFound("OrganizationNotFound", "Organization not found.");
            if (organization.DeletedAt == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Organization is already active.");

            // Verification: do not restore orphaned organizations.
            var hasUsers = await _db.ScansysUsers.AsNoTracking()
                .AnyAsync(u => u.OrganizationId == organizationId);
            if (!hasUsers)
            {
                return ApiErrorHelper.BadRequest(
                    "RestoreVerificationFailed",
                    "Cannot restore organization without linked users.");
            }

            var now = DateTime.UtcNow;
            organization.Status = "active";
            organization.DeletedAt = null;
            organization.UpdatedAt = now;

            var settings = await _db.OrganizationalSettings
                .Where(s => s.OrganizationId == organizationId)
                .ToListAsync();
            foreach (var item in settings)
            {
                item.Status = "active";
                item.DeletedAt = null;
                item.UpdatedAt = now;
            }

            var organizationUsers = await _db.ScansysUsers
                .Where(u => u.OrganizationId == organizationId && u.IsDeleted)
                .ToListAsync();
            foreach (var user in organizationUsers)
            {
                user.IsDeleted = false;
                user.DeletedAt = null;
            }

            await _db.SaveChangesAsync();
            return Ok(new { message = "Organization restored successfully." });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var currentUser = await GetCurrentUserWithOrganizationAsync();
            if (currentUser.errorResult != null)
                return currentUser.errorResult;

            var users = await _db.ScansysUsers.AsNoTracking()
                .Where(u => u.OrganizationId == currentUser.organizationId && !u.IsDeleted)
                .OrderBy(u => u.Email)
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

            return Ok(users.Select(u => new
            {
                u.Id,
                u.Email,
                u.CompanyName,
                role = u.OrganizationRole,
                u.CreatedByUserId,
                createdBy = u.CreatedByUserId.HasValue
                    ? (creators.ContainsKey(u.CreatedByUserId.Value) ? creators[u.CreatedByUserId.Value] : null)
                    : null,
                u.ActiveAdministrationId
            }));
        }

        [HttpPut("users/{userId:guid}/role")]
        public async Task<IActionResult> AssignRole(Guid userId, [FromBody] AssignRoleRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Role))
                return ApiErrorHelper.BadRequest("InvalidRequest", "Role is required.");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var actor = await _db.ScansysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Id == currentUserId.Value);
            if (actor == null)
                return ApiErrorHelper.NotFound("UserNotFound", "User not found.");
            var isPlatformAdmin = actor.Role.IsPlatformAdministrator();
            var isOrganizationAdmin = string.Equals(actor.OrganizationRole, "Administrator", StringComparison.OrdinalIgnoreCase);
            if (!isPlatformAdmin && !isOrganizationAdmin)
                return ApiErrorHelper.Forbidden("AdminOnly", "Only administrators can assign organization roles.");

            var (success, message) = await _organizationService.AssignRoleAsync(currentUserId.Value, userId, request.Role.Trim());
            if (!success)
                return ApiErrorHelper.BadRequest("AssignRoleFailed", message);

            return Ok(new { message });
        }

        [HttpGet("administrations")]
        public async Task<IActionResult> GetAdministrations()
        {
            var currentUser = await GetCurrentUserWithOrganizationAsync();
            if (currentUser.errorResult != null)
                return currentUser.errorResult;

            var administrations = await _organizationService.GetAdministrationsAsync(currentUser.organizationId!.Value);
            return Ok(administrations.Select(a => new
            {
                a.Id,
                a.OrganizationId,
                a.Name,
                a.CompanyName,
                a.AdministrationNumber,
                a.PhoneNumber,
                a.EmailAddress,
                a.Website,
                a.ContactPersonName,
                a.ContactPersonEmail,
                a.ContactPersonPhone,
                a.StreetAndNumber,
                a.PostalCode,
                a.City,
                a.Country,
                a.ChamberOfCommerceNumber,
                a.VatNumber,
                a.Iban,
                a.GAccount,
                a.GlnNumber,
                a.OinOrOino,
                CreatedByUserId = (Guid?)a.CreatedByUserId,
                a.CreatedAt,
                a.UpdatedAt,
                a.Status,
                a.IsPrimary
            }));
        }

        [HttpPost("administrations")]
        public async Task<IActionResult> AddAdministration([FromBody] AddAdministrationRequest request)
        {
            if (request == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Request body is required.");
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            // Both User and Administrator can create administrations.
            var currentUser = await GetCurrentUserWithOrganizationAsync(requireAdmin: false);
            if (currentUser.errorResult != null)
                return currentUser.errorResult;

            try
            {
                var adminName = string.IsNullOrWhiteSpace(request.Name)
                    ? request.CompanyName
                    : request.Name;

                var administration = await _organizationService.CreateAdministrationAsync(
                    currentUser.organizationId!.Value,
                    currentUser.userId!.Value,
                    adminName.Trim(),
                    new AdministrationDetailsInput
                    {
                        CompanyName = request.CompanyName,
                        AdministrationNumber = request.AdministrationNumber,
                        PhoneNumber = request.PhoneNumber,
                        EmailAddress = request.EmailAddress,
                        Website = request.Website,
                        ContactPersonName = request.ContactPersonName,
                        ContactPersonEmail = request.ContactPersonEmail,
                        ContactPersonPhone = request.ContactPersonPhone,
                        StreetAndNumber = request.StreetAndNumber,
                        PostalCode = request.PostalCode,
                        City = request.City,
                        Country = request.Country,
                        ChamberOfCommerceNumber = request.ChamberOfCommerceNumber,
                        VatNumber = request.VatNumber,
                        Iban = request.Iban,
                        GAccount = request.GAccount,
                        GlnNumber = request.GlnNumber,
                        OinOrOino = request.OinOrOino
                    });

                return Ok(new
                {
                    message = "Administration created successfully.",
                    administration.Id,
                    administration.OrganizationId,
                    administration.Name,
                    administration.CompanyName,
                    administration.Status
                });
            }
            catch (Exception ex)
            {
                return ApiErrorHelper.BadRequest("CreateAdministrationFailed", ex.Message);
            }
        }

        [HttpPost("administrations/switch")]
        public async Task<IActionResult> SwitchAdministration([FromBody] SwitchAdministrationRequest request)
        {
            if (request == null || request.AdministrationId <= 0)
                return ApiErrorHelper.BadRequest("InvalidRequest", "administrationId is required.");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var (success, message) = await _organizationService.SetActiveAdministrationAsync(currentUserId.Value, request.AdministrationId);
            if (!success)
                return ApiErrorHelper.BadRequest("SwitchAdministrationFailed", message);

            return Ok(new
            {
                message,
                activeAdministrationId = request.AdministrationId
            });
        }

        [HttpGet("invitations")]
        public async Task<IActionResult> GetInvitations()
        {
            // Both User and Administrator can view invitations (administration-scoped).
            var currentUser = await GetCurrentUserWithOrganizationAsync(requireAdmin: false);
            if (currentUser.errorResult != null)
                return currentUser.errorResult;

            var invitationsQuery = _db.OrganizationInvitations.AsNoTracking()
                .Where(i =>
                    i.OrganizationId == currentUser.organizationId &&
                    i.Status == "pending");

            if (currentUser.activeAdministrationId.HasValue)
            {
                var activeAdministrationId = currentUser.activeAdministrationId.Value;
                var currentUserId = currentUser.userId!.Value;
                invitationsQuery = invitationsQuery.Where(i =>
                    i.AdministrationId == activeAdministrationId ||
                    (i.AdministrationId == null && i.InvitedByUserId == currentUserId));
            }
            else
            {
                invitationsQuery = invitationsQuery.Where(i => i.AdministrationId == null);
            }

            var invitations = await invitationsQuery
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new
                {
                    i.Id,
                    i.OrganizationId,
                    i.AdministrationId,
                    i.InviteeEmail,
                    i.Role,
                    i.InvitationToken,
                    i.InvitedByUserId,
                    i.ExpiresAt,
                    i.Status,
                    i.CreatedAt
                })
                .ToListAsync();

            return Ok(invitations);
        }

        [HttpPost("invitations")]
        public async Task<IActionResult> SendInvitation([FromBody] SendInvitationRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
                return ApiErrorHelper.BadRequest("InvalidRequest", "Email is required.");

            // Both User and Administrator can invite; role is always User by default.
            var currentUser = await GetCurrentUserWithOrganizationAsync(requireAdmin: false);
            if (currentUser.errorResult != null)
                return currentUser.errorResult;

            var (success, message, invitation) = await _organizationService.CreateInvitationAsync(
                currentUser.userId!.Value,
                currentUser.organizationId!.Value,
                request.Email.Trim(),
                role: "User");

            if (!success)
                return ApiErrorHelper.BadRequest("InvitationFailed", message);

            return Ok(new
            {
                message,
                invitationId = invitation!.Id,
                administrationId = invitation.AdministrationId,
                invitationToken = invitation.InvitationToken,
                invitationExpiresAt = invitation.ExpiresAt
            });
        }

        [HttpPost("invitations/accept")]
        public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Token))
                return ApiErrorHelper.BadRequest("InvalidRequest", "Invitation token is required.");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to accept the invitation.");

            var (success, message) = await _organizationService.AcceptInvitationAsync(request.Token.Trim(), currentUserId.Value);
            if (!success)
                return ApiErrorHelper.BadRequest("AcceptInvitationFailed", message);

            return Ok(new { message });
        }

        [AllowAnonymous]
        [HttpGet("invitations/preview")]
        public async Task<IActionResult> PreviewInvitation([FromQuery] string token)
        {
            var normalizedToken = token?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedToken))
                return ApiErrorHelper.BadRequest("InvalidRequest", "Invitation token is required.");

            var invitation = await _db.OrganizationInvitations
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.InvitationToken == normalizedToken && i.Status == "pending");

            if (invitation == null)
                return ApiErrorHelper.NotFound("InvitationNotFound", "Invitation not found or already used.");

            if (invitation.ExpiresAt < DateTime.UtcNow)
                return ApiErrorHelper.BadRequest("InvitationExpired", "Invitation has expired.");

            var organization = await _db.Organizations
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == invitation.OrganizationId && o.DeletedAt == null);

            var orgName = organization?.Name ?? string.Empty;
            var primaryAdministration = await _db.OrganizationalSettings
                .AsNoTracking()
                .Where(a =>
                    a.OrganizationId == invitation.OrganizationId &&
                    a.DeletedAt == null &&
                    (!invitation.AdministrationId.HasValue || a.Id == invitation.AdministrationId.Value))
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.Id)
                .FirstOrDefaultAsync();

            var companyName = primaryAdministration?.CompanyName;
            if (string.IsNullOrWhiteSpace(companyName))
                companyName = orgName;

            return Ok(new
            {
                invitation.InviteeEmail,
                invitation.Role,
                invitation.ExpiresAt,
                organizationId = invitation.OrganizationId,
                administrationId = invitation.AdministrationId,
                organizationName = orgName,
                companyName
            });
        }

        private Guid? GetCurrentUserId()
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return null;
            return userId;
        }

        private async Task<(IActionResult? errorResult, Guid? userId, Guid? organizationId, int? activeAdministrationId)> GetCurrentUserWithOrganizationAsync(bool requireAdmin = false)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return (ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue."), null, null, null);

            var user = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == currentUserId.Value);
            if (user == null)
                return (ApiErrorHelper.NotFound("UserNotFound", "User not found."), null, null, null);
            if (!user.OrganizationId.HasValue)
                return (ApiErrorHelper.NotFound("OrganizationNotFound", "No organization is linked to this user."), null, null, null);

            if (requireAdmin && !user.Role.IsPlatformAdministrator())
                return (ApiErrorHelper.Forbidden("AdminOnly", "Only platform administrators can perform this action."), null, null, null);

            return (null, user.Id, user.OrganizationId.Value, user.ActiveAdministrationId);
        }
    }

    public class AddAdministrationRequest
    {
        // Optional alias; if omitted we use CompanyName as Name.
        public string? Name { get; set; }

        [Required]
        public string CompanyName { get; set; } = string.Empty;
        public string? AdministrationNumber { get; set; }

        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Website { get; set; }

        public string? ContactPersonName { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? ContactPersonPhone { get; set; }

        [Required]
        public string StreetAndNumber { get; set; } = string.Empty;
        [Required]
        public string PostalCode { get; set; } = string.Empty;
        [Required]
        public string City { get; set; } = string.Empty;
        [Required]
        public string Country { get; set; } = string.Empty;

        [Required]
        public string ChamberOfCommerceNumber { get; set; } = string.Empty;
        public string? VatNumber { get; set; }
        public string? Iban { get; set; }
        public string? GAccount { get; set; }
        public string? GlnNumber { get; set; }
        public string? OinOrOino { get; set; }
    }

    public class SendInvitationRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;
    }

    public class AcceptInvitationRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;
    }

    public class SwitchAdministrationRequest
    {
        [Required]
        public int AdministrationId { get; set; }
    }

    public class AssignRoleRequest
    {
        [Required]
        public string Role { get; set; } = string.Empty;
    }

    public class SwitchPlatformOrganizationRequest
    {
        [Required]
        public Guid OrganizationId { get; set; }
    }

    public class PlatformOrganizationListQuery
    {
        public string? Search { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
