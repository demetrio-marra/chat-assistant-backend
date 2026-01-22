using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Application.Repositories
{
    public interface IChatRoomRepository
    {
        Task<ChatRoom?> FindByRoomIdAsync(string roomId);
        Task<IEnumerable<ChatRoom>> FindAllAsync();
        Task<IEnumerable<ChatRoom>> FindByChatGroupNameAsync(string chatGroupName);
        Task<IEnumerable<ChatRoom>> FindByChatPersonEmailAsync(string chatPersonEmail);
        Task<IEnumerable<ChatRoom>> FindByAgentIdAsync(string agentId);
        Task<ChatRoom> InsertAsync(ChatRoom chatRoom);
        Task<ChatRoom?> UpdateEntityAsync(string roomId, ChatRoom chatRoom);
        Task<bool> DeleteByRoomIdAsync(string roomId);
        Task<bool> ExistsByRoomIdAsync(string roomId);
    }
}