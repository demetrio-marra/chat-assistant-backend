using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaAgentUpdateProfileCommand
    {
        [JsonPropertyName("block_ids")]
        public List<string> BlockIds { get; set; } = new List<string>();

        [JsonPropertyName("tool_ids")]
        public List<string> ToolIds { get; set; } = new List<string>();

        [JsonPropertyName("metadata")]
        public LettaAgentMetadataDTO Metadata { get; set; } = new LettaAgentMetadataDTO();

        [JsonPropertyName("llm_config")]
        public LettaAgentLLMConfigDTO LlmConfig { get; set; } = new LettaAgentLLMConfigDTO();

        [JsonPropertyName("tool_rules")]
        public IEnumerable<LettaToolRuleDTO>? ToolRules { get; set; }
    }
}