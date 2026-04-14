using System;
using System.Collections.Generic;

namespace GIP.Core.DataModels.Entities
{
    public class EmailEntity
    {
        public int Id { get; set; }
        public string GmailMessageId { get; set; } = string.Empty; // ✅ Unique Gmail ID
        public string UserEmail { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        /// <summary>Email body (plain text or snippet). Required by DB; use empty string if not stored.</summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>Actual message received/sent date (UTC) from provider.</summary>
        public DateTime ReceivedDateTime { get; set; }
        public DateTime FetchedAt { get; set; } = DateTime.UtcNow;
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }
}
