using AutoMapper;
using ChatAssistantBackend.Application.Repositories;
using ChatAssistantBackend.Infrastructure.Configuration.Persistence;
using ChatAssistantBackend.Infrastructure.Entities;
using ChatAssistantBackend.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace ChatAssistantBackend.Infrastructure.Repositories
{
    public class MongoFileRepository : IFileRepository
    {
        private readonly IMongoCollection<FileEntity> _fileCollection;
        private readonly IMapper _mapper;
        private readonly ILogger<MongoFileRepository> _logger;

        public MongoFileRepository(
            IOptions<FileServerMongoConfiguration> configuration,
            IMapper mapper,
            ILogger<MongoFileRepository> logger)
        {
            _mapper = mapper;
            _logger = logger;

            var conf = configuration.Value;

            var mongoClient = new MongoClient(conf.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(conf.DatabaseName);
            _fileCollection = mongoDatabase.GetCollection<FileEntity>(conf.CollectionName);

            _logger.LogDebug("MongoFileRepository initialized successfully");
        }

        public async Task<FileMetadata> SaveFileAsync(FileMetadata metadata, Stream fileContent)
        {
            // Read file content into byte array
            byte[] fileBytes;
            using (var memoryStream = new MemoryStream())
            {
                await fileContent.CopyToAsync(memoryStream);
                fileBytes = memoryStream.ToArray();
            }

            // Update file size if it wasn't set
            if (metadata.FileSizeBytes == 0)
            {
                metadata.FileSizeBytes = fileBytes.Length;
            }

            var entity = _mapper.Map<FileEntity>(metadata);
            entity.FileContent = fileBytes;
            entity.UploadedAt = DateTime.UtcNow;

            await _fileCollection.InsertOneAsync(entity);
            
            _logger.LogDebug("File saved to MongoDB with Id: {id}", entity.Id);

            return _mapper.Map<FileMetadata>(entity);
        }

        public async Task<Stream?> GetFileContentAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                _logger.LogDebug("Invalid ObjectId format: {id}", id);
                return null;
            }

            var entity = await _fileCollection
                .Find(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (entity == null)
            {
                _logger.LogDebug("File content not found for Id: {id}", id);
                return null;
            }

            _logger.LogDebug("File content retrieved from MongoDB for Id: {id}", id);
            return new MemoryStream(entity.FileContent);
        }

        public async Task<FileMetadata?> GetFileMetadataAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                _logger.LogDebug("Invalid ObjectId format: {id}", id);
                return null;
            }

            var entity = await _fileCollection
                .Find(x => x.Id == id)
                .Project<FileEntity>(Builders<FileEntity>.Projection
                    .Exclude(x => x.FileContent)) // Exclude file content to improve performance
                .FirstOrDefaultAsync();

            if (entity == null)
            {
                _logger.LogDebug("File metadata not found for Id: {id}", id);
                return null;
            }

            _logger.LogDebug("File metadata retrieved from MongoDB for Id: {id}", id);
            
            var metadata = _mapper.Map<FileMetadata>(entity);
            return metadata;
        }

        public async Task<bool> FileExistsAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                _logger.LogDebug("Invalid ObjectId format: {id}", id);
                return false;
            }

            var count = await _fileCollection.CountDocumentsAsync(x => x.Id == id);
            
            _logger.LogDebug("File existence check for Id {id}: {exists}", id, count > 0);
            
            return count > 0;
        }

        public async Task<bool> DeleteFileAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                _logger.LogDebug("Invalid ObjectId format: {id}", id);
                return false;
            }

            var result = await _fileCollection.DeleteOneAsync(x => x.Id == id);
            
            _logger.LogDebug("Delete operation for Id {id}: {deleted}", id, result.DeletedCount > 0);
            
            return result.DeletedCount > 0;
        }

        public async Task<long> DeleteFilesOlderThanAsync(DateTime olderThan)
        {
            var result = await _fileCollection.DeleteManyAsync(x => x.UploadedAt < olderThan);
            
            _logger.LogDebug("Deleted {count} files older than {date}", result.DeletedCount, olderThan);
            
            return result.DeletedCount;
        }
    }
}
