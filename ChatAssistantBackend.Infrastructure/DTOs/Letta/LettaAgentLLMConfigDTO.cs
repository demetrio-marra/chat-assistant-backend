using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaAgentLLMConfigDTO
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("model_endpoint_type")]
        public string ModelEndpointType { get; set; } = string.Empty;

        [JsonPropertyName("model_endpoint")]
        public string ModelEndpoint { get; set; } = string.Empty;

        [JsonPropertyName("provider_name")]
        public string ProviderName { get; set; } = string.Empty;

        [JsonPropertyName("provider_category")]
        public string ProviderCategory { get; set; } = string.Empty;

        [JsonPropertyName("model_wrapper")]
        public object? ModelWrapper { get; set; }

        [JsonPropertyName("context_window")]
        public int ContextWindow { get; set; }

        [JsonPropertyName("put_inner_thoughts_in_kwargs")]
        public bool PutInnerThoughtsInKwargs { get; set; }

        [JsonPropertyName("handle")]
        public string Handle { get; set; } = string.Empty;

        [JsonPropertyName("temperature")]
        public double Temperature { get; set; }

        [JsonPropertyName("max_tokens")]
        public int? MaxTokens { get; set; }

        [JsonPropertyName("enable_reasoner")]
        public bool EnableReasoner { get; set; }

        [JsonPropertyName("reasoning_effort")]
        public object? ReasoningEffort { get; set; }

        [JsonPropertyName("max_reasoning_tokens")]
        public int MaxReasoningTokens { get; set; }

        [JsonPropertyName("frequency_penalty")]
        public double? FrequencyPenalty { get; set; }

        [JsonPropertyName("compatibility_type")]
        public string? CompatibilityType { get; set; }

        [JsonPropertyName("verbosity")]
        public string? Verbosity { get; set; }

        [JsonPropertyName("tier")]
        public string? Tier { get; set; }


        public LettaAgentLLMConfigDTO()
        {
            
        }
        public LettaAgentLLMConfigDTO(LettaAgentLLMConfigDTO other)
        {
            Model = other.Model;
            ModelEndpointType = other.ModelEndpointType;
            ModelEndpoint = other.ModelEndpoint;
            ProviderName = other.ProviderName;
            ProviderCategory = other.ProviderCategory;
            ModelWrapper = other.ModelWrapper;
            ContextWindow = other.ContextWindow;
            PutInnerThoughtsInKwargs = other.PutInnerThoughtsInKwargs;
            Handle = other.Handle;
            Temperature = other.Temperature;
            MaxTokens = other.MaxTokens;
            EnableReasoner = other.EnableReasoner;
            ReasoningEffort = other.ReasoningEffort;
            MaxReasoningTokens = other.MaxReasoningTokens;
            FrequencyPenalty = other.FrequencyPenalty;
            CompatibilityType = other.CompatibilityType;
            Verbosity = other.Verbosity;
            Tier = other.Tier;
        }
    }
}
