using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using Microsoft.Extensions.Logging;
using ChatAssistantBackend.Services;
using ChatAssistantBackend.Application.Exceptions;
using ChatAssistantBackend.Notifications;

namespace ChatAssistantBackend.Application.Services
{
    /// <summary>
    /// Servizio per la gestione delle operazioni di ChatAssistant
    /// </summary>
    public class ChatAssistantService : IChatAssistantService
    {
        private static readonly string NO_CHATGROUPS_SUPPORT_MESSAGE = "Le chat di gruppo non sono supportate";

        private readonly ILogger<IChatAssistantService> _logger;
        private readonly IAgenticAIService _aiService;
        private readonly IAclService _aclService;
        private readonly ChatAssistantConfiguration _doctorClaServiceConfiguration;
        private readonly IChatRoomService _chatRoomService;
        private readonly IAgentProfilesService _agentProfileService;

        public ChatAssistantService(
            ILogger<IChatAssistantService> logger,
            IAgenticAIService aiService,
            IAclService aclService,
            ChatAssistantConfiguration doctorClaServiceConfiguration,
            IChatRoomService chatRoomService,
            IAgentProfilesService agentProfileService)
        {
            _logger = logger;
            _aiService = aiService;
            _aclService = aclService;
            _doctorClaServiceConfiguration = doctorClaServiceConfiguration;
            _chatRoomService = chatRoomService;
            _agentProfileService = agentProfileService;
        }


        public async Task<string> ChatCreatedAsync(ChatCreatedNotification notification)
        {
            var chatRoom = await _chatRoomService.CreateAsync(new ChatRoom
            {
                IsChatGroup = false,
                RoomId = notification.RoomId,
                ChatPersonEmail = notification.UserEmail,
                ChatPersonName = notification.UserDisplayName
            });

            var acl = await ValidateAclForChatRoom(chatRoom);

            var profileAssignedChatRoom = await AssignProfilesToChatRoom(chatRoom, acl.UserProfiles);

            var agentCreatedChatRoom = await CreateAgentOnChatRoom(profileAssignedChatRoom);

            var messageText = _doctorClaServiceConfiguration.WelcomeResponseMessage
                .Replace("{userDisplayName}", agentCreatedChatRoom.ChatPersonName)
                .Replace("{userEmail}", agentCreatedChatRoom.ChatPersonEmail);

            _logger.LogInformation("Chat created successfully for RoomId: {roomId}, AgentId: {agentId}", notification.RoomId, agentCreatedChatRoom.AgentId);

            return await Task.FromResult(messageText);
        }


        public async Task<ChatMessageResponse> MessageSentAsync(ChatMessageNotification incomingMessage)
        {
            var chatRoom = await _chatRoomService.GetByRoomIdAsync(incomingMessage.RoomId);
            if (chatRoom == null)
            {
                _logger.LogDebug("ChatRoom not found for RoomId: {roomId}, creating new chat room", incomingMessage.RoomId);
                chatRoom = await _chatRoomService.CreateAsync(new ChatRoom
                {
                    IsChatGroup = incomingMessage.IsChatGroup,
                    RoomId = incomingMessage.RoomId,
                    ChatPersonEmail = incomingMessage.UserEmail,
                    ChatPersonName = incomingMessage.UserDisplayName
                });
            }

            if (chatRoom.IsChatGroup)
            {
                throw new UnprocessableEntityException("ChatRoom", NO_CHATGROUPS_SUPPORT_MESSAGE);
            }

            var acl = await ValidateAclForChatRoom(chatRoom);

            if (chatRoom.AgentProfiles == null || !chatRoom.AgentProfiles.Any())
            {
                _logger.LogDebug("No profiles assigned to ChatRoom {roomId}, assigning profiles", incomingMessage.RoomId);
                await AssignProfilesToChatRoom(chatRoom, acl.UserProfiles);
            }
            else
            {
                // check if assigned profiles are the same as before
                var assignedProfilesSet = chatRoom.AgentProfiles.ToHashSet(StringComparer.InvariantCultureIgnoreCase);
                var aclProfilesSet = acl.UserProfiles.ToHashSet(StringComparer.InvariantCultureIgnoreCase);
                if (!assignedProfilesSet.SetEquals(aclProfilesSet))
                {
                    _logger.LogDebug("Assigned profiles for ChatRoom {roomId} differ from ACL profiles, updating profiles", incomingMessage.RoomId);
                    await AssignProfilesToChatRoom(chatRoom, acl.UserProfiles);
                }
            }

            // Check if AgentId is set in ChatRoom
            if (string.IsNullOrWhiteSpace(chatRoom.AgentId))
            {
                _logger.LogDebug("No agent created for ChatRoom {roomId}, creating agent", incomingMessage.RoomId);
                chatRoom = await CreateAgentOnChatRoom(chatRoom);
            }

            AgenticAIServiceResponse aiResponse = await ProcessMessageWithRetry(chatRoom.AgentId!, incomingMessage.MessageId, incomingMessage.MessageText, chatRoom.ChatPersonEmail!);
            _logger.LogInformation("Message processed successfully for RoomId: {roomId}, MessageId: {messageId}", incomingMessage.RoomId, incomingMessage.MessageId);

            return new ChatMessageResponse
            {
                OriginalMessageId = aiResponse.OriginalMessageId,
                ResponseText = aiResponse.ResponseText,
                ResponseTool = aiResponse.ResponseTool != null ? new ChatMessageResponse.ToolResponse
                {
                    Name = aiResponse.ResponseTool.Name,
                    Result = aiResponse.ResponseTool.Result,
                    ResultType = aiResponse.ResponseTool.ResultType
                } : null,
                MessageRoomId = incomingMessage.RoomId
            };
        }


