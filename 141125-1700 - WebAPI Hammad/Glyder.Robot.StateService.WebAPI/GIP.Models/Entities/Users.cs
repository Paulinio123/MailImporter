using System;
using System.ComponentModel.DataAnnotations;

#nullable enable
namespace GIP.Core.DataModels.Entities
{
    public class Users
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string CompanyName { get; set; } = string.Empty;
        [Required]
        public string PasswordHashed { get; set; } = string.Empty;
        public Guid? OrganizationId { get; set; }
        [Required]
        [StringLength(30)]
        public string OrganizationRole { get; set; } = "User";
        [Required]
        public UserRole Role { get; set; } = UserRole.User;
        public Guid? CreatedByUserId { get; set; }
        public int? ActiveAdministrationId { get; set; }
        /// <summary>Soft-delete flag for customer accounts.</summary>
        public bool IsDeleted { get; set; }
        /// <summary>UTC timestamp when account was soft-deleted.</summary>
        public DateTime? DeletedAt { get; set; }
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
        /// <summary>TOTP secret (base32) for authenticator app. Null when 2FA not set up.</summary>
        public string? TwoFactorSecret { get; set; }
        /// <summary>Whether 2FA is enabled for this account.</summary>
        public bool TwoFactorEnabled { get; set; }
    }
}
