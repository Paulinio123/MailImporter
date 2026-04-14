using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIP.Core.DataModels.Entities
{
    /// <summary>
    /// Attachment for an IMAP-ingested email. FilePath is the full path on disk for processing.
    /// </summary>
    public class ImapAttachmentEntity
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int Size { get; set; }

        /// <summary>Full path to saved file on disk (for InvoiceProcessingService etc.).</summary>
        public string FilePath { get; set; } = string.Empty;

        [ForeignKey("ImapEmailEntity")]
        public int ImapEmailEntityId { get; set; }
        public virtual ImapEmailEntity ImapEmailEntity { get; set; } = null!;
    }
}
