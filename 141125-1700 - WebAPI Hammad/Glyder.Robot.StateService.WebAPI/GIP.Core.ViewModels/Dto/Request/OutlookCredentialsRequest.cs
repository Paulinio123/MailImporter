using System;

#nullable enable
namespace GIP.Core.ViewModels.Dto.Request
{
    public class OutlookCredentialsRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public Guid UserId { get; set; }
    }
}
