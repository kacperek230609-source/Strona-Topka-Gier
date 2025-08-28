using System.Collections.Generic;

namespace MultiGameEloSite.Models
{
    public class ApiEndpointsOptions : Dictionary<string, string>
    {
        public string FortniteApiKey { get; set; } = string.Empty;
        public List<string> FortniteUsernames { get; set; } = new();
    }
}
