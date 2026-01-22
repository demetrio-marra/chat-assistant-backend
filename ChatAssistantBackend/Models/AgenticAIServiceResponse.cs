namespace ChatAssistantBackend.Models
{
    public class AgenticAIServiceResponse
    {
        public string? ResponseText { get; set; }
        public AgenticAIToolResponse? ResponseTool { get; set; }
        public string OriginalMessageId { get; set; } = string.Empty;


        public class AgenticAIToolResponse
        {
            public string Name { get; set; } = string.Empty;
            public string Result { get; set; } = string.Empty;
            public ChatMessageToolResultType ResultType { get; set; }
        }
    }
}
