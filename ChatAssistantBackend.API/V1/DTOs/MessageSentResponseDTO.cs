namespace ChatAssistantBackend.API.V1.DTOs
{
    /// <summary>
    /// Payload response evento Message Sent
    /// </summary>
    public class MessageSentResponseDTO
    {
        /// <summary>
        /// Indica se la richiesta è andata a buon fine
        /// </summary>
        /// <example>true</example>
        public bool IsSuccessfull { get; set; }

        /// <summary>
        /// Messaggio di errore o contenuto risposta
        /// </summary>
        /// <example>Lo stato della coda 8182818 è "Elaborato_OK"</example>
        public string? ResponseText { get; set; }

        /// <summary>
        /// Oggetto contenente la risposta dello strumento utilizzato, se presente, alternativo a Responsetext
        /// </summary>
        public ToolResponseDTO? ResponseTool { get; set; }


        /// <summary>
        /// DTO for tool responses
        /// </summary>
        public class ToolResponseDTO
        {
            /// <summary>
            /// Nome dello strumento
            /// </summary>
            public string Name { get; set; } = string.Empty;

            /// <summary>
            /// Contenuto della response
            /// </summary>
            public string Result { get; set; } = string.Empty;

            /// <summary>
            /// Tipo di contenuto della response
            /// </summary>
            public string ResultType { get; set; } = string.Empty;
        }        
    }
}
