using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

#nullable enable
namespace GIP.Core.ViewModels.Dto.Response
{
    public class EmailResponse
    {
        public List<EmailMessage>? Value { get; set; }
    }

    public class EmailMessage
    {
        public string? Id { get; set; }
        public string? Subject { get; set; }
        public Sender? From { get; set; }
        public Body? Body { get; set; }

        [JsonPropertyName("receivedDateTime")]
        public DateTimeOffset? ReceivedDateTime { get; set; }

        [JsonPropertyName("sentDateTime")]
        public DateTimeOffset? SentDateTime { get; set; }

        [JsonPropertyName("attachments")]
        public List<GraphAttachment>? Attachments { get; set; }
    }

    public class Sender
    {
        public EmailAddress? EmailAddress { get; set; }
    }

    public class EmailAddress
    {
        public string? Address { get; set; }
    }

    public class Body
    {
        public string? Content { get; set; }
        public string? ContentType { get; set; }
    }

    public class GraphAttachment
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? ContentType { get; set; }
        public int Size { get; set; }
        public bool? IsInline { get; set; }

        // contentBytes normally NOT returned in expand; we download separately.
        [JsonPropertyName("contentBytes")]
        public string? ContentBytes { get; set; }
    }
}
