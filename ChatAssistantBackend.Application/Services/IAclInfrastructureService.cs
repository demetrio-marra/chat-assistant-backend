using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Application.Services
{
    public interface IAclInfrastructureService
    {
        Task<AclModel?> GetAclAsync(string userEmail);
    }
}
