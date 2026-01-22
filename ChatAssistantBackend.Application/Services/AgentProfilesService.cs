using ChatAssistantBackend.Application.Exceptions;
using ChatAssistantBackend.Application.Repositories;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Services;
using Microsoft.Extensions.Logging;

namespace ChatAssistantBackend.Application.Services
{
    public class AgentProfilesService : IAgentProfilesService
    {
        private readonly ILogger<AgentProfilesService> _logger;
        private readonly IAgentProfilesRepository _repository;

        public AgentProfilesService(
            ILogger<AgentProfilesService> logger,
            IAgentProfilesRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        private void ValidateAgentProfile(AgentProfile agentProfile)
        {
            if (string.IsNullOrWhiteSpace(agentProfile.Name))
            {
                throw new ValidationException("AgentProfile", "Name is required");
            }

            if (string.IsNullOrWhiteSpace(agentProfile.ModelName))
            {
                throw new ValidationException("AgentProfile", "ModelName is required");
            }

            if (agentProfile.ModelMaximumContextSize <= 0)
            {
                throw new ValidationException("AgentProfile", "ModelMaximumContextSize must be greater than 0");
            }
        }

        public async Task<AgentProfile?> GetByIdAsync(string id)
        {
            var agentProfile = await _repository.GetByIdAsync(id);

            if (agentProfile == null)
            {
                _logger.LogInformation("AgentProfile with ID {id} not found", id);
                return null;
            }

            _logger.LogInformation("AgentProfile with ID {id} retrieved successfully", id);
            return agentProfile;
        }

        public async Task<AgentProfile?> GetByNameAsync(string name)
        {
            var agentProfile = await _repository.GetByNameAsync(name);

            if (agentProfile == null)
            {
                _logger.LogInformation("AgentProfile with Name {name} not found", name);
                return null;
            }

            _logger.LogInformation("AgentProfile with Name {name} retrieved successfully", name);
            return agentProfile;
        }

        public async Task<IEnumerable<AgentProfile>> GetAllAsync()
        {
            var agentProfiles = await _repository.GetAllAsync();
            _logger.LogInformation("Retrieved {count} AgentProfiles", agentProfiles.Count());
            return agentProfiles;
        }

        public async Task<AgentProfile> CreateAsync(AgentProfile agentProfile)
        {
            // Business logic validation
            ValidateAgentProfile(agentProfile);

            // Check for duplicate name
            var existingProfile = await _repository.GetByNameAsync(agentProfile.Name);
            if (existingProfile != null)
            {
                throw new ConflictException("AgentProfile", $"AgentProfile with Name '{agentProfile.Name}' already exists");
            }

            // Database operation
            try
            {
                var createdAgentProfile = await _repository.CreateAsync(agentProfile);
                _logger.LogInformation("AgentProfile created successfully with ID: {id}, Name: {name}", createdAgentProfile.Id, createdAgentProfile.Name);
                return createdAgentProfile;
            }
            catch (DuplicateKeyRepositoryException ex)
            {
                var message = $"AgentProfile with ID '{agentProfile.Id}' already exists";
                throw new ConflictException("AgentProfile", message, ex);
            }
        }

        public async Task<AgentProfile?> UpdateAsync(string id, AgentProfile agentProfile)
        {
            // Business logic validation
            ValidateAgentProfile(agentProfile);

            // Check if profile exists
            var existingProfile = await _repository.GetByIdAsync(id);
            if (existingProfile == null)
            {
                _logger.LogInformation("AgentProfile with ID {id} not found for update", id);
                return null;
            }

            // Check for duplicate name (excluding current profile)
            var profileWithSameName = await _repository.GetByNameAsync(agentProfile.Name);
            if (profileWithSameName != null && profileWithSameName.Id != id)
            {
                throw new ConflictException("AgentProfile", $"AgentProfile with Name '{agentProfile.Name}' already exists");
            }

            // Database operation
            var updatedAgentProfile = await _repository.UpdateAsync(id, agentProfile);

            if (updatedAgentProfile == null)
            {
                _logger.LogInformation("AgentProfile with ID {id} not found for update", id);
                return null;
            }

            _logger.LogInformation("AgentProfile with ID {id} updated successfully", id);
            return updatedAgentProfile;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            // Database operation
            var deleted = await _repository.DeleteAsync(id);

            if (deleted)
            {
                _logger.LogInformation("AgentProfile with ID {id} deleted successfully", id);
            }
            else
            {
                _logger.LogInformation("AgentProfile with ID {id} not found for deletion", id);
            }

            return deleted;
        }

        public async Task<bool> ExistsAsync(string id)
        {
            // Database operation
            var exists = await _repository.ExistsAsync(id);

            _logger.LogInformation("AgentProfile with ID {id} exists: {exists}", id, exists);
            return exists;
        }
    }
}
