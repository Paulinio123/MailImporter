#nullable enable
using System;

namespace GIP.Core.ViewModels.Dto.Request
{
    /// <summary>
    /// Metadata for IMAP email ingest (sent as JSON in multipart/form-data).
    /// Used as idempotency key: MessageId + FolderType.
    /// </summary>
    public class ImapEmailIngestMetadata
    {
        /// <summary>RFC Message-ID; used as idempotency key.</summary>
        public string MessageId { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string? Body { get; set; }
        public DateTime ReceivedDate { get; set; }
        /// <summary>Mailbox that received the email (e.g. processing@company.local).</summary>
        public string MailboxEmail { get; set; } = string.Empty;

        /// <summary>User ID in your app (links mailbox to the correct user). Required for multi-user.</summary>
        public Guid? UserId { get; set; }
    }
}
