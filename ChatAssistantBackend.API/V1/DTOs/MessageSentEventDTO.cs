using System.ComponentModel.DataAnnotations;

namespace ChatAssistantBackend.API.V1.DTOs
{
    /// <summary>
    /// DTO per l'invio di un messaggio all'API AI
    /// </summary>
    public class MessageSentEventDTO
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
        /// Testo del messaggio da inviare all'API AI
        /// </summary>
        /// <example>Indicami lo stato della coda MyPlatform 817237313</example>
        [Required(ErrorMessage = "MessageText is required.")]
        public string MessageText { get; set; }

        /// <summary>
        /// ID del messaggio, utilizzato per tracciare la richiesta
        /// </summary>
        /// <example>message-id-1</example>
        [Required(ErrorMessage = "MessageId is required.")]
        public string MessageId { get; set; }

        /// <summary>
        /// Indica se il messaggio è stato inviato in un gruppo chat
        /// </summary>
        [Required(ErrorMessage = "IsChatGroup is required.")]
        public bool IsChatGroup { get; set; } = false;
    }
}
