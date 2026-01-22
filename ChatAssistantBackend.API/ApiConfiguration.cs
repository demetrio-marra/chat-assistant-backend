namespace ChatAssistantBackend.API
{
    /// <summary>
    /// Configurazione per l'api
    /// </summary>
    public class ApiConfiguration
    {
        public const string SectionName = "ChatAssistant";

        /// <summary>
        /// Messaggio di risposta quando l'utente non è autorizzato ad accedere al servizio
        /// </summary>
        public string UserNotAllowedResponseMessage { get; set; }

        /// <summary>
        /// Messaggio di benvenuto per il primo accesso dell'utente
        /// </summary>
        public string WelcomeResponseMessage { get; set; }

        /// <summary>
        /// URL di base del servizio di intelligenza artificiale
        /// </summary>
        public string AIServiceBaseUrl { get; set; }

        /// <summary>
        /// Timeout in millisecondi
        /// </summary>
        public int? AIServiceRequestTimeout { get; set; }

        /// <summary>
        /// Messaggio di risposta quando il bot entra in un gruppo
        /// </summary>
        public string BotJoinedGroupMessage { get; set; }

        /// <summary>
        /// Versione del servizio
        /// </summary>
        public string ApiReleaseNumber { get; set; }
    }
}
