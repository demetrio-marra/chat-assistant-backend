using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

namespace ChatAssistantBackend.API
{
    /// <summary>
    /// Configures the Swagger generation options.
    /// </summary>
    /// <remarks>This allows API versioning to define a Swagger document per API version after the
    /// <see cref="IApiVersionDescriptionProvider"/> service has been resolved from the service container.</remarks>
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        public const string ApiName = "Chat Assistant API";

        private readonly IApiVersionDescriptionProvider provider;
        private readonly ApiConfiguration apiConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigureSwaggerOptions"/> class.
        /// </summary>
        /// <param name="provider">The <see cref="IApiVersionDescriptionProvider">provider</see> used to generate Swagger documents.</param>
        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider,
            ApiConfiguration apiConfiguration)
        {
            this.provider = provider;
            this.apiConfiguration = apiConfiguration;
        }

        /// <inheritdoc />
        public void Configure(SwaggerGenOptions options)
        {
            // add a swagger document for each discovered API version
            // note: you might choose to skip or document deprecated API versions differently
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description,apiConfiguration.ApiReleaseNumber));
            }
        }

        private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description,
            string apiReleaseNumber)
        {

            var infoText = new StringBuilder();
            infoText.Append("<h3>Chat Assistant API is a backend service that provides AI-driven solutions</h3>");

            if (description.IsDeprecated)
            {
                infoText.Append("<b>This API version has been deprecated</b>");
            }

            infoText.Append($"<p>API Release number: {apiReleaseNumber}</p>");

            var info = new OpenApiInfo()
            {
                Title = ApiName,
                Version = description.ApiVersion.ToString(),
                Description = infoText.ToString()
            };

            return info;
        }
    }
}
