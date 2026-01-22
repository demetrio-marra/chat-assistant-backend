using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaAgentEmbeddingConfigDTO
    {
        [JsonPropertyName("embedding_endpoint_type")]
        public string EmbeddingEndpointType { get; set; } = string.Empty;
        [JsonPropertyName("embedding_endpoint")]
        public string EmbeddingEndpoint { get; set; } = string.Empty;
        [JsonPropertyName("embedding_model")]
        public string EmbeddingModel { get; set; } = string.Empty;
        [JsonPropertyName("embedding_dim")]
        public int EmbeddingDim { get; set; }
        [JsonPropertyName("embedding_chunk_size")]
        public int EmbeddingChunkSize { get; set; }
        [JsonPropertyName("handle")]
        public string Handle { get; set; } = string.Empty;
        [JsonPropertyName("batch_size")]
        public int BatchSize { get; set; }
    }
}
