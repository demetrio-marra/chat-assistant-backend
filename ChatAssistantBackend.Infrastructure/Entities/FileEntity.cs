using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatAssistantBackend.Infrastructure.Entities
{
    /// <summary>
    /// MongoDB entity for file metadata and content
    /// </summary>
    public class FileEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("fileName")]
        public required string FileName { get; set; }

        [BsonElement("fileExtension")]
        public required string FileExtension { get; set; }

        [BsonElement("contentType")]
        public required string ContentType { get; set; }

        [BsonElement("fileSizeBytes")]
        public long FileSizeBytes { get; set; }

        [BsonElement("uploadedAt")]
        public DateTime UploadedAt { get; set; }

        [BsonElement("metadata")]
        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();

        [BsonElement("fileContent")]
        public byte[] FileContent { get; set; } = Array.Empty<byte>();
    }
}
