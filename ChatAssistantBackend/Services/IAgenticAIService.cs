using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services
{
    public interface IAgenticAIService
    {
        Task<AgenticAIServiceResponse> ProcessMessage(string messageId, string agentId, string messageText, string? userEmail = null);
        Task<string> CreateAgentAsync(string contextId, IEnumerable<AgentProfile> agentProfiles, string userDisplayName, string userEmail);
        Task<string> CreateAgentAsync(string contextId, IEnumerable<AgentProfile> agentProfiles, string groupDisplayName);
        Task UpdateAgentProfile(string agentId, IEnumerable<AgentProfile> newAgentProfiles);
    }
}
