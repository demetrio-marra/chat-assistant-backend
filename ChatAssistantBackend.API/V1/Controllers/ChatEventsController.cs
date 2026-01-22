using Asp.Versioning;
using AutoMapper;
using ChatAssistantBackend.API.Authentication;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Application.Exceptions;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Notifications;
using ChatAssistantBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatAssistantBackend.API.V1.Controllers
{
    /// <summary>
    /// Controller for handling chat events.
    /// </summary>
    [Route("api/v{apiVersion:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    public class ChatEventsController : ControllerBase
    {
        private readonly ILogger<ChatEventsController> _logger;
        private readonly IChatAssistantService _ChatAssistantService;
        private readonly IMapper _mapper;


        /// <summary>
        /// Initializes a new instance of the <see cref="ChatEventsController"/> class.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="ChatAssistantService"></param>
        /// <param name="mapper"></param>
        public ChatEventsController(ILogger<ChatEventsController> logger,
            IChatAssistantService ChatAssistantService,
            IMapper mapper)
        {
            _logger = logger;
            _ChatAssistantService = ChatAssistantService;
            _mapper = mapper;
        }


        /// <summary>
        /// Handles the new ChatCreated event.
        /// </summary>
        /// <param name="chatEvent"></param>
        /// <returns></returns>
        [HttpPost("ChatCreated")]
        [Authorize(Policy = AuthorizationPolicyNames.ApiKeyOrJwtPolicy)]
        public async Task<ChatCreatedResponseDTO> ChatCreated([FromBody] ChatCreatedEventDTO chatEvent)
        {
            _logger.LogInformation("Chat created event received: {@ChatEvent}", chatEvent);

            try
            {
                var notification = _mapper.Map<ChatCreatedNotification>(chatEvent);

                var chatCreatedResponseMessage = await _ChatAssistantService.ChatCreatedAsync(notification);

                var ret = new ChatCreatedResponseDTO
                {
                    IsSuccessfull = true,
                    ResponseText = chatCreatedResponseMessage
                };

                _logger.LogDebug("Chat created event is returning: {@Response}", ret);

                return ret;
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error processing chat created event: {Resource} - {ValidationReason}", ex.Resource, ex.ValidationReason);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Validation error: {ex.ValidationReason}"
                };
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict processing chat created event: {Resource} - {ConflictReason}", ex.Resource, ex.ConflictReason);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Conflict: {ex.ConflictReason}"
                };
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity processing chat created event: {Resource} - {Reason}", ex.Resource, ex.Reason);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Cannot process request: {ex.Reason}"
                };
            }
            catch (AclException ex)
            {
                _logger.LogWarning(ex, "ACL error processing chat created event: {Message}", ex.Message);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = true,   // l'utente deve vedere questo messaggio
                    ResponseText = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat created event: {Message}", ex.Message);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = "An error occurred while processing the chat created event"
                };
            }
        }


        /// <summary>
        /// Handles the MessageSent event.
        /// </summary>
        /// <param name="chatEvent"></param>
        /// <returns></returns>
        [HttpPost("MessageSent")]
        [Authorize(Policy = AuthorizationPolicyNames.ApiKeyOrJwtPolicy)]
        public async Task<MessageSentResponseDTO> MessageSent([FromBody] MessageSentEventDTO chatEvent)
        {
            _logger.LogInformation("Message sent event received: {@ChatEvent}", chatEvent);

            try
            {
                var messageData = _mapper.Map<ChatMessageNotification>(chatEvent);

                var chatCreatedResponseMessage = await _ChatAssistantService.MessageSentAsync(messageData);

                var ret = _mapper.Map<MessageSentResponseDTO>(chatCreatedResponseMessage);

                _logger.LogDebug("Message sent event is returning: {@Response}", ret);

                return ret;
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error processing message sent event: {Resource} - {ValidationReason}", ex.Resource, ex.ValidationReason);
                return new MessageSentResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Validation error: {ex.ValidationReason}"
                };
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict processing message sent event: {Resource} - {ConflictReason}", ex.Resource, ex.ConflictReason);
                return new MessageSentResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Conflict: {ex.ConflictReason}"
                };
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity processing message sent event: {Resource} - {Reason}", ex.Resource, ex.Reason);
                return new MessageSentResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Cannot process message: {ex.Reason}"
                };
            }
            catch (AclException ex)
            {
                _logger.LogWarning(ex, "ACL error processing message sent event: {Message}", ex.Message);
                return new MessageSentResponseDTO
                {
                    IsSuccessfull = true,   // l'utente deve vedere questo messaggio
                    ResponseText = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message sent event: {Message}", ex.Message);

                return new MessageSentResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = "An error occurred while processing the message sent event"
                };
            }
        }


        /// <summary>
        /// Handles the BotJoinedGroup event.
        /// </summary>
        /// <param name="chatEvent"></param>
        /// <returns></returns>
        [HttpPost("BotJoinedGroup")]
        [Authorize(Policy = AuthorizationPolicyNames.ApiKeyOrJwtPolicy)]
        public async Task<ChatCreatedResponseDTO> BotJoinedGroup([FromBody] BotJoinedGroupEventDTO chatEvent)
        {
            _logger.LogInformation("Bot joined group event received: {@ChatEvent}", chatEvent);

            try
            {
                var notification = _mapper.Map<BotJoinedGroupNotification>(chatEvent);

                var chatCreatedResponseMessage = await _ChatAssistantService.BotJoinedGroupAsync(notification);

                var ret = new ChatCreatedResponseDTO
                {
                    IsSuccessfull = true,
                    ResponseText = chatCreatedResponseMessage
                };

                _logger.LogDebug("Bot joined group event is returning: {@Response}", ret);

                return ret;
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error processing bot joined group event: {Resource} - {ValidationReason}", ex.Resource, ex.ValidationReason);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Validation error: {ex.ValidationReason}"
                };
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict processing bot joined group event: {Resource} - {ConflictReason}", ex.Resource, ex.ConflictReason);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Conflict: {ex.ConflictReason}"
                };
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity processing bot joined group event: {Resource} - {Reason}", ex.Resource, ex.Reason);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = $"Cannot process request: {ex.Reason}"
                };
            }
            catch (AclException ex)
            {
                _logger.LogWarning(ex, "ACL error processing bot joined group event: {Message}", ex.Message);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = true,   // l'utente deve vedere questo messaggio
                    ResponseText = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing bot joined group event: {Message}", ex.Message);
                return new ChatCreatedResponseDTO
                {
                    IsSuccessfull = false,
                    ResponseText = "An error occurred while processing the bot joined group event"
                };
            }
        }
    }
}
