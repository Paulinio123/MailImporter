using System.Threading.Tasks;

namespace GIP.Core.Services
{
    /// <summary>
    /// Moves an email to the mailbox's configured "processed" or "export" folder after invoice processing.
    /// Implemented per provider: Outlook (Graph move), Gmail (modify labels), IMAP (MailKit MoveTo).
    /// </summary>
    public interface IEmailMoveService
    {
        /// <summary>
        /// Move the given message to the mailbox's archive folder (ProcessedFolderId).
        /// </summary>
        /// <param name="mailboxType">gmail, outlook, or imap</param>
        /// <param name="userEmail">Mailbox email (user principal name for Outlook).</param>
        /// <param name="messageId">Provider message ID (Graph/Gmail API id, or RFC Message-ID for IMAP).</param>
        /// <param name="sourceFolderIdOrName">For IMAP: source folder full name (e.g. Invoices_In). Optional for Outlook/Gmail.</param>
        /// <returns>True if move was performed or not configured; false on error.</returns>
        Task<bool> MoveToProcessedFolderAsync(
            string mailboxType,
            string userEmail,
            string messageId,
            string? sourceFolderIdOrName = null);
    }
}
