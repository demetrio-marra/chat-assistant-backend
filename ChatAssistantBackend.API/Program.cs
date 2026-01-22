using AutoMapper;
using ChatAssistantBackend.API.Authentication;
using ChatAssistantBackend.API.Swagger;
using ChatAssistantBackend.Application.Repositories;
using ChatAssistantBackend.Application.Services;
using ChatAssistantBackend.Infrastructure.Configuration.Letta;
using ChatAssistantBackend.Infrastructure.Configuration.Persistence;
using ChatAssistantBackend.Infrastructure.Configuration.Jobs;
using ChatAssistantBackend.Infrastructure.Repositories;
using ChatAssistantBackend.Infrastructure.Jobs;
using ChatAssistantBackend.Services;
using ChatAssistantBackend.Services.AgentProfiles;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace ChatAssistantBackend.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure authentication
            builder.Services.Configure<AuthenticationConfiguration>(
                builder.Configuration.GetSection(AuthenticationConfiguration.SectionName));

            builder.Services.AddAutoMapper(
                typeof(Program),
                typeof(MongoAgentProfilesRepository)
                );

            // Register CLAAclService configuration
            // missing ACL service registration. Customized per customer

            // Register AgentProfile MongoDB configuration
            builder.Services.Configure<AgentProfileMongoConfiguration>(builder.Configuration.GetSection("AgentProfilesService"));

            // Register ChatRoom MongoDB configuration
            builder.Services.Configure<ChatRoomMongoConfiguration>(builder.Configuration.GetSection("ChatRoomsService"));

            // Register FileServer MongoDB configuration
            builder.Services.Configure<FileServerMongoConfiguration>(builder.Configuration.GetSection("FileServerService"));

            // Register FileCleanupJob configuration
            builder.Services.Configure<FileCleanupJobConfiguration>(builder.Configuration.GetSection("FileCleanupJob"));

            // Register Letta configurations
            builder.Services.Configure<LettaAgenticAIServiceConfiguration>(builder.Configuration.GetSection("AILettaService"));

            builder.Services.Configure<ApiConfiguration>(builder.Configuration.GetSection(ApiConfiguration.SectionName));

            builder.Services.AddSingleton(provider => provider.GetRequiredService<IOptions<ApiConfiguration>>().Value);
            builder.Services.AddSingleton(provider =>
            {
                var apiConf = provider.GetRequiredService<ApiConfiguration>();
                var mapper = provider.GetRequiredService<IMapper>();
                var ChatAssistantConf = mapper.Map<ChatAssistantService.ChatAssistantConfiguration>(apiConf);

                return ChatAssistantConf;
            });

            // Configure authentication and authorization
            var authConfig = builder.Configuration.GetSection(AuthenticationConfiguration.SectionName).Get<AuthenticationConfiguration>()
             ?? throw new InvalidOperationException("Authentication configuration is missing");

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = "SmartScheme";
                options.DefaultChallengeScheme = "SmartScheme";
            })
            .AddScheme<ApiKeyAuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                ApiKeyAuthenticationDefaults.AuthenticationScheme, options => { })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = authConfig.OIDC.Authority;
                options.Audience = authConfig.OIDC.Audience;
                options.RequireHttpsMetadata = authConfig.OIDC.RequireHttpsMetadata;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = !string.IsNullOrWhiteSpace(authConfig.OIDC.Audience),
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidAudience = authConfig.OIDC.Audience,
                    ClockSkew = TimeSpan.FromMinutes(5)
                };

                // Add event handlers for debugging
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(context.Exception, "JWT Authentication failed: {Message}", context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogDebug("JWT Token validated successfully for user: {User}", context.Principal?.Identity?.Name);

                        // Log all claims for debugging
                        if (context.Principal?.Claims != null)
                        {
                            foreach (var claim in context.Principal.Claims)
                            {
                                logger.LogDebug("Claim: {Type} = {Value}", claim.Type, claim.Value);
                            }
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogWarning("JWT Challenge triggered: {Error} - {ErrorDescription}", context.Error, context.ErrorDescription);
                        return Task.CompletedTask;
                    }
                };
            })
            .AddPolicyScheme("SmartScheme", "Authorization Bearer or ApiKey", options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
                    if (authHeader?.StartsWith("Bearer ") == true)
                        return JwtBearerDefaults.AuthenticationScheme;

                    var apiKeyConfig = context.RequestServices.GetRequiredService<IOptions<AuthenticationConfiguration>>().Value.ApiKey;
                    if (context.Request.Headers.ContainsKey(apiKeyConfig.HeaderName))
                        return ApiKeyAuthenticationDefaults.AuthenticationScheme;

                    return JwtBearerDefaults.AuthenticationScheme;
                };
            });

            // Register authorization handlers
            builder.Services.AddScoped<IAuthorizationHandler, ApiKeyAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, JwtAuthorizationHandler>();

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthorizationPolicyNames.ApiKeyPolicy, policy =>
                    policy.Requirements.Add(new ApiKeyRequirement()));

                options.AddPolicy(AuthorizationPolicyNames.JwtPolicy, policy =>
                    policy.Requirements.Add(new JwtRequirement()));

                options.AddPolicy(AuthorizationPolicyNames.ApiKeyOrJwtPolicy, policy =>
                    policy.RequireAssertion(context =>
                        context.User.Identity?.AuthenticationType == ApiKeyAuthenticationDefaults.AuthenticationScheme ||
                     (context.User.Identity?.IsAuthenticated == true &&
                          (context.User.Identity?.AuthenticationType == JwtBearerDefaults.AuthenticationScheme ||
                            context.User.Identity?.AuthenticationType == "Bearer" ||
                            context.User.Identity?.AuthenticationType == Microsoft.IdentityModel.Tokens.TokenValidationParameters.DefaultAuthenticationType ||
                            context.User.Identity?.AuthenticationType == "AuthenticationTypes.Federation"))));
            });

            // Register the AI service based on configuration
            AIServiceRegister.Register(builder.Configuration.GetSection("AIService").GetValue("ModelClient", "Ollama"), builder);

            // Register the ACL application service
            builder.Services.AddScoped<IAclService, AclService>();

            // Register the AgentProfile service
            builder.Services.AddSingleton<IAgentProfilesRepository, MongoAgentProfilesRepository>();
            builder.Services.AddSingleton<IAgentProfilesService, AgentProfilesService>();
            builder.Services.AddSingleton<IAgentProfileMergeStrategy, DefaultAgentProfileMergeStrategy>();

            // Register the ChatRoom repository and service
            builder.Services.AddSingleton<IChatRoomRepository, MongoChatRoomRepository>();
            builder.Services.AddSingleton<IChatRoomService, ChatRoomService>();

            // Register the FileServer repository and service
            builder.Services.AddSingleton<IFileRepository, MongoFileRepository>();
            builder.Services.AddSingleton<IFileServerService, FileServerService>();

            // Register the FileCleanupJob as a hosted service
            builder.Services.AddHostedService<FileCleanupJob>();

            // register the ChatAssistantService
            builder.Services.AddScoped<IChatAssistantService, ChatAssistantService>();

            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.AddApiVersioning(options =>
            {
                options.AssumeDefaultVersionWhenUnspecified = false;
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            // serve affinchè swagger generi anche le versioni successive a v1
            builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                // Serve per avere i DTO già compilati nel try it out di Swagger
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);

                options.AddServer(new OpenApiServer
                {
                    Url = "http://localhost:5013",
                    Description = "Server 1"
                });

                // Add security definitions for Swagger
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });

                options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Name = authConfig.ApiKey.HeaderName,
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Header,
                    Description = "API Key needed to access the endpoints."
                });

                // Configure security requirements per endpoint
                options.OperationFilter<SecurityRequirementsOperationFilter>();
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            if (app.Environment.IsDevelopment())
            {
                app.MapScalarApiReference(options =>
                {
                    var descriptions = app.DescribeApiVersions();

                    foreach (var description in descriptions)
                    {
                        var url = $"/swagger/{description.GroupName}/swagger.json";
                        options.WithOpenApiRoutePattern(url);
                    }
                });
            }

            app.UseAuthentication();
            app.UseAuthorization();

            // Resolve scoped services via parameters (request scope), not root provider
            app.Map("/letta/{**catchAll}", async (HttpContext context, IHttpClientFactory httpClientFactory, IOptions<LettaAgenticAIServiceConfiguration> lettaConfiguration) =>
            {
                var lettaConfig = lettaConfiguration.Value;
                var lettaServerUri = new Uri(lettaConfig.LettaServerUrl);
                var targetHost = lettaServerUri.Host;
                var targetPort = lettaServerUri.Port;
                try
                {
                    using var httpClient = httpClientFactory.CreateClient();

                    // Get the path and query string from the original request
                    var path = context.Request.Path.Value?.Replace("/letta", "") ?? "";
                    var queryString = context.Request.QueryString.Value ?? "";
                    var targetUrl = $"{lettaServerUri.Scheme}://{targetHost}:{targetPort}{path}{queryString}";

                    // Create the HTTP request message
                    var requestMessage = new HttpRequestMessage(
                        new HttpMethod(context.Request.Method),
                        targetUrl);

                    // Add Authorization header
                    if (!string.IsNullOrWhiteSpace(lettaConfig.BearerToken))
                    {
                        requestMessage.Headers.Add("Authorization", "Bearer " + lettaConfig.BearerToken);
                    }

                    // Copy headers from original request (excluding Host and Authorization)
                    foreach (var header in context.Request.Headers)
                    {
                        if (header.Key.Equals("Host", StringComparison.OrdinalIgnoreCase) ||
                            header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (!requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.AsEnumerable()))
                        {
                            requestMessage.Content ??= new StringContent("");
                            requestMessage.Content.Headers.TryAddWithoutValidation(header.Key, header.Value.AsEnumerable());
                        }
                    }

                    // Copy request body for POST, PUT, PATCH requests
                    if (context.Request.ContentLength > 0)
                    {
                        var bodyStream = new MemoryStream();
                        await context.Request.Body.CopyToAsync(bodyStream);
                        bodyStream.Position = 0;

                        requestMessage.Content = new StreamContent(bodyStream);

                        if (context.Request.ContentType != null)
                        {
                            requestMessage.Content.Headers.TryAddWithoutValidation("Content-Type", context.Request.ContentType);
                        }
                    }

                    // Send the request to target host
                    using var response = await httpClient.SendAsync(requestMessage);

                    // Copy response status code
                    context.Response.StatusCode = (int)response.StatusCode;

                    // Copy response headers
                    foreach (var header in response.Headers)
                    {
                        context.Response.Headers.TryAdd(header.Key, header.Value.ToArray());
                    }

                    if (response.Content != null)
                    {
                        foreach (var header in response.Content.Headers)
                        {
                            context.Response.Headers.TryAdd(header.Key, header.Value.ToArray());
                        }

                        // Copy response body
                        await response.Content.CopyToAsync(context.Response.Body);
                    }
                }
                catch (Exception ex)
                {
                    var logger = app.Services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Error processing request: {Message}", ex.Message);
                    context.Response.StatusCode = 500;
                    await context.Response.WriteAsync("Internal Server Error");
                }
            })
            .RequireAuthorization(AuthorizationPolicyNames.JwtPolicy); // Add JWT authentication to the /letta route

            app.MapControllers();
            app.Run();
        }
    }
}
