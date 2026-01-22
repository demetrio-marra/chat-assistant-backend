namespace ChatAssistantBackend.API.Authentication
{
    public class AuthenticationConfiguration
    {
        public const string SectionName = "Authentication";
        public OidcConfiguration OIDC { get; set; } = new();
        public ApiKeyConfiguration ApiKey { get; set; } = new();
    }

    public class OidcConfiguration
    {
        public string Authority { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public bool RequireHttpsMetadata { get; set; } = true;
    }

    public class ApiKeyConfiguration
    {
        public string HeaderName { get; set; } = "X-API-Key";
        public List<string> ValidApiKeys { get; set; } = new();
    }
}