using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Application.Repositories;
using Microsoft.Extensions.Logging;
using ChatAssistantBackend.Services;
using ChatAssistantBackend.Application.Exceptions;

namespace ChatAssistantBackend.Application.Services
{
    public class ChatRoomService : IChatRoomService
    {
        private readonly ILogger<ChatRoomService> _logger;
        private readonly IChatRoomRepository _repository;


        public ChatRoomService(
            ILogger<ChatRoomService> logger,
            IChatRoomRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }


        private void ValidateChatRoom(ChatRoom chatRoom)
        {
            if (chatRoom.IsChatGroup)
            {
                // For group chats: ChatGroupName is required, person fields must be null
                if (string.IsNullOrWhiteSpace(chatRoom.ChatGroupName))
                {
                    throw new ValidationException("ChatRoom", "ChatGroupName is required when IsChatGroup is true");
                }

                var invalidFields = new List<string>();

                if (!string.IsNullOrWhiteSpace(chatRoom.ChatPersonEmail))
                {
                    invalidFields.Add("ChatPersonEmail");
                }

                if (!string.IsNullOrWhiteSpace(chatRoom.ChatPersonName))
                {
                    invalidFields.Add("ChatPersonName");
                }

                if (invalidFields.Any())
                {
                    var fieldList = string.Join(", ", invalidFields);
                    throw new ValidationException("ChatRoom", $"{fieldList} must be null when IsChatGroup is true");
                }
            }
            else
            {
                // For person chats: ChatPersonEmail and ChatPersonName are required, ChatGroupName must be null
                var missingFields = new List<string>();

                if (string.IsNullOrWhiteSpace(chatRoom.ChatPersonEmail))
                {
                    missingFields.Add("ChatPersonEmail");
                }

                if (string.IsNullOrWhiteSpace(chatRoom.ChatPersonName))
                {
                    missingFields.Add("ChatPersonName");
                }

                if (missingFields.Any())
                {
                    var fieldList = string.Join(", ", missingFields);
                    throw new ValidationException("ChatRoom", $"{fieldList} are required when IsChatGroup is false");
                }

                if (!string.IsNullOrWhiteSpace(chatRoom.ChatGroupName))
                {
                    throw new ValidationException("ChatRoom", "ChatGroupName must be null when IsChatGroup is false");
                }
            }
        }


        public async Task<ChatRoom?> GetByRoomIdAsync(string roomId)
        {
            var chatRoom = await _repository.FindByRoomIdAsync(roomId);

            if (chatRoom == null)
            {
                _logger.LogWarning("ChatRoom with RoomId {roomId} not found", roomId);
                return null;
            }

            _logger.LogInformation("ChatRoom with RoomId {roomId} retrieved successfully", roomId);
            return chatRoom;
        }


        public async Task<IEnumerable<ChatRoom>> GetAllAsync()
        {
            var chatRooms = await _repository.FindAllAsync();
            _logger.LogInformation("Retrieved {count} ChatRooms", chatRooms.Count());
            return chatRooms;
        }


        public async Task<IEnumerable<ChatRoom>> GetByChatGroupNameAsync(string chatGroupName)
        {
            var chatRooms = await _repository.FindByChatGroupNameAsync(chatGroupName);
            _logger.LogInformation("Retrieved {count} ChatRooms by ChatGroupName: {chatGroupName}", chatRooms.Count(), chatGroupName);
            return chatRooms;
        }


        public async Task<IEnumerable<ChatRoom>> GetByChatPersonEmailAsync(string chatPersonEmail)
        {
            var chatRooms = await _repository.FindByChatPersonEmailAsync(chatPersonEmail);
            _logger.LogInformation("Retrieved {count} ChatRooms by ChatPersonEmail: {chatPersonEmail}", chatRooms.Count(), chatPersonEmail);
            return chatRooms;
        }


        public async Task<IEnumerable<ChatRoom>> GetByAgentIdAsync(string agentId)
        {
            var chatRooms = await _repository.FindByAgentIdAsync(agentId);
            _logger.LogInformation("Retrieved {count} ChatRooms by AgentId: {agentId}", chatRooms.Count(), agentId);
            return chatRooms;
        }


        public async Task<ChatRoom> CreateAsync(ChatRoom chatRoom)
        {
            // Business logic validation
            ValidateChatRoom(chatRoom);

            // Database operation
            try
            {
                var createdChatRoom = await _repository.InsertAsync(chatRoom);
                _logger.LogInformation("ChatRoom created successfully with RoomId: {roomId}", chatRoom.RoomId);
                return createdChatRoom;
            }
            catch (DuplicateKeyRepositoryException ex)
            {
                var message = $"ChatRoom with RoomId '{chatRoom.RoomId}' already exists";
                throw new ConflictException("ChatRoom", message, ex);
            }
        }


        public async Task<ChatRoom?> UpdateAsync(string roomId, ChatRoom chatRoom)
        {
            // Business logic validation
            ValidateChatRoom(chatRoom);

            // Database operation
            var updatedChatRoom = await _repository.UpdateEntityAsync(roomId, chatRoom);

            if (updatedChatRoom == null)
            {
                _logger.LogWarning("ChatRoom with RoomId {roomId} not found for update", roomId);
                return null;
            }

            _logger.LogInformation("ChatRoom with RoomId {roomId} updated successfully", roomId);
            return updatedChatRoom;
        }


        public async Task<bool> DeleteAsync(string roomId)
        {
            // Database operation
            var deleted = await _repository.DeleteByRoomIdAsync(roomId);

            if (deleted)
            {
                _logger.LogInformation("ChatRoom with RoomId {roomId} deleted successfully", roomId);
            }
            else
            {
                _logger.LogWarning("ChatRoom with RoomId {roomId} not found for deletion", roomId);
            }

            return deleted;
        }


        public async Task<bool> ExistsAsync(string roomId)
        {
            // Database operation
            var exists = await _repository.ExistsByRoomIdAsync(roomId);

            _logger.LogInformation("ChatRoom with RoomId {roomId} exists: {exists}", roomId, exists);
            return exists;
        }
    }
}