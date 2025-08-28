namespace MultiGameEloSite.Services
{
    public class ApiEndpointsOptions : Dictionary<string, string> { }

    public class CacheOptions
    {
        public int CacheSeconds { get; set; } = 60;
    }
}

