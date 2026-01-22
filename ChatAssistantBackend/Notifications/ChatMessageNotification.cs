namespace ChatAssistantBackend.Notifications
{
    public class ChatMessageNotification
    {       
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserDisplayName { get; set; }
        public string RoomId { get; set; }
        public string MessageText { get; set; }
        public string MessageId { get; set; }
        public bool IsChatGroup { get; set; }
    }
}
