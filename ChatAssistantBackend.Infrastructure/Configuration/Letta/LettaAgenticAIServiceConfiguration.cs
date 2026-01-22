using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Infrastructure.Configuration.Letta
{
    public class LettaAgenticAIServiceConfiguration
    {
        public string LettaServerUrl { get; set; } = string.Empty;
        public string BearerToken { get; set; } = string.Empty;

        /// <summary>
        /// Contiene i tipi di dato restituito dai tools.
        /// </summary>

        public Dictionary<string, ChatMessageToolResultType> ToolsResultTypes { get; set; } = new();

        /// <summary>
        /// Contiene i nomi degli Stop tools
        /// </summary>
        /// <remarks>Gli stop tools sono strumenti che, una volta utilizzati, indicano la conclusione del flusso di esecuzione dell'agente AI
        /// (ad esempio, strumenti che restituiscono interi file o comunque, dati particolarmente lunghi che risulta poco conveniente
        /// gestire all'interno del Context dell'agente AI).
        /// Quando uno stop tool viene utilizzato, l'agente AI termina il suo processo decisionale e restituisce il risultato dello strumento come output finale.
        /// La mappatura tra il nome dello strumento e il tipo di risultato consente di gestire correttamente i diversi formati di output generati dagli stop tools.
        /// </remarks>
        public string[] StopToolNames { get; set; } = Array.Empty<string>();
    }
}