        public async Task<string> BotJoinedGroupAsync(BotJoinedGroupNotification notification)
        {
            await _chatRoomService.CreateAsync(new ChatRoom
            {
                IsChatGroup = true,
                RoomId = notification.RoomId,
                ChatGroupName = notification.GroupName
            });

            _logger.LogInformation("Bot joined group processed for RoomId: {roomId}, GroupName: {groupName}", notification.RoomId, notification.GroupName);

            // TODO: l'implementazione è stata rimossa in attesa di definire le logiche di business
            return await Task.FromResult(NO_CHATGROUPS_SUPPORT_MESSAGE);
        }


        public async Task<ChatRoom> AssignProfilesAsync(string roomId, IEnumerable<string> profileNames)
        {
            profileNames = profileNames.Distinct(StringComparer.InvariantCultureIgnoreCase).ToList();

            // Business logic: get existing room and validate
            var existingRoom = await _chatRoomService.GetByRoomIdAsync(roomId);
            if (existingRoom == null)
            {
                throw new UnprocessableEntityException("ChatRoom", $"ChatRoom with RoomId '{roomId}' not found during profile assignment.");
            }

            var assignedProfilesChatRoom = await AssignProfilesToChatRoom(existingRoom, profileNames);

            _logger.LogInformation("Profiles {@profileNames} assigned successfully to ChatRoom with RoomId {roomId}", profileNames, roomId);
            return assignedProfilesChatRoom;
        }


        public async Task<ChatRoom> AssignProfilesByAclAsync(string roomId)
        {
            // Business logic: get existing room and validate
            var existingRoom = await _chatRoomService.GetByRoomIdAsync(roomId);
            if (existingRoom == null)
            {
                throw new UnprocessableEntityException("ChatRoom", $"ChatRoom with RoomId '{roomId}' not found during profile assignment by ACL.");
            }

            // Validate ACL and get profiles
            var acl = await ValidateAclForChatRoom(existingRoom);

            // Assign the profiles from ACL
            var assignedProfilesChatRoom = await AssignProfilesToChatRoom(existingRoom, acl.UserProfiles);

            _logger.LogInformation("Profiles from ACL {@profileNames} assigned successfully to ChatRoom with RoomId {roomId}", acl.UserProfiles, roomId);
            return assignedProfilesChatRoom;
        }


