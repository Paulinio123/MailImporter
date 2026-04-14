using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;
using GIP.Core.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GIP.WebApi.Helpers
{
    /// <summary>
    /// Resolves the effective/scoped user for data access.
    /// If an active administration is selected, data is scoped to that administration's owner user.
    /// </summary>
    public static class UserScopeResolver
    {
        /// <summary>
        /// When the user's active administration is unset but they belong to an organization,
        /// picks the primary (or first) active <c>OrganizationalSettings</c> row and persists <c>ActiveAdministrationId</c> (same default as invitation acceptance).
        /// </summary>
        public static async Task<int?> GetOrAssignDefaultActiveAdministrationAsync(DataContext db, Guid userId)
        {
            var row = await db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new { u.OrganizationId, u.ActiveAdministrationId })
                .FirstOrDefaultAsync();
            if (row == null)
                return null;
            return await TryInferAndPersistActiveAdministrationAsync(db, userId, row.OrganizationId, row.ActiveAdministrationId);
        }

        private static async Task<int?> TryInferAndPersistActiveAdministrationAsync(
            DataContext db,
            Guid userId,
            Guid? organizationId,
            int? storedActiveAdministrationId)
        {
            if (storedActiveAdministrationId.HasValue)
                return storedActiveAdministrationId;

            if (!organizationId.HasValue || organizationId.Value == Guid.Empty)
                return null;

            var inferredId = await db.OrganizationalSettings
                .AsNoTracking()
                .Where(x =>
                    x.OrganizationId == organizationId.Value &&
                    x.DeletedAt == null &&
                    x.Status == "active")
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.Id)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();

            if (!inferredId.HasValue)
                return null;

            await db.ScansysUsers
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.ActiveAdministrationId, inferredId.Value));

            return inferredId;
        }

        public static async Task<(IActionResult? errorResult, Guid? scopedUserId, int? activeAdministrationId)> ResolveScopeContextAsync(
            ClaimsPrincipal principal,
            DataContext db)
        {
            var currentUserIdStr = principal.FindFirstValue("UserId");
            if (string.IsNullOrWhiteSpace(currentUserIdStr) || !Guid.TryParse(currentUserIdStr, out var currentUserId))
                return (ApiErrorHelper.Unauthorized("NotAuthenticated", "Please sign in to continue."), null, null);

            var currentUser = await db.ScansysUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == currentUserId);

            if (currentUser == null)
                return (ApiErrorHelper.NotFound("UserNotFound", "User not found."), null, null);

            var scopedUserId = currentUser.Id;
            var activeAdministrationId = await TryInferAndPersistActiveAdministrationAsync(
                db,
                currentUserId,
                currentUser.OrganizationId,
                currentUser.ActiveAdministrationId);

            if (currentUser.OrganizationId.HasValue && activeAdministrationId.HasValue)
            {
                var selectedAdministrationId = activeAdministrationId.Value;

                var administratorByActiveAdministration = await db.ScansysUsers
                    .AsNoTracking()
                    .Where(u =>
                        u.OrganizationId == currentUser.OrganizationId &&
                        u.ActiveAdministrationId == selectedAdministrationId &&
                        u.OrganizationRole == "Administrator")
                    .OrderBy(u => u.Id)
                    .FirstOrDefaultAsync();

                if (administratorByActiveAdministration != null)
                {
                    scopedUserId = administratorByActiveAdministration.Id;
                    return (null, scopedUserId, activeAdministrationId);
                }

                var activeAdministration = await db.OrganizationalSettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a =>
                        a.Id == selectedAdministrationId &&
                        a.OrganizationId == currentUser.OrganizationId.Value &&
                        a.DeletedAt == null);

                if (activeAdministration?.CreatedByUserId is Guid administrationOwnerId && administrationOwnerId != Guid.Empty)
                    scopedUserId = administrationOwnerId;
            }

            return (null, scopedUserId, activeAdministrationId);
        }

        public static async Task<(IActionResult? errorResult, Guid? scopedUserId)> ResolveScopedUserIdAsync(
            ClaimsPrincipal principal,
            DataContext db)
        {
            var scoped = await ResolveScopeContextAsync(principal, db);
            return (scoped.errorResult, scoped.scopedUserId);
        }
    }
}
