using System.Text.Json.Serialization;

namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    public class LettaMessageResponseDTO
    {
        public List<ResponseMessageDTO> Messages { get; set; } = new List<ResponseMessageDTO>();
        //public StopReasonDTO StopReason { get; set; }
        //public Usage Usage { get; set; }
    }

    public class ResponseMessageDTO
    {
        public string Id { get; set; }
        
        public DateTime Date { get; set; }

        [JsonPropertyName("message_type")]
        public string MessageType { get; set; }

        public string Content { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("tool_return")]
        public string? ToolReturn { get; set; }

        [JsonPropertyName("tool_call")]
        public LettaToolCallDTO? ToolCall { get; set; }
    }

    public class LettaToolCallDTO
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("arguments")]
        public string Arguments { get; set; } = string.Empty;

        [JsonPropertyName("tool_call_id")]
        public string ToolCallId { get; set; } = string.Empty;  
    }

    //public class StopReasonDTO
    //{
    //    public string StopReasonValue { get; set; }
    //    public string MessageType { get; set; }
    //}

    //public class Usage
    //{
    //    public string MessageType { get; set; }
    //    public int CompletionTokens { get; set; }
    //    public int PromptTokens { get; set; }
    //    public int TotalTokens { get; set; }
    //    public int StepCount { get; set; }
    //    public List<List<StepMessage>> StepsMessages { get; set; } = new List<List<StepMessage>>();
    //    public List<string> RunIds { get; set; } = new List<string>();
    //}

    //public class StepMessage
    //{
    //    public string Role { get; set; }
    //    public string CreatedById { get; set; }
    //    public string LastUpdatedById { get; set; }
    //    public DateTime CreatedAt { get; set; }
    //    public DateTime UpdatedAt { get; set; }
    //    public string Id { get; set; }
    //    public string AgentId { get; set; }
    //    public string Model { get; set; }
    //    public List<ContentItem> Content { get; set; } = new List<ContentItem>();
    //    public string Name { get; set; }
    //    public List<ToolCall> ToolCalls { get; set; } = new List<ToolCall>();
    //    public string ToolCallId { get; set; }
    //    public string StepId { get; set; }
    //    public string Otid { get; set; }
    //    public List<ToolReturn> ToolReturns { get; set; } = new List<ToolReturn>();
    //    public string GroupId { get; set; }
    //    public string SenderId { get; set; }
    //    public string BatchItemId { get; set; }
    //    public bool IsErr { get; set; }
    //}

    //public class ContentItem
    //{
    //    public string Type { get; set; }
    //    // Può contenere altre proprietà specifiche del tipo di contenuto
    //}

    //public class ToolCall
    //{
    //    public string Id { get; set; }
    //    public ToolFunction Function { get; set; }
    //    public string Type { get; set; }
    //}

    //public class ToolFunction
    //{
    //    public string Arguments { get; set; }
    //    public string Name { get; set; }
    //}

    //public class ToolReturn
    //{
    //    public string Status { get; set; }
    //    public List<string> Stdout { get; set; } = new List<string>();
    //    public List<string> Stderr { get; set; } = new List<string>();
    //}
}
