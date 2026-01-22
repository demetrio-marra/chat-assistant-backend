using ChatAssistantBackend.Models;
using ChatAssistantBackend.Notifications;

namespace ChatAssistantBackend.Services
{
    /// <summary>
    /// Interfaccia per il servizio ChatAssistant
    /// </summary>
    public interface IChatAssistantService
    {
        /// <summary>
        /// Si verifica quando un nuovo utente apre per la prima volta la chat con il bot
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        Task<string> ChatCreatedAsync(ChatCreatedNotification notification);


        /// <summary>
        /// Invio di messaggi
        /// </summary>
        /// <param name="incomingMessage"></param>
        /// <returns></returns>
        Task<ChatMessageResponse> MessageSentAsync(ChatMessageNotification incomingMessage);


        /// <summary>
        /// Si verifica quando il bot viene aggiunto a un gruppo
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        Task<string> BotJoinedGroupAsync(BotJoinedGroupNotification notification);


        /// <summary>
        /// Assegna multipli profili a una chat esistente
        /// </summary>
        /// <param name="roomId"></param>
        /// <param name="profileNames"></param>
        /// <returns></returns>
        Task<ChatRoom> AssignProfilesAsync(string roomId, IEnumerable<string> profileNames);


        /// <summary>
        /// Assegna i profili a una chat esistente basandosi sui profili ottenuti dal servizio ACL
        /// </summary>
        /// <param name="roomId"></param>
        /// <returns></returns>
        Task<ChatRoom> AssignProfilesByAclAsync(string roomId);


        /// <summary>
        /// Crea un agente per la chat specificata
        /// </summary>
        /// <param name="roomId"></param>
        /// <returns></returns>
        Task<ChatRoom> CreateAgentAsync(string roomId);
    }
}
