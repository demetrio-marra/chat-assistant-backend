using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services
{
    /// <summary>
    /// Merges multiple profiles into a single profile to be used during agent creation.
    /// </summary>
    public interface IAgentProfileMergeStrategy
    {
        /// <summary>
        /// Merges multiple profiles into a single profile.
        /// </summary>
        /// <param name="profiles">The profiles to merge.</param>
        /// <returns>The merged profile.</returns>
        AgentProfile MergeProfiles(IEnumerable<AgentProfile> profiles);
    }
}
