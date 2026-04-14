namespace GIP.Core.DataModels.Entities
{
    /// <summary>
    /// Platform account role. The product exposes two roles: <see cref="Administrator"/> and <see cref="User"/>.
    /// <see cref="SuperAdmin"/> is a legacy stored value only; it has the same privileges as <see cref="Administrator"/> and must not be treated differently in authorization.
    /// </summary>
    public enum UserRole
    {
        /// <summary>Legacy database value; use <see cref="Administrator"/> for new accounts. Same privileges as Administrator.</summary>
        SuperAdmin = 1,
        Administrator = 2,
        User = 3
    }

    /// <summary>Helpers for <see cref="UserRole"/>.</summary>
    public static class UserRoleExtensions
    {
        /// <summary>True for platform-level admin: <see cref="UserRole.Administrator"/> or legacy <see cref="UserRole.SuperAdmin"/>.</summary>
        public static bool IsPlatformAdministrator(this UserRole role) =>
            role == UserRole.Administrator || role == UserRole.SuperAdmin;
    }
}
