using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class CreateAgentResponseDTO
    {
        public string Id { get; set; }

        //public string Name { get; set; }

        //public string System { get; set; }

        //public string AgentType { get; set; }

        //public List<string> Tags { get; set; } = new List<string>();

        //public string CreatedById { get; set; }

        //public string LastUpdatedById { get; set; }

        //public DateTime CreatedAt { get; set; }

        //public DateTime UpdatedAt { get; set; }

        //public string Description { get; set; }

        //public string ProjectId { get; set; }

        //public string TemplateId { get; set; }

        //public string BaseTemplateId { get; set; }

        //public List<string> IdentityIds { get; set; } = new List<string>();

        //public bool MessageBufferAutoclear { get; set; }

        //public bool EnableSleeptime { get; set; }

        //public DateTime? LastRunCompletion { get; set; }

        //public int LastRunDurationMs { get; set; }

        //public string Timezone { get; set; }

        //public int MaxFilesOpen { get; set; }

        //public int PerFileViewWindowCharLimit { get; set; }

        //public bool Hidden { get; set; }

        public IEnumerable<LettaToolDTO> Tools { get; set; } = [];

        [JsonPropertyName("tool_rules")]
        public IEnumerable<LettaToolRuleDTO> ToolRules { get; set; } = [];
    }
}
