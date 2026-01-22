namespace ChatAssistantBackend.Infrastructure.Configuration.Persistence
{
    public class ChatRoomMongoConfiguration
    {
        public required string ConnectionString { get; set; }
        public required string DatabaseName { get; set; }
        public required string CollectionName { get; set; }
    }
}