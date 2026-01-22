using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaToolRuleDTO
    {
        [JsonPropertyName("tool_name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("prompt_template")]
        public string? PromptTemplate { get; set; }
    }
}
