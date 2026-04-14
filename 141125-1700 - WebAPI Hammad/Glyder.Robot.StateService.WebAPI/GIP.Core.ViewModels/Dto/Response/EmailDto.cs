using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

#nullable enable
namespace GIP.Core.ViewModels.Dto.Response
{
    public class EmailDto
    {
        public string? Id { get; set; }
        public string? Subject { get; set; }
        public string? From { get; set; }
        public string? Message { get; set; }
        /// <summary>When the message was received (UTC). Used by IMAP, Gmail, and Outlook.</summary>
        [JsonPropertyName("receivedAt")]
        public DateTime? ReceivedAt { get; set; }
        /// <summary>When the message was sent (UTC). Used by Outlook; optional for others.</summary>
        [JsonPropertyName("sentAt")]
        public DateTime? SentAt { get; set; }
        public List<AttachmentDto> Attachments { get; set; } = new();
    }

    public class AttachmentDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? ContentType { get; set; }
        public int Size { get; set; }
        [JsonPropertyName("contentBytes")] 
        public string? Base64Content { get; set; }
        public bool? IsInline { get; set; }
        // File URL for client to download attachment (saved to file system)
        public string? FileUrl { get; set; }
    }
}
