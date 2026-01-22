using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using ChatAssistantBackend.API.Authentication;

namespace ChatAssistantBackend.API.Swagger
{
    public class SecurityRequirementsOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Get authorization attributes from the method or controller
            var authAttributes = context.MethodInfo
                .GetCustomAttributes(true)
                .OfType<AuthorizeAttribute>()
                .Union(context.MethodInfo.DeclaringType?.GetCustomAttributes(true).OfType<AuthorizeAttribute>() ?? Array.Empty<AuthorizeAttribute>())
                .ToList();

            if (!authAttributes.Any())
            {
                return; // No authorization required
            }

            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });

            var securityRequirements = new List<OpenApiSecurityRequirement>();

            foreach (var authAttribute in authAttributes)
            {
                if (authAttribute.Policy == AuthorizationPolicyNames.ApiKeyPolicy)
                {
                    // API Key requirement
                    securityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "ApiKey"
                            }
                        }] = Array.Empty<string>()
                    });
                }
                else if (authAttribute.Policy == AuthorizationPolicyNames.JwtPolicy)
                {
                    // JWT Bearer requirement
                    securityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        }] = Array.Empty<string>()
                    });
                }
                else if (authAttribute.Policy == AuthorizationPolicyNames.ApiKeyOrJwtPolicy)
                {
                    // Both API Key and JWT Bearer are accepted (alternative)
                    securityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "ApiKey"
                            }
                        }] = Array.Empty<string>()
                    });

                    securityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        }] = Array.Empty<string>()
                    });
                }
                else
                {
                    // Default to JWT Bearer if no specific policy is mentioned
                    securityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        }] = Array.Empty<string>()
                    });
                }
            }

            // Add all security requirements to the operation
            operation.Security = securityRequirements;
        }
    }
}