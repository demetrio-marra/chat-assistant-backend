namespace ChatAssistantBackend.Notifications
{
    public class BotJoinedGroupNotification
    {
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserDisplayName { get; set; }
        public string RoomId { get; set; }
        public string GroupName { get; set; }
        public string BotDisplayName { get; set; }
    }
}
