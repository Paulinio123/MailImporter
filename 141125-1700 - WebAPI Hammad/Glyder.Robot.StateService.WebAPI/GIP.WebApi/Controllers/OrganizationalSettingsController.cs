using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.WebApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GIP.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class OrganizationalSettingsController : ControllerBase
    {
        private readonly DataContext _db;

        public OrganizationalSettingsController(DataContext db)
        {
            _db = db;
        }

        [HttpGet("{organizationId:guid}")]
        public async Task<IActionResult> GetByOrganizationId(Guid organizationId)
        {
            if (organizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("OrganizationIdRequired", "OrganizationId is required.");

            var accessDenied = await EnsureCanAccessOrganizationSettingsAsync(organizationId);
            if (accessDenied != null)
                return accessDenied;

            var settings = await GetScopedSettingsAsync(organizationId, asNoTracking: true);

            if (settings == null)
                return ApiErrorHelper.NotFound("SettingsNotFound", "Organizational settings were not found for this user.");

            return Ok(ToResponse(settings));
        }

        [HttpPut("{organizationId:guid}")]
        public async Task<IActionResult> Upsert(Guid organizationId, [FromBody] UpsertOrganizationalSettingsRequest request)
        {
            if (organizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("OrganizationIdRequired", "OrganizationId is required.");
            if (request == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Request body is required.");
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var accessDenied = await EnsureCanAccessOrganizationSettingsAsync(organizationId);
            if (accessDenied != null)
                return accessDenied;

            var orgExists = await _db.Organizations.AnyAsync(o => o.Id == organizationId && o.DeletedAt == null);
            if (!orgExists)
                return ApiErrorHelper.NotFound("OrganizationNotFound", "Organization was not found.");

            var settings = await _db.OrganizationalSettings
                .FirstOrDefaultAsync(x => x.OrganizationId == organizationId && x.IsPrimary && x.DeletedAt == null);

            if (settings == null)
            {
                settings = new OrganizationalSettings
                {
                    OrganizationId = organizationId,
                    Name = PrimaryAdministrationDisplayName(request.CompanyName),
                    IsPrimary = true,
                    CreatedByUserId = GetCurrentUserId(),
                    CreatedAt = DateTime.UtcNow
                };
                _db.OrganizationalSettings.Add(settings);
            }

            settings.CompanyName = request.CompanyName.Trim();
            // Keep primary administration label in sync with company name unless the user chose a custom name.
            if (settings.IsPrimary && IsDefaultPrimaryAdministrationName(settings.Name))
                settings.Name = PrimaryAdministrationDisplayName(request.CompanyName);
            settings.AdministrationNumber = Normalize(request.AdministrationNumber);
            settings.PhoneNumber = Normalize(request.PhoneNumber);
            settings.EmailAddress = Normalize(request.EmailAddress);
            settings.Website = Normalize(request.Website);
            settings.ContactPersonName = Normalize(request.ContactPersonName);
            settings.ContactPersonEmail = Normalize(request.ContactPersonEmail);
            settings.ContactPersonPhone = Normalize(request.ContactPersonPhone);
            settings.StreetAndNumber = request.StreetAndNumber.Trim();
            settings.PostalCode = request.PostalCode.Trim();
            settings.City = request.City.Trim();
            settings.Country = request.Country.Trim();
            settings.ChamberOfCommerceNumber = request.ChamberOfCommerceNumber.Trim();
            settings.VatNumber = Normalize(request.VatNumber);
            settings.Iban = Normalize(request.Iban);
            settings.GAccount = Normalize(request.GAccount);
            settings.GlnNumber = Normalize(request.GlnNumber);
            settings.OinOrOino = Normalize(request.OinOrOino);
            settings.Status = "active";
            settings.DeletedAt = null;
            settings.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(ToResponse(settings));
        }

        [HttpPost("{organizationId:guid}")]
        public async Task<IActionResult> Create(Guid organizationId, [FromBody] UpsertOrganizationalSettingsRequest request)
        {
            if (organizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("OrganizationIdRequired", "OrganizationId is required.");
            if (request == null)
                return ApiErrorHelper.BadRequest("InvalidRequest", "Request body is required.");
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var accessDenied = await EnsureCanAccessOrganizationSettingsAsync(organizationId);
            if (accessDenied != null)
                return accessDenied;

            var orgExists = await _db.Organizations.AnyAsync(o => o.Id == organizationId && o.DeletedAt == null);
            if (!orgExists)
                return ApiErrorHelper.NotFound("OrganizationNotFound", "Organization was not found.");

            var existing = await _db.OrganizationalSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrganizationId == organizationId && x.IsPrimary && x.DeletedAt == null);
            if (existing != null)
            {
                return ApiErrorHelper.BadRequest(
                    "SettingsAlreadyExist",
                    "Organizational settings already exist for this user. Use PUT to update them.");
            }

            var settings = new OrganizationalSettings
            {
                OrganizationId = organizationId,
                Name = PrimaryAdministrationDisplayName(request.CompanyName),
                IsPrimary = true,
                CreatedByUserId = GetCurrentUserId(),
                CompanyName = request.CompanyName.Trim(),
                AdministrationNumber = Normalize(request.AdministrationNumber),
                PhoneNumber = Normalize(request.PhoneNumber),
                EmailAddress = Normalize(request.EmailAddress),
                Website = Normalize(request.Website),
                ContactPersonName = Normalize(request.ContactPersonName),
                ContactPersonEmail = Normalize(request.ContactPersonEmail),
                ContactPersonPhone = Normalize(request.ContactPersonPhone),
                StreetAndNumber = request.StreetAndNumber.Trim(),
                PostalCode = request.PostalCode.Trim(),
                City = request.City.Trim(),
                Country = request.Country.Trim(),
                ChamberOfCommerceNumber = request.ChamberOfCommerceNumber.Trim(),
                VatNumber = Normalize(request.VatNumber),
                Iban = Normalize(request.Iban),
                GAccount = Normalize(request.GAccount),
                GlnNumber = Normalize(request.GlnNumber),
                OinOrOino = Normalize(request.OinOrOino),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            };

            _db.OrganizationalSettings.Add(settings);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByOrganizationId), new { organizationId }, ToResponse(settings));
        }

        [HttpDelete("{organizationId:guid}")]
        public async Task<IActionResult> SoftDelete(Guid organizationId)
        {
            if (organizationId == Guid.Empty)
                return ApiErrorHelper.BadRequest("OrganizationIdRequired", "OrganizationId is required.");

            var accessDenied = await EnsureCanAccessOrganizationSettingsAsync(organizationId);
            if (accessDenied != null)
                return accessDenied;

            var settings = await _db.OrganizationalSettings
                .FirstOrDefaultAsync(x => x.OrganizationId == organizationId && x.IsPrimary && x.DeletedAt == null);

            if (settings == null)
                return ApiErrorHelper.NotFound("SettingsNotFound", "Organizational settings were not found for this user.");

            settings.Status = "deleted";
            settings.DeletedAt = DateTime.UtcNow;
            settings.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Organizational settings deleted successfully." });
        }

        private static object ToResponse(OrganizationalSettings settings) => new
        {
            settings.Id,
            settings.OrganizationId,
            settings.Name,
            settings.IsPrimary,
            settings.CompanyName,
            settings.AdministrationNumber,
            settings.PhoneNumber,
            settings.EmailAddress,
            settings.Website,
            settings.ContactPersonName,
            settings.ContactPersonEmail,
            settings.ContactPersonPhone,
            settings.StreetAndNumber,
            settings.PostalCode,
            settings.City,
            settings.Country,
            settings.ChamberOfCommerceNumber,
            settings.VatNumber,
            settings.Iban,
            settings.GAccount,
            settings.GlnNumber,
            settings.OinOrOino,
            settings.CreatedAt,
            settings.UpdatedAt,
            settings.DeletedAt,
            settings.Status
        };

        private static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            return value.Trim();
        }

        /// <summary>Display name for the primary administration row: use the legal/trading name, not a generic label.</summary>
        private static string PrimaryAdministrationDisplayName(string? companyName)
        {
            var trimmed = (companyName ?? string.Empty).Trim();
            return string.IsNullOrEmpty(trimmed) ? "Primary administration" : trimmed;
        }

        /// <summary>Legacy default before we aligned Name with CompanyName.</summary>
        private static bool IsDefaultPrimaryAdministrationName(string? name) =>
            string.IsNullOrWhiteSpace(name) ||
            string.Equals(name.Trim(), "Company Administrator", StringComparison.OrdinalIgnoreCase);

        private async Task<OrganizationalSettings?> GetScopedSettingsAsync(Guid organizationId, bool asNoTracking)
        {
            var currentUserId = GetCurrentUserId();
            int? activeAdministrationId = null;

            if (currentUserId.HasValue)
            {
                var userQuery = _db.ScansysUsers
                    .Where(u => u.Id == currentUserId.Value && u.OrganizationId == organizationId);
                if (asNoTracking)
                    userQuery = userQuery.AsNoTracking();

                activeAdministrationId = await userQuery
                    .Select(u => u.ActiveAdministrationId)
                    .FirstOrDefaultAsync();
            }

            var settingsQuery = _db.OrganizationalSettings.AsQueryable();
            if (asNoTracking)
                settingsQuery = settingsQuery.AsNoTracking();

            if (activeAdministrationId.HasValue)
            {
                var activeSettings = await settingsQuery
                    .FirstOrDefaultAsync(x =>
                        x.Id == activeAdministrationId.Value &&
                        x.OrganizationId == organizationId &&
                        x.DeletedAt == null);
                if (activeSettings != null)
                    return activeSettings;

            }

            return await settingsQuery
                .Where(x => x.OrganizationId == organizationId && x.DeletedAt == null)
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.Id)
                .FirstOrDefaultAsync();
        }

        private Guid? GetCurrentUserId()
        {
            var userIdStr = User?.Claims?.FirstOrDefault(c => c.Type == "UserId")?.Value;
            if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return null;
            return userId;
        }

        /// <summary>
        /// Tenant users may only read/write settings for their own organization. Platform roles may access any org.
        /// </summary>
        private async Task<IActionResult?> EnsureCanAccessOrganizationSettingsAsync(Guid organizationId)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue.");

            var user = await _db.ScansysUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId.Value);
            if (user == null)
                return ApiErrorHelper.Unauthorized("UserNotFound", "Your account could not be resolved.");

            if (user.Role.IsPlatformAdministrator())
                return null;

            if (user.OrganizationId != organizationId)
                return ApiErrorHelper.Forbidden(
                    "OrganizationAccessDenied",
                    "You do not have access to this organization's settings.");

            return null;
        }
    }

    public class UpsertOrganizationalSettingsRequest
    {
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
}
