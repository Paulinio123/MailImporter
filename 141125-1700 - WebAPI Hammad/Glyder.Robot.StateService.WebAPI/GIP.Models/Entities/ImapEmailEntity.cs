using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIP.Core.DataModels.Entities
{
    /// <summary>
    /// Email ingested from on-premises Exchange via IMAP Fetch Agent.
    /// Used for idempotency (MessageId) and for invoice/order/order-confirmation processing.
    /// </summary>
    public class ImapEmailEntity
    {
        [Key]
        public int Id { get; set; }

        /// <summary>RFC Message-ID; used as idempotency key.</summary>
        public string MessageId { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public DateTime ReceivedDate { get; set; }

        /// <summary>Folder type: Invoices, Orders, OrderConfirmations.</summary>
        public string FolderType { get; set; } = string.Empty;

        /// <summary>Mailbox that received the email (e.g. processing@company.local).</summary>
        public string MailboxEmail { get; set; } = string.Empty;

        /// <summary>User who owns this mailbox (links to ScansysUsers.Id).</summary>
        public Guid? UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<ImapAttachmentEntity> ImapAttachments { get; set; }
            = new List<ImapAttachmentEntity>();
    }
}
