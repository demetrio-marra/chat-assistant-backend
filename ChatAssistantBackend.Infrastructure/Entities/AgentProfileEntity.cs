using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatAssistantBackend.Infrastructure.Entities
{
    public class AgentProfileEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("modelName")]
        public string ModelName { get; set; } = string.Empty;

        [BsonElement("modelMaximumContextSize")]
        public int ModelMaximumContextSize { get; set; }

        [BsonElement("toolNames")]
        public IEnumerable<string> ToolNames { get; set; } = Array.Empty<string>();

        [BsonElement("customInformationNames")]
        public IEnumerable<string> CustomInformationNames { get; set; } = Array.Empty<string>();

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}