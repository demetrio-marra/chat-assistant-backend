using AutoMapper;
using ChatAssistantBackend.Application.Exceptions;
using ChatAssistantBackend.Application.Repositories;
using ChatAssistantBackend.Infrastructure.Configuration.Persistence;
using ChatAssistantBackend.Infrastructure.Entities;
using ChatAssistantBackend.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ChatAssistantBackend.Infrastructure.Repositories
{
    public class MongoChatRoomRepository : IChatRoomRepository
    {
        private readonly IMongoCollection<ChatRoomEntity> _chatRoomCollection;
        private readonly IMapper _mapper;

        public MongoChatRoomRepository(
            IOptions<ChatRoomMongoConfiguration> configuration,
            IMapper mapper)
        {
            _mapper = mapper;

            var conf = configuration.Value;

            var mongoClient = new MongoClient(conf.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(conf.DatabaseName);
            _chatRoomCollection = mongoDatabase.GetCollection<ChatRoomEntity>(conf.CollectionName);

            // Create indexes
            CreateIndexes();
        }


        private void CreateIndexes()
        {
            var indexModels = new List<CreateIndexModel<ChatRoomEntity>>
            {
                // Unique index on RoomId
                new CreateIndexModel<ChatRoomEntity>(
                    Builders<ChatRoomEntity>.IndexKeys.Ascending(x => x.RoomId),
                    new CreateIndexOptions { Unique = true }),
   
                // Non-unique index on ChatGroupName
                new CreateIndexModel<ChatRoomEntity>(
                    Builders<ChatRoomEntity>.IndexKeys.Ascending(x => x.ChatGroupName)),
         
                // Non-unique index on ChatPersonEmail
                new CreateIndexModel<ChatRoomEntity>(
                    Builders<ChatRoomEntity>.IndexKeys.Ascending(x => x.ChatPersonEmail)),
 
                // Non-unique index on AgentId
                new CreateIndexModel<ChatRoomEntity>(
                    Builders<ChatRoomEntity>.IndexKeys.Ascending(x => x.AgentId))
            };

            _chatRoomCollection.Indexes.CreateMany(indexModels);
        }


        public async Task<ChatRoom?> FindByRoomIdAsync(string roomId)
        {
            var entity = await _chatRoomCollection
                .Find(x => x.RoomId == roomId)
                .FirstOrDefaultAsync();

            return entity != null ? _mapper.Map<ChatRoom>(entity) : null;
        }


        public async Task<IEnumerable<ChatRoom>> FindAllAsync()
        {
            var entities = await _chatRoomCollection
                .Find(_ => true)
                .ToListAsync();

            return entities.Select(entity => _mapper.Map<ChatRoom>(entity));
        }


        public async Task<IEnumerable<ChatRoom>> FindByChatGroupNameAsync(string chatGroupName)
        {
            var entities = await _chatRoomCollection
                .Find(x => x.ChatGroupName == chatGroupName)
                .ToListAsync();

            return entities.Select(entity => _mapper.Map<ChatRoom>(entity));
        }


        public async Task<IEnumerable<ChatRoom>> FindByChatPersonEmailAsync(string chatPersonEmail)
        {
            var entities = await _chatRoomCollection
                .Find(x => x.ChatPersonEmail == chatPersonEmail)
                .ToListAsync();

            return entities.Select(entity => _mapper.Map<ChatRoom>(entity));
        }


        public async Task<IEnumerable<ChatRoom>> FindByAgentIdAsync(string agentId)
        {
            var entities = await _chatRoomCollection
                .Find(x => x.AgentId == agentId)
                .ToListAsync();

            return entities.Select(entity => _mapper.Map<ChatRoom>(entity));
        }


        public async Task<ChatRoom> InsertAsync(ChatRoom chatRoom)
        {
            try
            {
                var entity = _mapper.Map<ChatRoomEntity>(chatRoom);
                entity.WhenCreated = DateTime.UtcNow;
                entity.WhenUpdated = DateTime.UtcNow;

                await _chatRoomCollection.InsertOneAsync(entity);
                return _mapper.Map<ChatRoom>(entity);
            }
            catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                var message = $"ChatRoom with RoomId '{chatRoom.RoomId}' already exists";
                throw new DuplicateKeyRepositoryException("ChatRoom", message, ex);
            }
        }


        public async Task<ChatRoom?> UpdateEntityAsync(string roomId, ChatRoom chatRoom)
        {
            var filter = Builders<ChatRoomEntity>.Filter.Eq(x => x.RoomId, roomId);
            var update = Builders<ChatRoomEntity>.Update
                .Set(x => x.IsChatGroup, chatRoom.IsChatGroup)
                .Set(x => x.ChatGroupName, chatRoom.ChatGroupName)
                .Set(x => x.ChatPersonName, chatRoom.ChatPersonName)
                .Set(x => x.ChatPersonEmail, chatRoom.ChatPersonEmail)
                .Set(x => x.AgentProfiles, chatRoom.AgentProfiles)
                .Set(x => x.AgentId, chatRoom.AgentId)
                .Set(x => x.WhenUpdated, DateTime.UtcNow);

            var options = new FindOneAndUpdateOptions<ChatRoomEntity>
            {
                ReturnDocument = ReturnDocument.After
            };

            var updatedEntity = await _chatRoomCollection.FindOneAndUpdateAsync(filter, update, options);
            return updatedEntity != null ? _mapper.Map<ChatRoom>(updatedEntity) : null;
        }


        public async Task<bool> DeleteByRoomIdAsync(string roomId)
        {
            var result = await _chatRoomCollection.DeleteOneAsync(x => x.RoomId == roomId);
            return result.DeletedCount > 0;
        }


        public async Task<bool> ExistsByRoomIdAsync(string roomId)
        {
            var count = await _chatRoomCollection.CountDocumentsAsync(x => x.RoomId == roomId);
            return count > 0;
        }
    }
}