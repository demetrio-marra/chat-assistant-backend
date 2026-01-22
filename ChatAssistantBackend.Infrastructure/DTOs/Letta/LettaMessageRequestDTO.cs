namespace ChatAssistantBackend.Infrastructure.DTOs.Letta
{
    // DTO per la richiesta
    public class LettaMessageRequestDTO
    {
        public List<MessageDTO> Messages { get; set; } = new List<MessageDTO>();
    }

    public class MessageDTO
    {
        public string Role { get; set; }

        public string Content { get; set; }
    }

}