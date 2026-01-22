using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaAgentCreateCommand
    {
        [JsonPropertyName("agent_type")]
        public string AgentType { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("initial_message_sequence")]
        public List<object> InitialMessageSequence { get; set; } = new List<object>();

        [JsonPropertyName("memory_blocks")]
        public List<CreateLettaAgentMemoryBlock> MemoryBlocks { get; set; } = new List<CreateLettaAgentMemoryBlock>();

        [JsonPropertyName("block_ids")]
        public List<string> BlockIds { get; set; } = new List<string>();

        [JsonPropertyName("tool_ids")]
        public List<string> ToolIds { get; set; } = new List<string>();

        [JsonPropertyName("metadata")]
        public LettaAgentMetadataDTO Metadata { get; set; } = new LettaAgentMetadataDTO();

        [JsonPropertyName("tags")]
        public List<string> Tags { get; set; } = new List<string>();

        [JsonPropertyName("llm_config")]
        public LettaAgentLLMConfigDTO LlmConfig { get; set; } = new LettaAgentLLMConfigDTO();

        [JsonPropertyName("embedding_config")]
        public LettaAgentEmbeddingConfigDTO EmbeddingConfig { get; set; } = new LettaAgentEmbeddingConfigDTO();

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("system")]
        public string System { get; set; } = string.Empty;

        [JsonPropertyName("tool_rules")]
        public IEnumerable<LettaToolRuleDTO>? ToolRules { get; set; }


        public class CreateLettaAgentMemoryBlock
        {
            [JsonPropertyName("description")]
            public string Description { get; set; } = string.Empty;

            [JsonPropertyName("label")]
            public string Label { get; set; } = string.Empty;

            [JsonPropertyName("value")]
            public string Value { get; set; } = string.Empty;

            [JsonPropertyName("read_only")]
            public bool ReadOnly { get; set; }
        }
    }
}