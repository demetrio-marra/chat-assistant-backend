using AutoMapper;
using ChatAssistantBackend.Application.Repositories;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ChatAssistantBackend.Infrastructure.Configuration.Persistence;
using ChatAssistantBackend.Infrastructure.Entities;

namespace ChatAssistantBackend.Infrastructure.Repositories
{
    public class MongoAgentProfilesRepository : IAgentProfilesRepository
    {
        private readonly ILogger<MongoAgentProfilesRepository> _logger;
        private readonly IMongoCollection<AgentProfileEntity> _agentProfileCollection;
        private readonly IMapper _mapper;

        public MongoAgentProfilesRepository(
            ILogger<MongoAgentProfilesRepository> logger,
            IOptions<AgentProfileMongoConfiguration> configuration,
            IMapper mapper)
        {
            _logger = logger;
            _mapper = mapper;

            var conf = configuration.Value;

            var mongoClient = new MongoClient(conf.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(conf.DatabaseName);
            _agentProfileCollection = mongoDatabase.GetCollection<AgentProfileEntity>(conf.CollectionName);

            // Ensure index on Name
            var indexKeys = Builders<AgentProfileEntity>.IndexKeys.Ascending(u => u.Name);
            var indexModel = new CreateIndexModel<AgentProfileEntity>(indexKeys, new CreateIndexOptions { Unique = true });
            _agentProfileCollection.Indexes.CreateOne(indexModel);
        }

        public async Task<AgentProfile?> GetByIdAsync(string id)
        {
            if (!Guid.TryParse(id, out var guidId))
            {
                _logger.LogError("Invalid GUID format for ID: {id}", id);
                return null;
            }

            var entity = await _agentProfileCollection
                .Find(x => x.Id == guidId)
                .FirstOrDefaultAsync();

            if (entity == null)
            {
                _logger.LogWarning("AgentProfile with ID {id} not found", id);
                return null;
            }

            _logger.LogInformation("AgentProfile with ID {id} retrieved successfully", id);
            return _mapper.Map<AgentProfile>(entity);
        }

        public async Task<AgentProfile?> GetByNameAsync(string name)
        {
            var entity = await _agentProfileCollection
                .Find(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                .FirstOrDefaultAsync();

            if (entity == null)
            {
                _logger.LogWarning("AgentProfile with Name {name} not found", name);
                return null;
            }

            _logger.LogInformation("AgentProfile with Name {name} retrieved successfully", name);
            return _mapper.Map<AgentProfile>(entity);
        }

        public async Task<IEnumerable<AgentProfile>> GetAllAsync()
        {
            var entities = await _agentProfileCollection
                .Find(_ => true)
                .ToListAsync();

            _logger.LogInformation("Retrieved {count} AgentProfiles", entities.Count);
            return entities.Select(entity => _mapper.Map<AgentProfile>(entity));
        }

        public async Task<AgentProfile> CreateAsync(AgentProfile agentProfile)
        {
            var entity = new AgentProfileEntity
            {
                Name = agentProfile.Name,
                ModelName = agentProfile.ModelName,
                ModelMaximumContextSize = agentProfile.ModelMaximumContextSize,
                ToolNames = agentProfile.ToolNames,
                CustomInformationNames = agentProfile.CustomInformationNames,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                await _agentProfileCollection.InsertOneAsync(entity);

                _logger.LogInformation("AgentProfile created successfully with ID: {id}", entity.Id);
                return _mapper.Map<AgentProfile>(entity);
            }
            catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                var message = $"Agent profile with name '{agentProfile.Name}' already exists";
                throw new ConflictException("AgentProfile", message, ex);
            }
        }

        public async Task<AgentProfile?> UpdateAsync(string id, AgentProfile agentProfile)
        {
            if (!Guid.TryParse(id, out var guidId))
            {
                _logger.LogError("Invalid GUID format for ID: {id}", id);
                return null;
            }

            var filter = Builders<AgentProfileEntity>.Filter.Eq(x => x.Id, guidId);
            var update = Builders<AgentProfileEntity>.Update
                .Set(x => x.Name, agentProfile.Name)
                .Set(x => x.ModelName, agentProfile.ModelName)
                .Set(x => x.ModelMaximumContextSize, agentProfile.ModelMaximumContextSize)
                .Set(x => x.ToolNames, agentProfile.ToolNames)
                .Set(x => x.CustomInformationNames, agentProfile.CustomInformationNames)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            var options = new FindOneAndUpdateOptions<AgentProfileEntity>
            {
                ReturnDocument = ReturnDocument.After
            };

            var updatedEntity = await _agentProfileCollection.FindOneAndUpdateAsync(filter, update, options);

            if (updatedEntity == null)
            {
                _logger.LogWarning("AgentProfile with ID {id} not found for update", id);
                return null;
            }

            _logger.LogInformation("AgentProfile with ID {id} updated successfully", id);
            return _mapper.Map<AgentProfile>(updatedEntity);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!Guid.TryParse(id, out var guidId))
            {
                _logger.LogError("Invalid GUID format for ID: {id}", id);
                return false;
            }

            var result = await _agentProfileCollection.DeleteOneAsync(x => x.Id == guidId);

            if (result.DeletedCount > 0)
            {
                _logger.LogInformation("AgentProfile with ID {id} deleted successfully", id);
                return true;
            }

            _logger.LogWarning("AgentProfile with ID {id} not found for deletion", id);
            return false;
        }

        public async Task<bool> ExistsAsync(string id)
        {
            if (!Guid.TryParse(id, out var guidId))
            {
                _logger.LogError("Invalid GUID format for ID: {id}", id);
                return false;
            }

            var count = await _agentProfileCollection.CountDocumentsAsync(x => x.Id == guidId);
            var exists = count > 0;

            _logger.LogInformation("AgentProfile with ID {id} exists: {exists}", id, exists);
            return exists;
        }
    }
}