namespace ChatAssistantBackend.Notifications
{
    public class ChatCreatedNotification
    {
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserDisplayName { get; set; }
        public string RoomId { get; set; }
    }
}
