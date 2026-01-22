using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services
{
    public interface IAgentProfilesService
    {
        Task<AgentProfile?> GetByIdAsync(string id);
        Task<AgentProfile?> GetByNameAsync(string name);
        Task<IEnumerable<AgentProfile>> GetAllAsync();
        Task<AgentProfile> CreateAsync(AgentProfile agentProfile);
        Task<AgentProfile?> UpdateAsync(string id, AgentProfile agentProfile);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}
