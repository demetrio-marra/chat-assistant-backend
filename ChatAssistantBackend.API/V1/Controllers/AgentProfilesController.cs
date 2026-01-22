using Asp.Versioning;
using AutoMapper;
using ChatAssistantBackend.API.Authentication;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatAssistantBackend.API.V1.Controllers
{
    [Route("api/v{apiVersion:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    public class AgentProfilesController : ControllerBase
    {
        private readonly IAgentProfilesService _agentProfileService;
        private readonly IMapper _mapper;
        private readonly ILogger<AgentProfilesController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentProfilesController"/> class.
        /// </summary>
        /// <param name="agentProfileService">The service used to manage agent profiles. This parameter cannot be <see langword="null"/>.</param>
        /// <param name="mapper">The mapper used for transforming data between models and DTOs. This parameter cannot be <see
        /// langword="null"/>.</param>
        /// <param name="logger">The logger instance used for logging operations within the controller. This parameter cannot be <see
        /// langword="null"/>.</param>
        public AgentProfilesController(
            IAgentProfilesService agentProfileService,
            IMapper mapper,
            ILogger<AgentProfilesController> logger)
        {
            _agentProfileService = agentProfileService;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all agent profiles
        /// </summary>
        /// <returns>List of agent profiles</returns>
        [HttpGet]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<IEnumerable<AgentProfileDTO>>> GetAll()
        {
            try
            {
                var agentProfiles = await _agentProfileService.GetAllAsync();
                var agentProfileDTOs = agentProfiles.Select(ap => _mapper.Map<AgentProfileDTO>(ap));

                _logger.LogInformation("Successfully retrieved {count} agent profiles", agentProfileDTOs.Count());

                return Ok(agentProfileDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all agent profiles");
                return StatusCode(500, "An error occurred while retrieving agent profiles");
            }
        }

        /// <summary>
        /// Get agent profile by ID
        /// </summary>
        /// <param name="id">Agent profile ID</param>
        /// <returns>Agent profile details</returns>
        [HttpGet("{id:guid}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<AgentProfileDTO>> GetById(Guid id)
        {
            try
            {
                var agentProfile = await _agentProfileService.GetByIdAsync(id.ToString());

                if (agentProfile == null)
                {
                    return NotFound($"Agent profile with ID {id} not found");
                }

                var agentProfileDTO = _mapper.Map<AgentProfileDTO>(agentProfile);

                _logger.LogInformation("Successfully retrieved agent profile with ID: {id}", id);

                return Ok(agentProfileDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting agent profile by ID: {id}", id);
                return StatusCode(500, "An error occurred while retrieving the agent profile");
            }
        }

        /// <summary>
        /// Create a new agent profile
        /// </summary>
        /// <param name="request">Agent profile creation request</param>
        /// <returns>Created agent profile</returns>
        [HttpPost]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<AgentProfileDTO>> Create([FromBody] CreateAgentProfileRequest request)
        {
            try
            {
                var agentProfile = _mapper.Map<AgentProfile>(request);
                var createdAgentProfile = await _agentProfileService.CreateAsync(agentProfile);
                var agentProfileDTO = _mapper.Map<AgentProfileDTO>(createdAgentProfile);

                _logger.LogInformation("Successfully created agent profile with ID: {id}, Name: {name}", agentProfileDTO.Id, agentProfileDTO.Name);

                return CreatedAtAction(nameof(GetById), new { id = agentProfileDTO.Id }, agentProfileDTO);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating agent profile with Name: {name}. {Resource} - {ValidationReason}", request.Name, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict creating agent profile with Name: {name}. {Resource} - {ConflictReason}", request.Name, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity creating agent profile with Name: {name}. {Resource} - {Reason}", request.Name, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating agent profile with Name: {name}", request.Name);
                return StatusCode(500, "An error occurred while creating the agent profile");
            }
        }

        /// <summary>
        /// Update an existing agent profile
        /// </summary>
        /// <param name="id">Agent profile ID</param>
        /// <param name="request">Agent profile update request</param>
        /// <returns>Updated agent profile</returns>
        [HttpPut("{id:guid}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult<AgentProfileDTO>> Update(Guid id, [FromBody] UpdateAgentProfileRequest request)
        {
            try
            {
                var agentProfile = _mapper.Map<AgentProfile>(request);
                var updatedAgentProfile = await _agentProfileService.UpdateAsync(id.ToString(), agentProfile);

                if (updatedAgentProfile == null)
                {
                    return NotFound($"Agent profile with ID {id} not found");
                }

                var agentProfileDTO = _mapper.Map<AgentProfileDTO>(updatedAgentProfile);

                _logger.LogInformation("Successfully updated agent profile with ID: {id}, Name: {name}", id, agentProfileDTO.Name);

                return Ok(agentProfileDTO);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating agent profile with ID: {id}. {Resource} - {ValidationReason}", id, ex.Resource, ex.ValidationReason);
                return BadRequest(new { message = ex.ValidationReason, resource = ex.Resource });
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict updating agent profile with ID: {id}. {Resource} - {ConflictReason}", id, ex.Resource, ex.ConflictReason);
                return Conflict(new { message = ex.ConflictReason, resource = ex.Resource });
            }
            catch (UnprocessableEntityException ex)
            {
                _logger.LogWarning(ex, "Unprocessable entity updating agent profile with ID: {id}. {Resource} - {Reason}", id, ex.Resource, ex.Reason);
                return UnprocessableEntity(new { message = ex.Reason, resource = ex.Resource });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating agent profile with ID: {id}", id);
                return StatusCode(500, "An error occurred while updating the agent profile");
            }
        }

        /// <summary>
        /// Delete an agent profile
        /// </summary>
        /// <param name="id">Agent profile ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id:guid}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                var deleted = await _agentProfileService.DeleteAsync(id.ToString());

                if (!deleted)
                {
                    return NotFound($"Agent profile with ID {id} not found");
                }

                _logger.LogInformation("Successfully deleted agent profile with ID: {id}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting agent profile with ID: {id}", id);
                return StatusCode(500, "An error occurred while deleting the agent profile");
            }
        }

        /// <summary>
        /// Check if an agent profile exists
        /// </summary>
        /// <param name="id">Agent profile ID</param>
        /// <returns>Existence status</returns>
        [HttpHead("{id:guid}")]
        [Authorize(Policy = AuthorizationPolicyNames.JwtPolicy)]
        public async Task<ActionResult> Exists(Guid id)
        {
            try
            {
                var exists = await _agentProfileService.ExistsAsync(id.ToString());

                _logger.LogInformation("Agent profile existence check for ID {id}: {exists}", id, exists);

                return exists ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if agent profile exists with ID: {id}", id);
                return StatusCode(500, "An error occurred while checking agent profile existence");
            }
        }
    }
}