        public async Task<ChatRoom> CreateAgentAsync(string roomId)
        {
            // Business logic: get existing room and validate
            var existingRoom = await _chatRoomService.GetByRoomIdAsync(roomId);
            if (existingRoom == null)
            {
                throw new UnprocessableEntityException("ChatRoom", $"ChatRoom with RoomId '{roomId}' not found during agent creation.");
            }

            // Business logic validations
            ValidateAgentNotAlreadyCreated(existingRoom, roomId);
            ValidateProfilesAssignedForAgentCreation(existingRoom, roomId);

            var profileNames = existingRoom.AgentProfiles!;

            var updatedChatRoom = await CreateAgentOnChatRoom(existingRoom);

            _logger.LogInformation("Agent created successfully for ChatRoom with RoomId {roomId}, AgentId: {agentId}", roomId, updatedChatRoom.AgentId);

            return updatedChatRoom;
        }


        #region private

        private async Task<AgenticAIServiceResponse> ProcessMessageWithRetry(string agentId, string messageId, string messageText, string userEmail, int maxRetries = 2)
        {
            AgenticAIServiceResponse aiResponse;

            // Retry once if response is empty
            // A volte il modello da risposte vuote, quindi ritentiamo una volta
            // TODO: utilizzare una strategia di retry più sofisticata (Polly) che includa anche gli errori e il backoff esponenziale
            var tried = 0;
        try_again_letta_response:

            try
            {
                aiResponse = await _aiService.ProcessMessage(messageId, agentId, messageText, userEmail);
                return aiResponse;
            }
            catch (AIAgenticServiceIncorrectResponseException ex)
            {
                tried++;
                if (tried <= maxRetries)
                {
                    _logger.LogWarning("Incorrect AI response for AgentId: {agentId}, MessageId: {messageId}. Reason: {reason}. Trying again...", ex.AgentId, ex.MessageId, ex.Reason);
                    goto try_again_letta_response;
                }

                throw new UnprocessableEntityException("Message", $"AI service returned incorrect response after retrying for AgentId: {ex.AgentId}, MessageId: {ex.MessageId}");
            }
        }


        private async Task<ChatRoom> AssignProfilesToChatRoom(ChatRoom chatRoom, IEnumerable<string> profileNames)
        {
            if (profileNames == null || !profileNames.Any())
            {
                throw new UnprocessableEntityException("ChatRoom", "No profile names provided for assignment.");
            }

            // Business logic: validate that all profiles exist
            await ValidateProfilesExistAsync(profileNames);

            chatRoom.AgentProfiles = profileNames.ToList();
            var updatedChatRoom = await _chatRoomService.UpdateAsync(chatRoom.RoomId, chatRoom);
            if (updatedChatRoom == null)
            {
                _logger.LogDebug("ChatRoom with RoomId {roomId} not found for profile assignment", chatRoom.RoomId);
                throw new UnprocessableEntityException("ChatRoom", $"ChatRoom with RoomId '{chatRoom.RoomId}' not found during profile assignment.");
            }

            _logger.LogDebug("Profiles {@profileNames} assigned successfully to ChatRoom with RoomId {roomId}", profileNames, chatRoom.RoomId);

            // we must update the agent with the new profiles
            if (!string.IsNullOrWhiteSpace(updatedChatRoom.AgentId))
            {
                var agentProfiles = await LoadAgentProfiles(updatedChatRoom.AgentProfiles);

                await _aiService.UpdateAgentProfile(agentId: updatedChatRoom.AgentId,
                     newAgentProfiles: agentProfiles);

                _logger.LogDebug("Agent {agentId} updated successfully with new profiles for ChatRoom with RoomId {roomId}", updatedChatRoom.AgentId, updatedChatRoom.RoomId);
            }

            return updatedChatRoom;
        }


        private async Task<AclModel> ValidateAclForChatRoom(ChatRoom chatRoom)
        {
            // non è un gruppo: controllo acl
            var acl = await _aclService.GetAclAsync(chatRoom.ChatPersonEmail!);
            if (acl == null)
            {
                throw new AclException("ChatRoom", "Risorsa non trovata nell'ACL. Contattare il supporto tecnico");
            }

            if (!acl.CanAccessChatAssistant)
            {
                var responseText = _doctorClaServiceConfiguration.UserNotAllowedResponseMessage
                    .Replace("{userDisplayName}", chatRoom.ChatPersonEmail)
                    .Replace("{userEmail}", chatRoom.ChatPersonEmail);

                throw new AclException(chatRoom.ChatPersonEmail!, responseText);
            }

            return acl;
        }


