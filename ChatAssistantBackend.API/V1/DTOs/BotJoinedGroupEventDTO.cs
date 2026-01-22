using System.ComponentModel.DataAnnotations;

namespace ChatAssistantBackend.API.V1.DTOs
{
    /// <summary>
    /// DTO per l'invio dell'evento di creazione di una chat o di inserimento in un gruppo
    /// </summary>
    public class BotJoinedGroupEventDTO
    {
        /// <summary>
        /// ID dell'utente che invia il messaggio
        /// </summary>
        /// <example>12313</example>
        [Required(ErrorMessage = "UserId is required.")]
        public string UserId { get; set; }

        /// <summary>
        /// Username dell'utente che invia il messaggio
        /// </summary>
        /// <example>consulente1@email.it</example>
        [Required(ErrorMessage = "UserEmail is required.")]
        public string UserEmail { get; set; }

        /// <summary>
        /// Nome visualizzato dell'utente che invia il messaggio
        /// </summary>
        /// <example>Consulente uno</example>
        [Required(ErrorMessage = "UserDisplayName is required.")]
        public string UserDisplayName { get; set; }

        /// <summary>
        /// ID della chat (o del gruppo) in cui il messaggio viene inviato
        /// </summary>
        /// <example>consulente1-room</example>
        [Required(ErrorMessage = "RoomId is required.")]
        public string RoomId { get; set; }

        /// <summary>
        /// Nome del gruppo
        /// </summary>
        /// <example>Team Consulenti</example>
        [Required(ErrorMessage = "GroupName is required.")]
        public string GroupName { get; set; }

        /// <summary>
        /// Nome visualizzato del bot che risponde nella chat
        /// </summary>
        /// <example>Chat Assistant</example>
        [Required(ErrorMessage = "BotDisplayName is required.")]
        public string BotDisplayName { get; set; }
    }
}
