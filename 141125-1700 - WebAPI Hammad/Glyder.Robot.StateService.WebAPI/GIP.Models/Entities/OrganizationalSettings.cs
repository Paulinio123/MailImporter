using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable enable
namespace GIP.Core.DataModels.Entities
{
    [Table("OrganizationalSettings")]
    public class OrganizationalSettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid OrganizationId { get; set; }
        /// <summary>Administration label (switcher / list). For the primary row this is kept aligned with <see cref="CompanyName"/> when saved via the API.</summary>
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "Primary administration";
        [Required]
        public bool IsPrimary { get; set; }
        public Guid? CreatedByUserId { get; set; }

        // Company details
        [Required]
        [StringLength(255)]
        public string CompanyName { get; set; } = string.Empty;
        [StringLength(100)]
        public string? AdministrationNumber { get; set; }

        // Contact details
        [StringLength(50)]
        public string? PhoneNumber { get; set; }
        [StringLength(255)]
        public string? EmailAddress { get; set; }
        [StringLength(255)]
        public string? Website { get; set; }

        // Contact person
        [StringLength(255)]
        public string? ContactPersonName { get; set; }
        [StringLength(255)]
        public string? ContactPersonEmail { get; set; }
        [StringLength(50)]
        public string? ContactPersonPhone { get; set; }

        // Address
        [Required]
        [StringLength(255)]
        public string StreetAndNumber { get; set; } = string.Empty;
        [Required]
        [StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        public string City { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        public string Country { get; set; } = string.Empty;

        // Registration details
        [Required]
        [StringLength(100)]
        public string ChamberOfCommerceNumber { get; set; } = string.Empty;
        [StringLength(100)]
        public string? VatNumber { get; set; }
        [StringLength(100)]
        public string? Iban { get; set; }
        [StringLength(100)]
        public string? GAccount { get; set; }
        [StringLength(100)]
        public string? GlnNumber { get; set; }
        [StringLength(100)]
        public string? OinOrOino { get; set; }

        // Audit
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "active";
    }
}
