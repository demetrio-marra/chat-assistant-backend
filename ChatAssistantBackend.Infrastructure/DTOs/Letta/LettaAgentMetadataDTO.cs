using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaAgentMetadataDTO
    {
        [JsonPropertyName("generated-by")]
        public string GeneratedBy { get; set; } = string.Empty;

        [JsonPropertyName("template-date")]
        public string TemplateDate { get; set; } = string.Empty;

        [JsonPropertyName("webexContextId")]
        public string WebexContextId { get; set; } = string.Empty;

        [JsonPropertyName("userDisplayName")]
        public string UserDisplayName { get; set; } = string.Empty;

        [JsonPropertyName("isWebexContextChatGroup")]
        public bool IsWebexContextChatGroup { get; set; }

        [JsonPropertyName("profilesNames")]
        public string ProfilesNames { get; set; } = string.Empty;

        [JsonPropertyName("profileToolsNames")]
        public string ProfileToolsNames { get; set; } = string.Empty;

        [JsonPropertyName("profileMemoryBlocksNames")]
        public string ProfileMemoryBlocksNames { get; set; } = string.Empty;


        public LettaAgentMetadataDTO()
        {
            
        }

        public LettaAgentMetadataDTO(LettaAgentMetadataDTO other)
        {
            GeneratedBy = other.GeneratedBy;
            TemplateDate = other.TemplateDate;
            WebexContextId = other.WebexContextId;
            UserDisplayName = other.UserDisplayName;
            IsWebexContextChatGroup = other.IsWebexContextChatGroup;
            ProfileToolsNames = other.ProfileToolsNames;
            ProfileMemoryBlocksNames = other.ProfileMemoryBlocksNames;
        }
    }
}
