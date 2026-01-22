using Asp.Versioning;
using AutoMapper;
using ChatAssistantBackend.API.Authentication;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatAssistantBackend.API.V1.Controllers
{
    /// <summary>
    /// Controller for reading Access Control Lists (ACLs).
    /// </summary>
    [Route("api/v{apiVersion:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    public class ACLsController : ControllerBase
    {
        private readonly ILogger<ACLsController> _logger;
        private readonly IMapper _mapper;
        private readonly IAclService _aclService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ACLsController"/> class.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="aclService"></param>
        /// <param name="mapper"></param>
        public ACLsController(ILogger<ACLsController> logger,
            IAclService aclService,
            IMapper mapper)
        {
            _logger = logger;
            _aclService = aclService;
            _mapper = mapper;
        }


        /// <summary>
        /// Retrieves the Access Control List (ACL) for the specified user.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized with the policy defined by <see
        /// cref="AuthorizationPolicyNames.JwtPolicy"/>.</remarks>
        /// <param name="userEmail">The email address of the user whose ACL is being retrieved. This parameter cannot be null, empty, or
        /// whitespace.</param>
        /// <returns>An <see cref="ActionResult{AclDTO}"/> containing the ACL details for the specified user if found.  Returns
        /// <see cref="BadRequestResult"/> if the <paramref name="userEmail"/> is invalid,  <see cref="NotFoundResult"/>
        /// if the user is not found in the ACL collection, or  <see cref="StatusCodeResult"/> with a status code of 500
        /// if an unexpected error occurs.</returns>
        [HttpGet("{userEmail}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<AclDTO>> GetACL(string userEmail)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userEmail))
                {
                    _logger.LogWarning("GetACL called with empty or null userEmail");
                    return BadRequest("userEmail is required");
                }

                var acl = await _aclService.GetAclAsync(userEmail);

                if (acl == null)
                {
                    _logger.LogInformation("ACL not found for user {userEmail}", userEmail);
                    return NotFound($"User {userEmail} not found in ACL collection.");
                }

                var aclDto = _mapper.Map<AclDTO>(acl);

                _logger.LogInformation("Successfully retrieved ACL for user {userEmail}. Access: {enabled}", userEmail, acl.CanAccessChatAssistant);

                return Ok(aclDto);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error retrieving ACL for user {userEmail}. {Resource} - {ValidationReason}", userEmail, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict retrieving ACL for user {userEmail}. {Resource} - {ConflictReason}", userEmail, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity retrieving ACL for user {userEmail}. {Resource} - {Reason}", userEmail, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "ArgumentException retrieving ACL for user {userEmail}: {message}", userEmail, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ACL for user {userEmail}", userEmail);
                return StatusCode(500, "An error occurred while retrieving the ACL");
            }
        }


        /// <summary>
        /// Retrieves detailed Access Control List (ACL) data for the specified agent.
        /// </summary>
        /// <remarks>This method requires the caller to be authorized using the <see
        /// cref="AuthorizationPolicyNames.ApiKeyOrJwtPolicy"/> policy.</remarks>
        /// <param name="agentId">The unique identifier of the agent whose ACL data is to be retrieved. Cannot be null, empty, or whitespace.</param>
        /// <returns>An <see cref="ActionResult{T}"/> containing an <see cref="AclDataDetailDTO"/> object with the ACL details
        /// for the specified agent. Returns <see cref="BadRequestObjectResult"/> if the <paramref name="agentId"/> is
        /// invalid. Returns <see cref="NotFoundObjectResult"/> if no ACL data is found for the specified agent. Returns
        /// <see cref="StatusCodeResult"/> with status code 500 if an unexpected error occurs.</returns>
        [HttpGet("{agentId}/data-detail")]
        [Authorize(Policy = AuthorizationPolicyNames.ApiKeyOrJwtPolicy)]
        public async Task<ActionResult<AclDataDetailDTO>> GetACLDataDetail(string agentId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(agentId))
                {
                    _logger.LogWarning("GetACLDataDetail called with empty or null agentId");
                    return BadRequest("agentId is required");
                }

                var aclDataDetail = await _aclService.GetAclDataDetailByAgentId(agentId);

                if (aclDataDetail == null)
                {
                    _logger.LogInformation("GetACLDataDetail: ACL not found for agent {agentId}", agentId);
                    return NotFound($"Agent {agentId} not found in ACL collection.");
                }

                _logger.LogInformation("GetACLDataDetail: Successfully retrieved ACL for agent {agentId}.", agentId);

                return Ok(aclDataDetail);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error retrieving ACL for agent {agentId}. {Resource} - {ValidationReason}", agentId, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict retrieving ACL for agent {agentId}. {Resource} - {ConflictReason}", agentId, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity retrieving ACL for agent {agentId}. {Resource} - {Reason}", agentId, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "ArgumentException retrieving ACL for agent {agentId}: {message}", agentId, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetACLDataDetail: Error retrieving ACL for agent {agentId}", agentId);
                return StatusCode(500, "An error occurred while retrieving the ACL");
            }
        }
    }
}
