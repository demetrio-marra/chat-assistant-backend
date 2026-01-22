using ChatAssistantBackend.Infrastructure.Configuration.Letta;
using ChatAssistantBackend.Infrastructure.HttpClients.Letta;
using ChatAssistantBackend.Infrastructure.Services.Letta;
using ChatAssistantBackend.Services;
using Microsoft.Extensions.Options;

namespace ChatAssistantBackend.API
{
    /// <summary>
    /// AI Service Registration
    /// </summary>
    public static class AIServiceRegister
    {
        /// <summary>
        /// Register the ai client 
        /// </summary>
        /// <param name="client"></param>
        /// <param name="builder"></param>
        /// <exception cref="Exception"></exception>
        public static void Register(string client, IHostApplicationBuilder builder)
        {
            if (string.IsNullOrEmpty(client))
            {
                throw new Exception("Invalid model");
            }

            client = client.Trim().ToLowerInvariant();

            if (client == "letta")
            {
                builder.Services.Configure<LettaAgenticAIServiceConfiguration>(builder.Configuration.GetSection("AILettaService"));
                
                // Register the ACL infrastructure service
                builder.Services.AddHttpClient<LettaApiClient>((sp, client) =>
                {
                    var settings = sp.GetRequiredService<IOptions<LettaAgenticAIServiceConfiguration>>().Value;
                    client.BaseAddress = new Uri(settings.LettaServerUrl);

                    // add a default user agent header because Letta requires it for some GET operations
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("HttpClient");
                    client.Timeout = TimeSpan.FromSeconds(60 * 5);

                    if (!string.IsNullOrEmpty(settings.BearerToken))
                    {
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", settings.BearerToken);
                    }
                });

                builder.Services.AddSingleton<IAgenticAIService, LettaAgenticAIService>();
            }
            else
            {
                throw new Exception("Invalid model");
            }
        }
    }
}
