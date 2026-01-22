using ChatAssistantBackend.Infrastructure.DTOs.Letta;
using System.Text;
using System.Text.Json;

namespace ChatAssistantBackend.Infrastructure.HttpClients.Letta
{
    public class LettaApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;


        public LettaApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };
        }

        public async Task<LettaMessageResponseDTO> SendMessageAsync(string agentId, string userMessage)
        {
            var request = new LettaMessageRequestDTO
            {
                Messages = new List<MessageDTO>
            {
                new MessageDTO
                {
                    Role = "user",
                    Content = userMessage
                }
            }
            };

            return await SendMessageAsync(agentId, request);
        }

        public async Task<CreateAgentResponseDTO> CreateAgentAsync(LettaAgentCreateCommand createLettaAgentCommand)
        {
            var url = $"agents/";
            var content = new StringContent(JsonSerializer.Serialize(createLettaAgentCommand, _jsonOptions), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Errore API: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CreateAgentResponseDTO>(responseContent, _jsonOptions);
        }


        public async Task<IEnumerable<LettaToolDTO>> GetAllToolsAsync()
        {
            var url = $"tools/";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Errore API: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<LettaToolDTO>>(responseContent, _jsonOptions);
        }



        public async Task<IEnumerable<AILettaAgentMemoryBlockDTO>> FindMemoryBlocksAsync(string searchLabel)
        {
            if (string.IsNullOrWhiteSpace(searchLabel))
            {
                throw new ArgumentException("Search label cannot be null or empty", nameof(searchLabel));
            }

            var url = $"blocks/?label_search={Uri.EscapeDataString(searchLabel)}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Errore API: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            var ret = JsonSerializer.Deserialize<IEnumerable<AILettaAgentMemoryBlockDTO>>(responseContent, _jsonOptions);

            return ret ?? Enumerable.Empty<AILettaAgentMemoryBlockDTO>();
        }


        public async Task<T> GetAgentByIdAsync<T>(string agentId)
        {
            var url = $"agents/{agentId}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Errore API: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseContent, _jsonOptions);
        }


        public async Task UpdateAgentAsync(LettaAgentUpdateProfileCommand updateLettaAgentCommand, string agentId)
        {
            var url = $"agents/{agentId}";
            var content = new StringContent(JsonSerializer.Serialize(updateLettaAgentCommand, _jsonOptions), Encoding.UTF8, "application/json");

            var response = await _httpClient.PatchAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Errore API: {response.StatusCode} - {errorContent}");
            }
        }



        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        #region Private Methods
        private async Task<LettaMessageResponseDTO> SendMessageAsync(string agentId, LettaMessageRequestDTO request)
        {
            if (string.IsNullOrEmpty(agentId))
                throw new ArgumentException("Agent ID non può essere vuoto", nameof(agentId));

            var url = $"agents/{agentId}/messages";

            var content = GetStringContent(request);

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Errore API: {response.StatusCode} - {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<LettaMessageResponseDTO>(responseContent, _jsonOptions);
        }

        private StringContent GetStringContent<TValue>(TValue value)
        {
            var jsonContent = JsonSerializer.Serialize(value, _jsonOptions);
            return new StringContent(jsonContent, Encoding.UTF8, "application/json");
        }


        #endregion Private Methods
    }
}
