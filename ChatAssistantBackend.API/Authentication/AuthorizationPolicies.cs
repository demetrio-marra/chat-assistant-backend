using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace ChatAssistantBackend.API.Authentication
{
    public class ApiKeyRequirement : IAuthorizationRequirement
    {
    }

    public class ApiKeyAuthorizationHandler : AuthorizationHandler<ApiKeyRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ApiKeyRequirement requirement)
        {
            if (context.User.Identity?.AuthenticationType == ApiKeyAuthenticationDefaults.AuthenticationScheme)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }

    public class JwtRequirement : IAuthorizationRequirement
    {
    }

    public class JwtAuthorizationHandler : AuthorizationHandler<JwtRequirement>
    {
        private readonly ILogger<JwtAuthorizationHandler> _logger;

        public JwtAuthorizationHandler(ILogger<JwtAuthorizationHandler> logger)
        {
            _logger = logger;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, JwtRequirement requirement)
        {
            _logger.LogDebug("JWT Authorization Handler - Checking requirements");
            _logger.LogDebug("User Identity: IsAuthenticated={IsAuthenticated}, AuthenticationType={AuthenticationType}, Name={Name}",
                context.User?.Identity?.IsAuthenticated,
                context.User?.Identity?.AuthenticationType,
                context.User?.Identity?.Name);

            // Log all claims for debugging
            if (context.User?.Claims != null)
            {
                foreach (var claim in context.User.Claims)
                {
                    _logger.LogDebug("User Claim: {Type} = {Value}", claim.Type, claim.Value);
                }
            }

            // Check for JWT Bearer authentication - accept various authentication types used by JWT Bearer tokens
            if (context.User.Identity?.IsAuthenticated == true &&
                (context.User.Identity?.AuthenticationType == JwtBearerDefaults.AuthenticationScheme ||
                 context.User.Identity?.AuthenticationType == "Bearer" ||
                 context.User.Identity?.AuthenticationType == TokenValidationParameters.DefaultAuthenticationType ||
                 context.User.Identity?.AuthenticationType == "AuthenticationTypes.Federation" ||
                 context.User.Identity?.AuthenticationType?.Contains("Bearer") == true))
            {
                _logger.LogDebug("JWT Authorization successful");
                context.Succeed(requirement);
            }
            else
            {
                _logger.LogWarning("JWT Authorization failed - User not authenticated or wrong authentication type");
            }

            return Task.CompletedTask;
        }
    }

    public static class AuthorizationPolicyNames
    {
        public const string ApiKeyPolicy = "ApiKeyPolicy";
        public const string JwtPolicy = "JwtPolicy";
        public const string ApiKeyOrJwtPolicy = "ApiKeyOrJwtPolicy";
    }
}