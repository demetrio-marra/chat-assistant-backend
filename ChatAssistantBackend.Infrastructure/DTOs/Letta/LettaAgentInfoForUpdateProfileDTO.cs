using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    /// <summary>
    /// contains only properties needed for updating agent profile in AI Letta Service
    /// </summary>
    internal class LettaAgentInfoForUpdateProfileDTO
    {
        [JsonPropertyName("id")]
        public string AgentId { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string AgentName { get; set; } = string.Empty;

        [JsonPropertyName("blocks")]
        public IEnumerable<BlockInfo> Blocks { get; set; } = [];

        [JsonPropertyName("tools")]
        public IEnumerable<ToolInfo> Tools { get; set; } = [];

        [JsonPropertyName("metadata")]
        public LettaAgentMetadataDTO Metadata { get; set; } = new LettaAgentMetadataDTO();

        [JsonPropertyName("llm_config")]
        public LettaAgentLLMConfigDTO LLMConfig { get; set; } = new LettaAgentLLMConfigDTO();

        [JsonPropertyName("tool_rules")]
        public IEnumerable<LettaToolRuleDTO>? ToolRules { get; set; }



        internal class BlockInfo
        {
            [JsonPropertyName("id")]
            public string BlockId { get; set; } = string.Empty;

            [JsonPropertyName("label")]
            public string BlockName { get; set; } = string.Empty;
        }

        internal class ToolInfo
        {
            [JsonPropertyName("id")]
            public string ToolId { get; set; } = string.Empty;

            [JsonPropertyName("name")]
            public string ToolName { get; set; } = string.Empty;
        }
    }
}
