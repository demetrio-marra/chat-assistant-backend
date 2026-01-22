using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace ChatAssistantBackend.API.Authentication
{
    public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationSchemeOptions>
    {
        private readonly ApiKeyConfiguration _apiKeyConfiguration;
        private readonly ILogger<ApiKeyAuthenticationHandler> _logger;

        public ApiKeyAuthenticationHandler(
            IOptionsMonitor<ApiKeyAuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IOptions<AuthenticationConfiguration> authConfiguration)
            : base(options, logger, encoder)
        {
            _apiKeyConfiguration = authConfiguration.Value.ApiKey;
            _logger = logger.CreateLogger<ApiKeyAuthenticationHandler>();
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Get the API key from the request header
            if (!Request.Headers.TryGetValue(_apiKeyConfiguration.HeaderName, out var apiKeyHeaderValues))
            {
                _logger.LogDebug("API key header {HeaderName} not found in request", _apiKeyConfiguration.HeaderName);
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var providedApiKey = apiKeyHeaderValues.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(providedApiKey))
            {
                _logger.LogDebug("API key header {HeaderName} is empty", _apiKeyConfiguration.HeaderName);
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            // Validate the API key
            if (!_apiKeyConfiguration.ValidApiKeys.Contains(providedApiKey))
            {
                _logger.LogWarning("Invalid API key provided: {ApiKey}", providedApiKey);
                return Task.FromResult(AuthenticateResult.Fail("Invalid API key"));
            }

            // Create claims for the authenticated API key
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "ApiKeyUser"),
                new Claim(ClaimTypes.AuthenticationMethod, ApiKeyAuthenticationDefaults.AuthenticationScheme)
            };

            var identity = new ClaimsIdentity(claims, ApiKeyAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, ApiKeyAuthenticationDefaults.AuthenticationScheme);

            _logger.LogDebug("API key authentication successful");
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

    public class ApiKeyAuthenticationSchemeOptions : AuthenticationSchemeOptions
    {
    }

    public static class ApiKeyAuthenticationDefaults
    {
        public const string AuthenticationScheme = "ApiKey";
    }
}