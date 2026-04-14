using System.Collections.Generic;

namespace GIP.WebApi.Options
{
    public class AuthenicationSettings
    {
        public string Secret { get; set; }
        public string AllowedHosts { get; set; }
    }
}
