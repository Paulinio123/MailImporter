using System.Collections.Generic;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GIP.Core.Services
{
    /// <summary>
    /// Runs IMAP fetch for registered mailboxes: connects to Exchange, reads unread from
    /// Invoices_In, Orders_In, OrderConfirmations_In, ingests via ImapEmailIngestService.
    /// Used by both the background poll and the manual POST /api/Imap/fetch endpoint.
    /// </summary>
    public interface IImapFetchService
    {
        /// <summary>
        /// Fetch emails from IMAP mailboxes. If userId and mailboxId are null, processes all active IMAP mailboxes.
        /// </summary>
        Task<ImapFetchResult> FetchAsync(Guid? userId, int? mailboxId, CancellationToken cancellationToken = default);
    }

    public class ImapFetchResult
    {
        public int MailboxesProcessed { get; set; }
        public int MessagesProcessed { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
