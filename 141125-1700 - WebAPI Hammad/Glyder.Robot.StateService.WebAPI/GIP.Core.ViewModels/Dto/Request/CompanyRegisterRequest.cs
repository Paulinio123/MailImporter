#nullable enable

namespace GIP.Core.ViewModels.Dto.Request
{
    public class CompanyRegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        /// <summary>Optional. When set, the new account joins that invitation's organization (same as inviter) instead of creating a new tenant.</summary>
        public string? InvitationToken { get; set; }
    }
}
