using System;

#nullable enable
namespace GIP.Core.DataModels.Entities
{
    public class InvoiceEntity
    {
        public int Id { get; set; }
        public int EmailId { get; set; } // Link to EmailEntity or OutlookEmailEntity
        public string EmailType { get; set; } = string.Empty; // "gmail" or "outlook"
        public int AttachmentId { get; set; } // Link to attachment
        
        // Rows/Columns Data (JSON format for flexibility)
        public string? InvoiceItemsJson { get; set; } // Store rows/columns as JSON
        
        // Header Info JSON (store complete header-info response for reference)
        public string? HeaderInfoJson { get; set; } // Store complete header-info response as JSON
        
        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsEdited { get; set; } = false;
        
        // Navigation (optional - for easier querying)
        public virtual EmailEntity? Email { get; set; }
        public virtual AttachmentEntity? Attachment { get; set; } // Note: No FK constraint - AttachmentId can reference either AttachmentEntity (Gmail) or OutlookAttachmentEntity (Outlook)
    }
}

