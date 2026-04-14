using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIP.Core.DataModels.Entities
{
    [Table("OrganizationInvitations")]
    public class OrganizationInvitation
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid OrganizationId { get; set; }

        [Required]
        [StringLength(255)]
        public string InviteeEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Role { get; set; } = "User";

        [Required]
        [StringLength(200)]
        public string InvitationToken { get; set; } = string.Empty;

        [Required]
        public Guid InvitedByUserId { get; set; }

        public int? AdministrationId { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "pending";
    }
}
