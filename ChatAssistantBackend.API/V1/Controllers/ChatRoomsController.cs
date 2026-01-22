using Asp.Versioning;
using AutoMapper;
using ChatAssistantBackend.API.Authentication;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Application.Exceptions;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatAssistantBackend.API.V1.Controllers
{
    /// <summary>
    /// Chat Rooms API Controller
    /// </summary>
    [Route("api/v{apiVersion:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    public class ChatRoomsController : ControllerBase
    {
        private readonly IChatRoomService _chatRoomService;
        private readonly IMapper _mapper;
        private readonly ILogger<ChatRoomsController> _logger;
        private readonly IChatAssistantService _ChatAssistantService;

        /// <summary>
        /// Chat Rooms Controller Constructor
        /// </summary>
        /// <param name="chatRoomService"></param>
        /// <param name="mapper"></param>
        /// <param name="logger"></param>
        /// <param name="ChatAssistantService"></param>
        public ChatRoomsController(
            IChatRoomService chatRoomService,
            IMapper mapper,
            ILogger<ChatRoomsController> logger,
            IChatAssistantService ChatAssistantService)
        {
            _chatRoomService = chatRoomService;
            _mapper = mapper;
            _logger = logger;
            _ChatAssistantService = ChatAssistantService;
        }

        /// <summary>
        /// Get all chat rooms
        /// </summary>
        /// <returns>List of chat rooms</returns>
        [HttpGet]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<IEnumerable<ChatRoomDTO>>> GetAll()
        {
            try
            {
                var chatRooms = await _chatRoomService.GetAllAsync();
                var chatRoomDTOs = chatRooms.Select(cr => _mapper.Map<ChatRoomDTO>(cr));

                _logger.LogInformation("Successfully retrieved {count} chat rooms", chatRoomDTOs.Count());

                return Ok(chatRoomDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all chat rooms");
                return StatusCode(500, "An error occurred while retrieving chat rooms");
            }
        }

        /// <summary>
        /// Get chat room by RoomId
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <returns>Chat room details</returns>
        [HttpGet("{roomId}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<ChatRoomDTO>> GetByRoomId(string roomId)
        {
            try
            {
                var chatRoom = await _chatRoomService.GetByRoomIdAsync(roomId);

                if (chatRoom == null)
                {
                    return NotFound($"Chat room with RoomId {roomId} not found");
                }

                var chatRoomDTO = _mapper.Map<ChatRoomDTO>(chatRoom);

                _logger.LogInformation("Successfully retrieved chat room with RoomId: {roomId}", roomId);

                return Ok(chatRoomDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chat room by RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while retrieving the chat room");
            }
        }

        /// <summary>
        /// Get chat rooms by chat group name
        /// </summary>
        /// <param name="chatGroupName">Chat group name</param>
        /// <returns>List of chat rooms</returns>
        [HttpGet("by-group/{chatGroupName}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<IEnumerable<ChatRoomDTO>>> GetByChatGroupName(string chatGroupName)
        {
            try
            {
                var chatRooms = await _chatRoomService.GetByChatGroupNameAsync(chatGroupName);
                var chatRoomDTOs = chatRooms.Select(cr => _mapper.Map<ChatRoomDTO>(cr));

                _logger.LogInformation("Successfully retrieved {count} chat rooms by ChatGroupName: {chatGroupName}", chatRoomDTOs.Count(), chatGroupName);

                return Ok(chatRoomDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chat rooms by ChatGroupName: {chatGroupName}", chatGroupName);
                return StatusCode(500, "An error occurred while retrieving chat rooms");
            }
        }

        /// <summary>
        /// Get chat rooms by chat person email
        /// </summary>
        /// <param name="chatPersonEmail">Chat person email</param>
        /// <returns>List of chat rooms</returns>
        [HttpGet("by-email/{chatPersonEmail}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<IEnumerable<ChatRoomDTO>>> GetByChatPersonEmail(string chatPersonEmail)
        {
            try
            {
                var chatRooms = await _chatRoomService.GetByChatPersonEmailAsync(chatPersonEmail);
                var chatRoomDTOs = chatRooms.Select(cr => _mapper.Map<ChatRoomDTO>(cr));

                _logger.LogInformation("Successfully retrieved {count} chat rooms by ChatPersonEmail: {chatPersonEmail}", chatRoomDTOs.Count(), chatPersonEmail);

                return Ok(chatRoomDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chat rooms by ChatPersonEmail: {chatPersonEmail}", chatPersonEmail);
                return StatusCode(500, "An error occurred while retrieving chat rooms");
            }
        }

        /// <summary>
        /// Get chat rooms by agent ID
        /// </summary>
        /// <param name="agentId">Agent ID</param>
        /// <returns>List of chat rooms</returns>
        [HttpGet("by-agent/{agentId}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<IEnumerable<ChatRoomDTO>>> GetByAgentId(string agentId)
        {
            try
            {
                var chatRooms = await _chatRoomService.GetByAgentIdAsync(agentId);
                var chatRoomDTOs = chatRooms.Select(cr => _mapper.Map<ChatRoomDTO>(cr));

                _logger.LogInformation("Successfully retrieved {count} chat rooms by AgentId: {agentId}", chatRoomDTOs.Count(), agentId);

                return Ok(chatRoomDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chat rooms by AgentId: {agentId}", agentId);
                return StatusCode(500, "An error occurred while retrieving chat rooms");
            }
        }

        /// <summary>
        /// Create a new chat room
        /// </summary>
        /// <param name="request">Chat room creation request</param>
        /// <returns>Created chat room</returns>
        [HttpPost]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<ChatRoomDTO>> Create([FromBody] CreateChatRoomRequest request)
        {
            try
            {
                var chatRoom = _mapper.Map<ChatRoom>(request);
                var createdChatRoom = await _chatRoomService.CreateAsync(chatRoom);
                var chatRoomDTO = _mapper.Map<ChatRoomDTO>(createdChatRoom);

                _logger.LogInformation("Successfully created chat room with RoomId: {roomId}", chatRoomDTO.RoomId);

                return CreatedAtAction(nameof(GetByRoomId), new { roomId = chatRoomDTO.RoomId }, chatRoomDTO);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating chat room with RoomId: {roomId}. {Resource} - {ValidationReason}", request.RoomId, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict creating chat room with RoomId: {roomId}. {Resource} - {ConflictReason}", request.RoomId, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity creating chat room with RoomId: {roomId}. {Resource} - {Reason}", request.RoomId, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating chat room with RoomId: {roomId}", request.RoomId);
                return StatusCode(500, "An error occurred while creating the chat room");
            }
        }

        /// <summary>
        /// Update an existing chat room
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <param name="request">Chat room update request</param>
        /// <returns>Updated chat room</returns>
        /// <remarks>This action updates the details of an existing chat room identified by the provided RoomId.
        /// It does not perform any operations related to assigning profiles, including validation; for that, use the AssignProfiles endpoint.
        /// </remarks>
        /// <seealso cref="AssignProfiles(string, AssignProfilesRequest)"/>
        [HttpPut("{roomId}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<ChatRoomDTO>> Update(string roomId, [FromBody] UpdateChatRoomRequest request)
        {
            try
            {
                var chatRoom = _mapper.Map<ChatRoom>(request);
                chatRoom.RoomId = roomId; // Ensure RoomId is set from the route parameter

                var updatedChatRoom = await _chatRoomService.UpdateAsync(roomId, chatRoom);

                if (updatedChatRoom == null)
                {
                    return NotFound($"Chat room with RoomId {roomId} not found");
                }

                var chatRoomDTO = _mapper.Map<ChatRoomDTO>(updatedChatRoom);

                _logger.LogInformation("Successfully updated chat room with RoomId: {roomId}", roomId);

                return Ok(chatRoomDTO);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating chat room with RoomId: {roomId}. {Resource} - {ValidationReason}", roomId, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict updating chat room with RoomId: {roomId}. {Resource} - {ConflictReason}", roomId, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity updating chat room with RoomId: {roomId}. {Resource} - {Reason}", roomId, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating chat room with RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while updating the chat room");
            }
        }

        /// <summary>
        /// Delete a chat room
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{roomId}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult> Delete(string roomId)
        {
            try
            {
                var deleted = await _chatRoomService.DeleteAsync(roomId);

                if (!deleted)
                {
                    return NotFound($"Chat room with RoomId {roomId} not found");
                }

                _logger.LogInformation("Successfully deleted chat room with RoomId: {roomId}", roomId);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting chat room with RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while deleting the chat room");
            }
        }

        /// <summary>
        /// Check if a chat room exists
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <returns>Existence status</returns>
        [HttpHead("{roomId}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult> Exists(string roomId)
        {
            try
            {
                var exists = await _chatRoomService.ExistsAsync(roomId);

                _logger.LogInformation("Chat room existence check for RoomId {roomId}: {exists}", roomId, exists);

                return exists ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if chat room exists with RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while checking chat room existence");
            }
        }

        /// <summary>
        /// Assign agent profiles to a chat room
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <param name="request">Profiles assignment request</param>
        /// <returns>Updated chat room with assigned profiles</returns>
        /// <remarks>When an Agent is already bound to a ChatRoom, it is automatically updated using latest profiles</remarks>
        [HttpPost("{roomId}/assign-profiles")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<ChatRoomDTO>> AssignProfiles(string roomId, [FromBody] AssignProfilesRequest request)
        {
            try
            {
                var updatedChatRoom = await _ChatAssistantService.AssignProfilesAsync(roomId, request.ProfileNames);

                if (updatedChatRoom == null)
                {
                    return NotFound($"Chat room with RoomId {roomId} not found");
                }

                var chatRoomDTO = _mapper.Map<ChatRoomDTO>(updatedChatRoom);

                _logger.LogInformation("Successfully assigned profiles {@profileNames} to chat room with RoomId: {roomId}", request.ProfileNames, roomId);

                return Ok(chatRoomDTO);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error assigning profiles {@profileNames} to chat room with RoomId: {roomId}. {Resource} - {ValidationReason}", request.ProfileNames, roomId, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict assigning profiles to chat room with RoomId: {roomId}. {Resource} - {ConflictReason}", roomId, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity assigning profiles {@profileNames} to chat room with RoomId: {roomId}. {Resource} - {Reason}", request.ProfileNames, roomId, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning profiles to chat room with RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while assigning the profiles");
            }
        }

        /// <summary>
        /// Assign agent profiles to a chat room based on ACL service
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <returns>Updated chat room with assigned profiles from ACL</returns>
        /// <remarks>This endpoint retrieves profiles from the ACL service and assigns them to the chat room. When an Agent is already bound to a ChatRoom, it is automatically updated using latest profiles</remarks>
        [HttpPost("{roomId}/assign-profiles-by-acl")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<ChatRoomDTO>> AssignProfilesByAcl(string roomId)
        {
            try
            {
                var updatedChatRoom = await _ChatAssistantService.AssignProfilesByAclAsync(roomId);

                if (updatedChatRoom == null)
                {
                    return NotFound($"Chat room with RoomId {roomId} not found");
                }

                var chatRoomDTO = _mapper.Map<ChatRoomDTO>(updatedChatRoom);

                _logger.LogInformation("Successfully assigned profiles from ACL to chat room with RoomId: {roomId}", roomId);

                return Ok(chatRoomDTO);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error assigning profiles by ACL to chat room with RoomId: {roomId}. {Resource} - {ValidationReason}", roomId, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict assigning profiles by ACL to chat room with RoomId: {roomId}. {Resource} - {ConflictReason}", roomId, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity assigning profiles by ACL to chat room with RoomId: {roomId}. {Resource} - {Reason}", roomId, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (AclException ex)
            {
                _logger.LogWarning(ex, "ACL error assigning profiles by ACL to chat room with RoomId: {roomId}. User: {user}", roomId, ex.User);
                return StatusCode(403, new { message = ex.Message, user = ex.User });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning profiles by ACL to chat room with RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while assigning the profiles from ACL");
            }
        }

        /// <summary>
        /// Create an agent for a chat room
        /// </summary>
        /// <param name="roomId">Chat room ID</param>
        /// <returns>Agent creation result</returns>
        [HttpPost("{roomId}/create-agent")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<CreateAgentResponse>> CreateAgent(string roomId)
        {
            try
            {
                var updatedChatRoom = await _ChatAssistantService.CreateAgentAsync(roomId);

                if (updatedChatRoom == null)
                {
                    return NotFound($"Chat room with RoomId {roomId} not found");
                }

                var response = new CreateAgentResponse
                {
                    RoomId = updatedChatRoom.RoomId,
                    AgentId = updatedChatRoom.AgentId!,
                    Message = $"Agent created successfully for room {roomId}"
                };

                _logger.LogInformation("Agent created successfully for chat room with RoomId: {roomId}", roomId);

                return Ok(response);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating agent for chat room with RoomId: {roomId}. {Resource} - {ValidationReason}", roomId, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict creating agent for chat room with RoomId: {roomId}. {Resource} - {ConflictReason}", roomId, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity creating agent for chat room with RoomId: {roomId}. {Resource} - {Reason}", roomId, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating agent for chat room with RoomId: {roomId}", roomId);
                return StatusCode(500, "An error occurred while creating the agent");
            }
        }
    }
}