        private async Task<ChatRoom> CreateAgentOnChatRoom(ChatRoom existingRoom)
        {
            var agentProfiles = await LoadAgentProfiles(existingRoom.AgentProfiles);

            // Create agent using IAIService based on chat type
            string agentId;
            if (existingRoom.IsChatGroup)
            {
                // For group chats, use the group overload
                agentId = await _aiService.CreateAgentAsync(
                    contextId: existingRoom.RoomId,
                    agentProfiles: agentProfiles,
                    groupDisplayName: existingRoom.ChatGroupName!);
            }
            else
            {
                // For person chats, use the person overload
                agentId = await _aiService.CreateAgentAsync(
                    contextId: existingRoom.RoomId,
                    agentProfiles: agentProfiles,
                    userDisplayName: existingRoom.ChatPersonName!,
                    userEmail: existingRoom.ChatPersonEmail!);
            }

            // Database operation to save the agent ID
            existingRoom.AgentId = agentId;
            var updatedChatRoom = await _chatRoomService.UpdateAsync(existingRoom.RoomId, existingRoom);

            if (updatedChatRoom == null)
            {
                throw new UnprocessableEntityException("ChatRoom", $"ChatRoom with RoomId '{existingRoom.RoomId}' not found during agent creation.");
            }

            _logger.LogDebug("Agent {agentId} created successfully for ChatRoom with RoomId {roomId}", agentId, existingRoom.RoomId);

            return updatedChatRoom;
        }


        private async Task<IEnumerable<AgentProfile>> LoadAgentProfiles(IEnumerable<string>? profileNames)
        {
            if (profileNames == null || !profileNames.Any())
            {
                throw new ArgumentException("Profile names cannot be null or empty.", nameof(profileNames));
            }

            var agentProfiles = new List<AgentProfile>();

            foreach (var profileName in profileNames)
            {
                var agentProfile = await _agentProfileService.GetByNameAsync(profileName);
                if (agentProfile == null)
                {
                    throw new InvalidOperationException($"Agent profile '{profileName}' not found.");
                }
                agentProfiles.Add(agentProfile);
            }

            return agentProfiles;
        }

        #endregion

        #region validation
        private async Task ValidateProfilesExistAsync(IEnumerable<string> profileNames)
        {
            foreach (var profileName in profileNames)
            {
                var profile = await _agentProfileService.GetByNameAsync(profileName);
                if (profile == null)
                {
                    var message = $"AgentProfile with name '{profileName}' does not exist. Please create the profile first or use an existing profile name.";
                    throw new UnprocessableEntityException("ChatRoom", message);
                }
            }
        }

        private void ValidateAgentNotAlreadyCreated(ChatRoom existingRoom, string roomId)
        {
            if (!string.IsNullOrWhiteSpace(existingRoom.AgentId))
            {
                var message = $"Agent is already created for ChatRoom with RoomId '{roomId}'. Current AgentId: '{existingRoom.AgentId}'";
                throw new ConflictException("ChatRoom", message);
            }
        }

        private void ValidateProfilesAssignedForAgentCreation(ChatRoom existingRoom, string roomId)
        {
            if (existingRoom.AgentProfiles == null || !existingRoom.AgentProfiles.Any())
            {
                var message = $"Cannot create agent for ChatRoom with RoomId '{roomId}' because no AgentProfiles are assigned. Please assign profiles first using the assign-profiles endpoint.";
                throw new UnprocessableEntityException("ChatRoom", message);
            }
        }
        #endregion

        public class ChatAssistantConfiguration
        {
            /// <summary>
            /// Messaggio di risposta quando l'utente non è autorizzato ad accedere al servizio
            /// </summary>
            public string UserNotAllowedResponseMessage { get; set; }

            /// <summary>
            /// Messaggio di benvenuto per il primo accesso dell'utente
            /// </summary>
            public string WelcomeResponseMessage { get; set; }

            /// <summary>
            /// Messaggio di risposta quando il bot entra in un gruppo
            /// </summary>
            public string BotJoinedGroupMessage { get; set; }
        }
    }
}
