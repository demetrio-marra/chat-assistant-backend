namespace ChatAssistantBackend.Application.Exceptions
{
    public class AIAgenticServiceIncorrectResponseException : Exception
    {
        public string AgentId { get; set; }
        public string MessageId { get; set; }
        public string Reason { get; set; }


        public AIAgenticServiceIncorrectResponseException(string agentId, string messageId, string reason)
            : base($"The AI Agentic service returned an incorrect response for Agent ID: {agentId}, Message ID: {messageId}. Reason: {reason}")
        {
            AgentId = agentId;
            MessageId = messageId;
            Reason = reason;
        }
    }
}
