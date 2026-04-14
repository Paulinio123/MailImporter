#nullable enable
using System.Text.Json.Serialization;

namespace GIP.Core.ViewModels.Dto.Request
{
    /// <summary>
    /// Request to save import and archive folder selection for a mailbox (Gmail, Outlook, IMAP).
    /// Import folder = source to read from; archive folder = single folder where processed messages are moved.
    /// </summary>
    public class MailboxFolderSettingsRequest
    {
        /// <summary>Import folder: source folder to read emails from (e.g. "INBOX", "Invoices_In", or Graph folder ID). User selects manually.</summary>
        [JsonPropertyName("importFolderId")]
        public string? ImportFolderId { get; set; }

        /// <summary>Archive folder: the one folder where processed messages are moved after PDF/XML are sent to recognition. User selects or creates manually.</summary>
        [JsonPropertyName("archiveFolderId")]
        public string? ArchiveFolderId { get; set; }
    }
}
