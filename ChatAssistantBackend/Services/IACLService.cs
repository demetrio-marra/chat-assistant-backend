using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services
{
    /// <summary>
    /// Interfaccia per i servizi di gestione delle ACL (Access Control List)
    /// </summary>
    public interface IAclService
    {
        Task<AclModel?> GetAclAsync(string userEmail);

        /// <summary>
        /// Retrieves the Access Control List (ACL) details associated with the specified agent ID.
        /// </summary>
        /// <param name="agentId">The unique identifier of the agent whose ACL details are to be retrieved. Cannot be null or empty.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the ACL details,  or
        /// <see langword="null"/> if no details are found for the specified agent ID.</returns>
        Task<AclDataDetail?> GetAclDataDetailByAgentId(string agentId);
    }
}
