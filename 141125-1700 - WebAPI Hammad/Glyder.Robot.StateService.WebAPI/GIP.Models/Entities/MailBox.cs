using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable enable
namespace GIP.Core.DataModels.Entities
{
    [Table("MailBox")]
    public class MailBox
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Type { get; set; } = string.Empty; // outlook/gmail

        [Required]
        public string ClientId { get; set; } = string.Empty;

        [Required]
        public string ClientSecret { get; set; } = string.Empty;

        public string? TenantId { get; set; } // stays null for gmail

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "active"; // active / nonActive

        // Foreign key reference to Users table
        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public virtual Users? User { get; set; }

        // Selected administration under which this provider is connected.
        public int? AdministrationId { get; set; }

        // ? New field to store folders as JSON
        [Column(TypeName = "nvarchar(max)")]
        public string? Folders { get; set; } = "{}";


        // new nullable fields for access token
        public string? GmailAccessToken { get; set; }
        public string? GmailRefreshToken { get; set; }
        public DateTime? GmailTokenExpiry { get; set; }

        // IMAP (when Type == "imap"): per-user Exchange server credentials
        public string? ImapHost { get; set; }
        public int? ImapPort { get; set; }
        public string? ImapUsername { get; set; }
        public string? ImapPassword { get; set; }

        // Import folder = source to read from. Archive folder = where to move messages after processing (client requirement).
        /// <summary>Import folder: single folder ID/name to read emails from (user selects manually).</summary>
        [StringLength(500)]
        public string? ImportFolderId { get; set; }

        /// <summary>Legacy: JSON array; when set we use first element if ImportFolderId is empty.</summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? ImportFolderIds { get; set; }

        /// <summary>Archive folder: the single folder where processed messages are moved (user selects or creates).</summary>
        [StringLength(500)]
        public string? ProcessedFolderId { get; set; }
    }
}
