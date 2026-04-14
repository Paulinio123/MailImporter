using System;

#nullable enable
namespace GIP.Core.ViewModels.Dto.Request
{
    /// <summary>
    /// Register or update an IMAP mailbox for a user (each user has their own Exchange server credentials).
    /// </summary>
    public class ImapMailboxRegisterRequest
    {
        /// <summary>User ID in your app (from Users/ScansysUsers).</summary>
        public Guid UserId { get; set; }

        /// <summary>Mailbox email (e.g. processing@company.local).</summary>
        public string MailboxEmail { get; set; } = string.Empty;

        /// <summary>Exchange IMAP host (e.g. exchange.company.local). Optional if agent runs on-prem with local config only.</summary>
        public string? ImapHost { get; set; }

        /// <summary>IMAP port (default 993).</summary>
        public int? ImapPort { get; set; }

        /// <summary>IMAP username (usually same as MailboxEmail).</summary>
        public string? ImapUsername { get; set; }

        /// <summary>IMAP password. Store encrypted in production.</summary>
        public string? ImapPassword { get; set; }
    }
}
