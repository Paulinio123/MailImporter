using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIP.Core.DataModels.Entities
{
    public class OutlookEmailEntity
    {
        [Key]
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        /// <summary>Actual date the email was sent/received by the mail server (from Microsoft Graph).</summary>
        public DateTime ReceivedDateTime { get; set; }
        /// <summary>UTC timestamp when this record was fetched and stored in our database.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string UserEmail { get; set; } = string.Empty;
        public string MessageId { get; set; } = string.Empty;

        public virtual ICollection<OutlookAttachmentEntity> OutlookAttachments { get; set; }
            = new List<OutlookAttachmentEntity>();
    }
}