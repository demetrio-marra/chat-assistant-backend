using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatAssistantBackend.Infrastructure.Entities
{
 public class ChatRoomEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; }

        [BsonElement("roomId")]
        public string RoomId { get; set; } = string.Empty;

        [BsonElement("isChatGroup")]
        public bool IsChatGroup { get; set; }

        [BsonElement("chatGroupName")]
        public string? ChatGroupName { get; set; }

        [BsonElement("chatPersonName")]
        public string? ChatPersonName { get; set; }

        [BsonElement("chatPersonEmail")]
        public string? ChatPersonEmail { get; set; }

        [BsonElement("agentProfiles")]
        public List<string>? AgentProfiles { get; set; }

        [BsonElement("agentId")]
        public string? AgentId { get; set; }

        [BsonElement("whenCreated")]
        public DateTime WhenCreated { get; set; } = DateTime.UtcNow;

        [BsonElement("whenUpdated")]
        public DateTime WhenUpdated { get; set; } = DateTime.UtcNow;
    }
}