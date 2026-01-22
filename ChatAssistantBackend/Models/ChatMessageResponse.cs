namespace ChatAssistantBackend.Models
{
    public class ChatMessageResponse
    {
        public string? ResponseText { get; set; }
        public ToolResponse? ResponseTool { get; set; }
        public string OriginalMessageId { get; set; } = string.Empty;
        public string MessageRoomId { get; set; } = string.Empty;


        public class ToolResponse
        {
            public string Name { get; set; } = string.Empty;
            public string Result { get; set; } = string.Empty;
            public ChatMessageToolResultType ResultType { get; set; } = ChatMessageToolResultType.File;
        }        
    }
}
