using ChatAssistantBackend.Models;
using ChatAssistantBackend.Services;
using Microsoft.Extensions.Logging;

namespace ChatAssistantBackend.Application.Services
{
    /// <summary>
    /// Service for managing Access Control Lists (ACLs)
    /// </summary>
    public class AclService : IAclService
    {
        private readonly ILogger<AclService> _logger;
        private readonly IAclInfrastructureService _infrastructureAclService;
        private readonly IChatRoomService _chatRoomService;

        public AclService(
            ILogger<AclService> logger,
            IAclInfrastructureService infrastructureAclService,
            IChatRoomService chatRoomService)
        {
            _logger = logger;
            _infrastructureAclService = infrastructureAclService;
            _chatRoomService = chatRoomService;
        }

        public async Task<AclModel?> GetAclAsync(string userEmail)
        {
            var acl = await _infrastructureAclService.GetAclAsync(userEmail);

            if (acl == null)
            {
                _logger.LogInformation("ACL not found for user {userEmail}", userEmail);
            }
            else
            {
                _logger.LogInformation("ACL retrieved successfully for user {userEmail}. CanAccessChatAssistant: {canAccess}", userEmail, acl.CanAccessChatAssistant);
            }

            return acl;
        }

        public async Task<AclDataDetail?> GetAclDataDetailByAgentId(string agentId)
        {
            if (string.IsNullOrWhiteSpace(agentId))
            {
                throw new ArgumentException("AgentId cannot be null or empty.", nameof(agentId));
            }

            // Retrieve ChatRoom by AgentId
            var chatRooms = await _chatRoomService.GetByAgentIdAsync(agentId);

            ChatRoom? chatRoom;
            try
            {
                chatRoom = chatRooms.SingleOrDefault();
            }
            catch (InvalidOperationException)
            {
                throw new InvalidOperationException($"Multiple ChatRooms found for AgentId: {agentId}");
            }

            if (chatRoom == null)
            {
                _logger.LogInformation("ACL data detail retrieved for AgentId: {agentId} - No ChatRoom found", agentId);
                return null;
            }

            if (chatRoom.IsChatGroup)
            {
                throw new ArgumentException($"ChatRoom with AgentId: {agentId} is a group chat; ACL retrieval is only supported for individual chats.");
            }

            var aclResult = await _infrastructureAclService.GetAclAsync(chatRoom.ChatPersonEmail!);
            if (aclResult == null)
            {
                _logger.LogInformation("ACL data detail retrieved for AgentId: {agentId} - ACL not found for user {userEmail}", agentId, chatRoom.ChatPersonEmail);
                return null;
            }

            _logger.LogInformation("ACL data detail retrieved successfully for AgentId: {agentId}", agentId);

            return aclResult.AclDataDetail;
        }
    }
}
