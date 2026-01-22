namespace ChatAssistantBackend.Models
{
    public class ChatRoom
    {
        public required string RoomId { get; set; }
        public required bool IsChatGroup { get; set; }
        public string? ChatGroupName { get; set; }
        public string? ChatPersonName { get; set; }
        public string? ChatPersonEmail { get; set; }
        public List<string> AgentProfiles { get; set; } = new();
        public string? AgentId { get; set; }
    }
}