namespace ChatAssistantBackend.API.V1.DTOs
{
    /// <summary>
    /// Payload response evento Chat Created
    /// </summary>
    public class ChatCreatedResponseDTO
    {
        /// <summary>
        /// Indica se la richiesta è andata a buon fine
        /// </summary>
        /// <example>true</example>
        public bool IsSuccessfull { get; set; }

        /// <summary>
        /// Messaggio di errore o contenuto risposta
        /// </summary>
        /// <example>Benvenuto Consulente uno</example>
        public string ResponseText { get; set; }
    }
}
