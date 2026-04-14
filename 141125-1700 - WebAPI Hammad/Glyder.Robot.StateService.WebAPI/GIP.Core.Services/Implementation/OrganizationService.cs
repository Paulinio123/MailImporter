using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GIP.Core.Services
{
    public class OrganizationService
    {
        private readonly DataContext _db;
        private readonly IConfiguration _configuration;

        public OrganizationService(DataContext db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        public async Task<Users?> GetUserAsync(Guid userId)
        {
            return await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> IsOrganizationAdministratorAsync(Guid userId)
        {
            var user = await GetUserAsync(userId);
            return user != null &&
                   user.OrganizationId.HasValue &&
                   string.Equals(user.OrganizationRole, "Administrator", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<List<OrganizationalSettings>> GetAdministrationsAsync(Guid organizationId)
        {
            return await _db.OrganizationalSettings
                .AsNoTracking()
                .Where(a => a.OrganizationId == organizationId && a.DeletedAt == null)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<OrganizationalSettings> CreateAdministrationAsync(
            Guid organizationId,
            Guid createdByUserId,
            string name,
            AdministrationDetailsInput details)
        {
            var trimmedName = (name ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(trimmedName))
                throw new ArgumentException("Administration name is required.");
            if (details == null)
                throw new ArgumentException("Administration details are required.");

            var exists = await _db.OrganizationalSettings.AnyAsync(a =>
                a.OrganizationId == organizationId &&
                a.DeletedAt == null &&
                a.Name == trimmedName);
            if (exists)
                throw new InvalidOperationException("Administration already exists with this name.");

            var administration = new OrganizationalSettings
            {
                OrganizationId = organizationId,
                Name = trimmedName,
                IsPrimary = false,
                CompanyName = details.CompanyName.Trim(),
                AdministrationNumber = Normalize(details.AdministrationNumber),
                PhoneNumber = Normalize(details.PhoneNumber),
                EmailAddress = Normalize(details.EmailAddress),
                Website = Normalize(details.Website),
                ContactPersonName = Normalize(details.ContactPersonName),
                ContactPersonEmail = Normalize(details.ContactPersonEmail),
                ContactPersonPhone = Normalize(details.ContactPersonPhone),
                StreetAndNumber = details.StreetAndNumber.Trim(),
                PostalCode = details.PostalCode.Trim(),
                City = details.City.Trim(),
                Country = details.Country.Trim(),
                ChamberOfCommerceNumber = details.ChamberOfCommerceNumber.Trim(),
                VatNumber = Normalize(details.VatNumber),
                Iban = Normalize(details.Iban),
                GAccount = Normalize(details.GAccount),
                GlnNumber = Normalize(details.GlnNumber),
                OinOrOino = Normalize(details.OinOrOino),
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            };

            _db.OrganizationalSettings.Add(administration);
            await _db.SaveChangesAsync();
            return administration;
        }

        public async Task<(bool success, string message)> SetActiveAdministrationAsync(Guid userId, int administrationId)
        {
            var user = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return (false, "User not found.");
            if (!user.OrganizationId.HasValue)
                return (false, "User is not linked to an organization.");

            var administration = await _db.OrganizationalSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.Id == administrationId &&
                    a.OrganizationId == user.OrganizationId.Value &&
                    a.DeletedAt == null);

            if (administration == null)
                return (false, "Administration not found for current organization.");

            user.ActiveAdministrationId = administrationId;
            await _db.SaveChangesAsync();
            return (true, "Active administration updated.");
        }

        public async Task<(bool success, string message, OrganizationInvitation? invitation)> CreateInvitationAsync(
            Guid inviterUserId,
            Guid organizationId,
            string inviteeEmail,
            string role)
        {
            var normalizedEmail = (inviteeEmail ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                return (false, "Invitee email is required.", null);

            // Invitations no longer carry role. All invitees join as User by default.
            var normalizedRole = "User";

            var inviter = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == inviterUserId);
            if (inviter == null || !inviter.OrganizationId.HasValue || inviter.OrganizationId.Value != organizationId)
                return (false, "Inviter is not linked to this organization.", null);

            var existingUser = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
            if (existingUser != null && existingUser.OrganizationId == organizationId)
                return (false, "User already belongs to this organization.", null);

            var administrationId = inviter.ActiveAdministrationId;
            if (!administrationId.HasValue)
            {
                administrationId = await _db.OrganizationalSettings
                    .AsNoTracking()
                    .Where(a => a.OrganizationId == organizationId && a.DeletedAt == null)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.Id)
                    .Select(a => (int?)a.Id)
                    .FirstOrDefaultAsync();
            }

            var token = Guid.NewGuid().ToString("N");
            var invitation = new OrganizationInvitation
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                AdministrationId = administrationId,
                InviteeEmail = normalizedEmail,
                Role = normalizedRole,
                InvitationToken = token,
                InvitedByUserId = inviterUserId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "pending"
            };

            _db.OrganizationInvitations.Add(invitation);
            await _db.SaveChangesAsync();

            await SendInvitationEmailAsync(invitation);
            return (true, "Invitation sent.", invitation);
        }

        public async Task<(bool success, string message)> AcceptInvitationAsync(string token, Guid userId)
        {
            var invitation = await _db.OrganizationInvitations
                .FirstOrDefaultAsync(i => i.InvitationToken == token);
            if (invitation == null)
                return (false, "Invitation not found or already used.");

            var user = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
            if (user == null)
                return (false, "User not found.");
            if (!string.Equals(user.Email, invitation.InviteeEmail, StringComparison.OrdinalIgnoreCase))
                return (false, "Invitation email does not match the signed-in user.");

            if (string.Equals(invitation.Status, "accepted", StringComparison.OrdinalIgnoreCase))
            {
                if (user.OrganizationId == invitation.OrganizationId)
                    return (true, "Invitation was already accepted.");
                return (false, "Invitation was already used.");
            }

            if (!string.Equals(invitation.Status, "pending", StringComparison.OrdinalIgnoreCase))
                return (false, "Invitation not found or already used.");
            if (invitation.ExpiresAt < DateTime.UtcNow)
                return (false, "Invitation has expired.");

            user.OrganizationId = invitation.OrganizationId;
            // All invitees join as User. Promotion to Administrator is done explicitly by an Administrator.
            user.OrganizationRole = "User";
            if (!user.Role.IsPlatformAdministrator())
                user.Role = UserRole.User;
            user.CreatedByUserId = invitation.InvitedByUserId;

            if (invitation.AdministrationId.HasValue)
            {
                var invitedAdministrationExists = await _db.OrganizationalSettings
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == invitation.AdministrationId.Value &&
                        x.OrganizationId == invitation.OrganizationId &&
                        x.DeletedAt == null);

                user.ActiveAdministrationId = invitedAdministrationExists
                    ? invitation.AdministrationId
                    : null;
            }

            if (!user.ActiveAdministrationId.HasValue)
            {
                var defaultAdministration = await _db.OrganizationalSettings
                    .AsNoTracking()
                    .Where(x => x.OrganizationId == invitation.OrganizationId && x.DeletedAt == null)
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenBy(x => x.Id)
                    .FirstOrDefaultAsync();
                user.ActiveAdministrationId = defaultAdministration?.Id;
            }

            invitation.Status = "accepted";
            invitation.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return (true, "Invitation accepted successfully.");
        }

        public async Task<(bool success, string message)> AssignRoleAsync(Guid adminUserId, Guid targetUserId, string role)
        {
            var admin = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == adminUserId);
            var target = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == targetUserId);
            if (admin == null || target == null)
                return (false, "User not found.");
            var isPlatformAdmin = admin.Role.IsPlatformAdministrator();
            var isOrganizationAdmin = string.Equals(admin.OrganizationRole, "Administrator", StringComparison.OrdinalIgnoreCase);
            if (!isPlatformAdmin && !isOrganizationAdmin)
                return (false, "Only administrators can assign organization roles.");
            if (!admin.OrganizationId.HasValue)
                return (false, "Your account is not linked to an organization.");
            if (!target.OrganizationId.HasValue)
                return (false, "Target user is not linked to an organization.");
            if (!isPlatformAdmin && admin.OrganizationId.Value != target.OrganizationId.Value)
                return (false, "You can only manage users within your organization.");
            if (adminUserId == targetUserId)
                return (false, "You cannot change your own role.");

            var normalizedRole = NormalizeRole(role);
            if (normalizedRole == null)
                return (false, "Role must be Administrator or User.");

            // OrganizationRole = delegated org admin vs org user. Platform access stays on Users.Role (UserRole), not changed here.
            target.OrganizationRole = normalizedRole;
            // Keep audit trail of who promoted a user to organization administrator.
            if (string.Equals(normalizedRole, "Administrator", StringComparison.OrdinalIgnoreCase))
                target.CreatedByUserId = adminUserId;
            await _db.SaveChangesAsync();
            return (true, "Role updated successfully.");
        }

        /// <summary>
        /// Platform administrators can move their working context to any organization; existing org-scoped APIs then apply to that org.
        /// </summary>
        public async Task<(bool success, string message)> SetPlatformOrganizationContextAsync(Guid userId, Guid organizationId)
        {
            var user = await _db.ScansysUsers.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return (false, "User not found.");
            if (!user.Role.IsPlatformAdministrator())
                return (false, "Only platform administrators can switch organization context.");

            var orgExists = await _db.Organizations
                .AsNoTracking()
                .AnyAsync(o => o.Id == organizationId && o.DeletedAt == null);
            if (!orgExists)
                return (false, "Organization not found.");

            var defaultAdministrationId = await _db.OrganizationalSettings
                .AsNoTracking()
                .Where(a => a.OrganizationId == organizationId && a.DeletedAt == null)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.Id)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync();

            user.OrganizationId = organizationId;
            user.ActiveAdministrationId = defaultAdministrationId;
            await _db.SaveChangesAsync();
            return (true, "Organization context updated.");
        }

        public async Task<PagedOrganizationSummaryResult> ListAllOrganizationsSummaryAsync(
            string? search,
            string? organizationRole,
            string? status,
            int page,
            int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
            var normalizedRole = NormalizeRole(organizationRole);
            var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim();

            // Source of truth for tenant membership:
            // one organization = users sharing the same OrganizationId.
            var orgIds = await _db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.OrganizationId.HasValue)
                .Select(u => u.OrganizationId!.Value)
                .Distinct()
                .ToListAsync();
            if (orgIds.Count == 0)
            {
                return new PagedOrganizationSummaryResult
                {
                    Items = new List<OrganizationSummaryRow>(),
                    TotalCount = 0,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = 0
                };
            }

            var orgs = await _db.Organizations
                .AsNoTracking()
                .Where(o => orgIds.Contains(o.Id) && o.DeletedAt == null)
                .ToListAsync();

            var userCounts = await _db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.OrganizationId.HasValue && orgIds.Contains(u.OrganizationId.Value))
                .GroupBy(u => u.OrganizationId!.Value)
                .Select(g => new { OrgId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.OrgId, x => x.Count);

            var adminCounts = await _db.OrganizationalSettings
                .AsNoTracking()
                .Where(a => orgIds.Contains(a.OrganizationId) && a.DeletedAt == null)
                .GroupBy(a => a.OrganizationId)
                .Select(g => new { OrgId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.OrgId, x => x.Count);

            // Fallback name from users when Organizations row/name is missing.
            var orgNameFallbacks = await _db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.OrganizationId.HasValue && orgIds.Contains(u.OrganizationId.Value))
                .GroupBy(u => u.OrganizationId!.Value)
                .Select(g => new
                {
                    OrgId = g.Key,
                    Name = g.Select(x => x.CompanyName).FirstOrDefault(),
                    Role = g
                        .Where(x => x.OrganizationRole == "Administrator" || x.OrganizationRole == "User")
                        .Select(x => x.OrganizationRole)
                        .FirstOrDefault()
                })
                .ToDictionaryAsync(x => x.OrgId, x => new { x.Name, x.Role });

            var creatorRoles = await _db.Organizations
                .AsNoTracking()
                .Where(o => orgIds.Contains(o.Id) && o.CreatedByUserId != Guid.Empty)
                .Join(
                    _db.ScansysUsers.AsNoTracking(),
                    o => o.CreatedByUserId,
                    u => u.Id,
                    (o, u) => new { o.Id, u.OrganizationRole })
                .ToDictionaryAsync(
                    x => x.Id,
                    x => NormalizeRole(x.OrganizationRole) ?? "User");

            var allRows = orgIds.Select(orgId =>
            {
                var org = orgs.FirstOrDefault(o => o.Id == orgId);
                var fallback = orgNameFallbacks.GetValueOrDefault(orgId);
                var role = creatorRoles.GetValueOrDefault(orgId)
                    ?? NormalizeRole(fallback?.Role)
                    ?? "User";

                return new OrganizationSummaryRow
                {
                    Id = orgId,
                    Name = org?.Name ?? fallback?.Name ?? orgId.ToString(),
                    Status = org?.Status ?? "active",
                    Role = role,
                    UserCount = userCounts.TryGetValue(orgId, out var uc) ? uc : 0,
                    AdministrationCount = adminCounts.TryGetValue(orgId, out var ac) ? ac : 0
                };
            });

            var filtered = allRows.Where(row =>
                (normalizedSearch == null ||
                 row.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                 row.Id.ToString().Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)) &&
                (normalizedRole == null ||
                 string.Equals(row.Role, normalizedRole, StringComparison.OrdinalIgnoreCase)) &&
                (normalizedStatus == null ||
                 string.Equals(row.Status, normalizedStatus, StringComparison.OrdinalIgnoreCase)));

            var totalCount = filtered.Count();
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = filtered
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedOrganizationSummaryResult
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        private static string? NormalizeRole(string? role)
        {
            if (string.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase))
                return "Administrator";
            if (string.Equals(role, "User", StringComparison.OrdinalIgnoreCase))
                return "User";
            return null;
        }

        private static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            return value.Trim();
        }

        private async System.Threading.Tasks.Task SendInvitationEmailAsync(OrganizationInvitation invitation)
        {
            var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@scansys.com";
            var fromPassword = _configuration["EmailSettings:FromPassword"] ?? "";
            var appBaseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');
            var inviteUrl = $"{appBaseUrl}/accept-invitation?token={Uri.EscapeDataString(invitation.InvitationToken)}";

            if (string.IsNullOrEmpty(fromPassword))
            {
                Console.WriteLine($"[DEBUG] Invitation link for {invitation.InviteeEmail}: {inviteUrl}");
                return;
            }

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new System.Net.NetworkCredential(fromEmail, fromPassword)
            };

            var mail = new MailMessage
            {
                From = new MailAddress(fromEmail, "ScanSys"),
                Subject = "Invitation to join organization",
                Body = $@"Hello,

You were invited to join an organization in ScanSys as {invitation.Role}.

Click here to accept:
{inviteUrl}

This invitation expires on {invitation.ExpiresAt:u}."
            };
            mail.To.Add(invitation.InviteeEmail);
            await smtp.SendMailAsync(mail);
        }
    }

    public class OrganizationSummaryRow
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public string Status { get; set; } = string.Empty;
        public int UserCount { get; set; }
        public int AdministrationCount { get; set; }
    }

    public class PagedOrganizationSummaryResult
    {
        public List<OrganizationSummaryRow> Items { get; set; } = new List<OrganizationSummaryRow>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class AdministrationDetailsInput
    {
        public string CompanyName { get; set; } = string.Empty;
        public string? AdministrationNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Website { get; set; }
        public string? ContactPersonName { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? ContactPersonPhone { get; set; }
        public string StreetAndNumber { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string ChamberOfCommerceNumber { get; set; } = string.Empty;
        public string? VatNumber { get; set; }
        public string? Iban { get; set; }
        public string? GAccount { get; set; }
        public string? GlnNumber { get; set; }
        public string? OinOrOino { get; set; }
    }
}
