using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services
{
    public interface IChatRoomService
    {
        Task<ChatRoom?> GetByRoomIdAsync(string roomId);
        Task<IEnumerable<ChatRoom>> GetAllAsync();
        Task<IEnumerable<ChatRoom>> GetByChatGroupNameAsync(string chatGroupName);
        Task<IEnumerable<ChatRoom>> GetByChatPersonEmailAsync(string chatPersonEmail);
        Task<IEnumerable<ChatRoom>> GetByAgentIdAsync(string agentId);
        Task<ChatRoom> CreateAsync(ChatRoom chatRoom);
        Task<ChatRoom?> UpdateAsync(string roomId, ChatRoom chatRoom);
        Task<bool> DeleteAsync(string roomId);
        Task<bool> ExistsAsync(string roomId);
    }
}