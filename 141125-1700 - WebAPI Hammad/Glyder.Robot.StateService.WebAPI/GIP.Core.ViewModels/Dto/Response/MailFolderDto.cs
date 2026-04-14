using System.Collections.Generic;
using System.Text.Json.Serialization;

#nullable enable
namespace GIP.Core.ViewModels.Dto.Response
{
    public class MailFolderResponse
    {
        public List<MailFolderDto>? Value { get; set; }
    }

    public class MailFolderDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        
        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }
        
        [JsonPropertyName("totalItemCount")]
        public int TotalItemCount { get; set; }
        
        [JsonPropertyName("unreadItemCount")]
        public int UnreadItemCount { get; set; }
    }
}
