using Microsoft.Extensions.Logging;
using System.Text.Json;
using ChatAssistantBackend.Services;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Infrastructure.HttpClients.Letta;
using ChatAssistantBackend.Infrastructure.DTOs.Letta;
using ChatAssistantBackend.Application.Exceptions;
using Microsoft.Extensions.Options;
using ChatAssistantBackend.Infrastructure.Configuration.Letta;

namespace ChatAssistantBackend.Infrastructure.Services.Letta
{
    public class LettaAgenticAIService : IAgenticAIService
    {
        private readonly ILogger<LettaAgenticAIService> _logger;
        private LettaApiClient _lettaApiClient;
        private readonly IAgentProfileMergeStrategy _profileMergeStrategy;
        private readonly Dictionary<string, ChatMessageToolResultType> _toolsResultTypes;
        private readonly HashSet<string> _stopToolNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private const string AgentTemplateFileName = "agent_template.json";
        private const string OpenAIProxyHandleTemplate = "openai-proxy/{modelName}";
        private const string ToolResponseMessageType = "tool_return_message";
        private const string ToolCallMessageType = "tool_call_message";
        private const string StopToolRuleType = "exit_loop";

        /// <summary>
        /// AI Letta service
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="lettaApiClient"></param>
        /// <param name="profileMergeStrategy"></param>
        /// <param name="configuration"></param>
        public LettaAgenticAIService(ILogger<LettaAgenticAIService> logger,
            LettaApiClient lettaApiClient,
            IAgentProfileMergeStrategy profileMergeStrategy,
            IOptions<LettaAgenticAIServiceConfiguration> configuration)
        {
            _logger = logger;
            _lettaApiClient = lettaApiClient;
            _profileMergeStrategy = profileMergeStrategy;
            _toolsResultTypes = new Dictionary<string, ChatMessageToolResultType>(
                configuration.Value.ToolsResultTypes,
                StringComparer.OrdinalIgnoreCase);

            if (configuration.Value.StopToolNames != null)
            {
                _stopToolNames = new HashSet<string>(configuration.Value.StopToolNames, StringComparer.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Process message
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="agentId"></param>
        /// <param name="messageText"></param>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public async Task<AgenticAIServiceResponse> ProcessMessage(string messageId, string agentId, string messageText, string? userEmail = null)
        {
            if (agentId == null)
            {
                throw new InvalidOperationException($"Agent Id is null.");
            }

            var chatResponse = await _lettaApiClient.SendMessageAsync(agentId, messageText);

            if (chatResponse == null)
            {
                throw new AIAgenticServiceIncorrectResponseException(agentId, messageId, "Null chat response");
            }
            if (chatResponse.Messages == null || !chatResponse.Messages.Any())
            {
                throw new AIAgenticServiceIncorrectResponseException(agentId, messageId, "Empty messages in chat response");
            }

            // we must check if last message is a tool response or a text response
            // if tool response the result is here but we must also look for the previous message for the tool name
            AgenticAIServiceResponse agenticAIServiceResponse;

            var lastMessage = chatResponse.Messages.Last();
            if (lastMessage.MessageType == ToolResponseMessageType)
            {
                var toolCallMessage = chatResponse.Messages
                    .Where(m => m.MessageType == ToolCallMessageType)
                    .LastOrDefault();

                if (toolCallMessage == null || toolCallMessage.ToolCall == null)
                {
                    throw new Exception("The AI Letta service returned a tool response without a corresponding tool call message.");
                }
                if (toolCallMessage.ToolCall.Name == null)
                {
                    throw new Exception("The AI Letta service returned a tool call message without a tool name.");
                }

                var toolName = toolCallMessage.ToolCall.Name;

                if (string.IsNullOrWhiteSpace(lastMessage.ToolReturn))
                {
                    throw new Exception("The AI Letta service returned an empty tool response.");
                }

                var toolResultType = GetToolResultType(toolName);
                if (toolResultType == null)
                {
                    throw new Exception($"The tool result type for tool '{toolName}' is not configured.");
                }

                if (!string.IsNullOrWhiteSpace(lastMessage.Status)
                    && lastMessage.Status == "error")
                {
                    throw new AIAgenticServiceIncorrectResponseException(agentId, messageId, $"MCP Stop tool returned error response. Reason: {lastMessage.ToolReturn}");
                }

                AgenticAIServiceResponse.AgenticAIToolResponse? toolResponse = new AgenticAIServiceResponse.AgenticAIToolResponse
                {
                    Name = toolName,
                    Result = lastMessage.ToolReturn,
                    ResultType = toolResultType.Value
                };

                agenticAIServiceResponse = new AgenticAIServiceResponse
                {
                    ResponseText = null,
                    ResponseTool = toolResponse,
                    OriginalMessageId = messageId
                };
            }
            else
            {
                if (string.IsNullOrWhiteSpace(lastMessage.Content))
                {
                    throw new AIAgenticServiceIncorrectResponseException(agentId, messageId, "The AI Letta service returned an empty text response.");
                }

                agenticAIServiceResponse = new AgenticAIServiceResponse
                {
                    ResponseText = lastMessage.Content,
                    ResponseTool = null,
                    OriginalMessageId = messageId
                };
            }

            _logger.LogInformation("Message processed successfully for contextId: {contextId}, messageId: {messageId}", agentId, messageId);

            return agenticAIServiceResponse;
        }


        public async Task<string> CreateAgentAsync(string contextId, IEnumerable<AgentProfile> agentProfiles, string userDisplayName, string userEmail)
        {
            if (string.IsNullOrWhiteSpace(contextId))
            {
                throw new ArgumentException("Context ID cannot be null or empty.", nameof(contextId));
            }

            if (string.IsNullOrWhiteSpace(userEmail))
            {
                throw new ArgumentException("User email cannot be null or empty.", nameof(userEmail));
            }

            if (string.IsNullOrWhiteSpace(userDisplayName))
            {
                throw new ArgumentException("User display name cannot be null or empty.", nameof(userDisplayName));
            }

            if (agentProfiles == null || !agentProfiles.Any())
            {
                throw new ArgumentException("Agent profiles cannot be null or empty.", nameof(agentProfiles));
            }

            var agentToCreate = await BuildChatAssistantAgent(contextId, agentProfiles, new List<string> { userDisplayName, userEmail, "chatPerson" });
            agentToCreate.Metadata.IsWebexContextChatGroup = false;
            agentToCreate.Metadata.UserDisplayName = userDisplayName;

            var createAgentResponseDTO = await _lettaApiClient.CreateAgentAsync(agentToCreate);

            _logger.LogInformation("Agent created successfully for person chat. ContextId: {contextId}, AgentId: {agentId}, UserEmail: {userEmail}", contextId, createAgentResponseDTO.Id, userEmail);

            return createAgentResponseDTO.Id;
        }


        public async Task<string> CreateAgentAsync(string contextId, IEnumerable<AgentProfile> agentProfiles, string groupDisplayName)
        {
            if (string.IsNullOrWhiteSpace(contextId))
            {
                throw new ArgumentException("Context ID cannot be null or empty.", nameof(contextId));
            }

            if (agentProfiles == null || !agentProfiles.Any())
            {
                throw new ArgumentException("Agent profiles cannot be null or empty.", nameof(agentProfiles));
            }

            if (string.IsNullOrWhiteSpace(groupDisplayName))
            {
                throw new ArgumentException("Group display name cannot be null or empty.", nameof(groupDisplayName));
            }

            var agentToCreate = await BuildChatAssistantAgent(contextId, agentProfiles, new List<string> { groupDisplayName, "chatGroup" });
            agentToCreate.Metadata.IsWebexContextChatGroup = true;
            agentToCreate.Metadata.UserDisplayName = groupDisplayName;

            // Create new agent using CreateAgentAsync
            var createAgentResponseDTO = await _lettaApiClient.CreateAgentAsync(agentToCreate);

            _logger.LogInformation("Agent created successfully for group chat. ContextId: {contextId}, AgentId: {agentId}, GroupDisplayName: {groupDisplayName}", contextId, createAgentResponseDTO.Id, groupDisplayName);

            return createAgentResponseDTO.Id;
        }


        public async Task UpdateAgentProfile(string agentId, IEnumerable<AgentProfile> newAgentProfiles)
        {
            if (string.IsNullOrWhiteSpace(agentId))
            {
                throw new ArgumentException("Agent ID cannot be null or empty.", nameof(agentId));
            }

            if (newAgentProfiles == null || !newAgentProfiles.Any())
            {
                throw new ArgumentException("Agent profiles cannot be null or empty.", nameof(newAgentProfiles));
            }

            var agentToUpdate = await BuildChatAssistantAgentForUpdate(newAgentProfiles, agentId);

            // Update the agent using UpdateAgentAsync
            await _lettaApiClient.UpdateAgentAsync(agentToUpdate, agentId);

            _logger.LogInformation("Agent profile updated successfully. AgentId: {agentId}, ProfileNames: {profileNames}", 
                agentId, string.Join(", ", newAgentProfiles.Select(a => a.Name)));
        }



        #region private
        private async Task<LettaAgentUpdateProfileCommand> BuildChatAssistantAgentForUpdate(IEnumerable<AgentProfile> agentProfiles, string agentId)
        {
            var mergedProfile = _profileMergeStrategy.MergeProfiles(agentProfiles);

            var agentSummary =  await _lettaApiClient.GetAgentByIdAsync<LettaAgentInfoForUpdateProfileDTO>(agentId);
            var memoryBlocksToRemove = agentSummary.Metadata.ProfileMemoryBlocksNames?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .ToList() ?? new List<string>();
            var toolsToRemove = agentSummary.Metadata.ProfileToolsNames?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .ToList() ?? new List<string>();

            var memoryBlocksToKeep = agentSummary.Blocks
                .Where(mb => !memoryBlocksToRemove.Contains(mb.BlockName, StringComparer.OrdinalIgnoreCase))
                .ToList();

            var toolsToKeep = agentSummary.Tools
                .Where(t => !toolsToRemove.Contains(t.ToolName, StringComparer.OrdinalIgnoreCase))
                .ToList();

            var newProfileMemoryBlocks = await GetLettaMemoryBlocksByNames(mergedProfile.CustomInformationNames);
            var newProfileTools = await GetLettaToolsByNames(mergedProfile.ToolNames);

            var assignedBlockIds = memoryBlocksToKeep.Select(mb => mb.BlockId)
                .Concat(newProfileMemoryBlocks.Select(mb => mb.Id))
                .ToList();

            var assignedBlockNames = memoryBlocksToKeep.Select(mb => mb.BlockName)
                .Concat(newProfileMemoryBlocks.Select(c => c.Label))
                .Distinct()
                .ToList();

            var assignedToolIds = toolsToKeep.Select(t => t.ToolId)
                .Concat(newProfileTools.Select(t => t.Id))
                .ToList();

            var assignedToolsNames = toolsToKeep.Select(mb => mb.ToolName)
              .Concat(newProfileTools.Select(c => c.Name))
              .Distinct()
              .ToList();

            // log
            _logger.LogDebug("Tools to remove: {toolsToRemove} | tools to keep: {toolsToKeep} | tools assigned: {assignedTools}",
                string.Join(",", toolsToRemove), 
                string.Join(",", toolsToKeep.Select(t => t.ToolName)),
                string.Join(",", assignedToolsNames));

            _logger.LogDebug("Blocks to remove: {memoryBlocksToRemove} | Blocks to keep: {memoryBlocksToKeep} | Blocks assigned: {assignedBlockNames}",
                string.Join(",", memoryBlocksToRemove),
                string.Join(",", memoryBlocksToKeep.Select(t => t.BlockName)),
                string.Join(",", assignedBlockNames));

            var agentToUpdate = new LettaAgentUpdateProfileCommand
            {
                BlockIds = assignedBlockIds,
                ToolIds = assignedToolIds,
                LlmConfig = new LettaAgentLLMConfigDTO(agentSummary.LLMConfig)
                {
                    ContextWindow = mergedProfile.ModelMaximumContextSize,
                    Handle = OpenAIProxyHandleTemplate.Replace("{modelName}", mergedProfile.ModelName),
                    Model = mergedProfile.ModelName
                },
                Metadata = new LettaAgentMetadataDTO(agentSummary.Metadata)
                {
                    ProfileMemoryBlocksNames = string.Join(",", newProfileMemoryBlocks.Select(b => b.Label).ToList()),
                    ProfileToolsNames = string.Join(",", newProfileTools.Select(b => b.Name).ToList()),
                    ProfilesNames = string.Join(",", agentProfiles.Select(p => p.Name).ToList())
                }
            };

            // se la rule degli stop tool non è già presente, aggiungila
            var existingStopToolRules = agentToUpdate.ToolRules?
                .Where(tr => _stopToolNames.Contains(tr.Name))
                .Select(tr => tr.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase) 
                ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var stopToolRulesToAdd = _stopToolNames
                .Where(toolName => !existingStopToolRules.Contains(toolName))
                .Select(toolName => new LettaToolRuleDTO
                {
                    Name = toolName,
                    Type = StopToolRuleType,
                });
            if (stopToolRulesToAdd.Any())
            {
                var updatedToolRules = agentToUpdate.ToolRules != null
                    ? agentToUpdate.ToolRules.Concat(stopToolRulesToAdd)
                    : stopToolRulesToAdd;
                agentToUpdate.ToolRules = updatedToolRules.ToList();
            }

            return agentToUpdate;
        }

        /// <summary>
        /// Used to build ChatAssistant agent both for single chats or group chats
        /// </summary>
        /// <param name="contextId"></param>
        /// <param name="agentProfiles"></param>
        /// <param name="tags">Differs by single or group chat</param>
        /// <returns></returns>
        private async Task<LettaAgentCreateCommand> BuildChatAssistantAgent(string contextId,
            IEnumerable<AgentProfile> agentProfiles, 
            IEnumerable<string>? tags = null)
        {
            var mergedProfile = _profileMergeStrategy.MergeProfiles(agentProfiles);

            var profileMemoryBlocks = await GetMemoryBlocksDTOForProfile(mergedProfile);
            var personaBlock = await GetPersonaBlockSingleton();
            var memoryBlocksToAdd = profileMemoryBlocks.Append(personaBlock);

            var profileTools = await GetToolsDTOForProfile(mergedProfile);

            var agentToCreate = await LoadAgentWithDefaults<LettaAgentCreateCommand>();

            // Sanitize contextId: only alphanumeric and hyphen, lowercased, others replaced by hyphen
            var sanitizedContextId = string.Concat(contextId.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) || c == '-' ? c : '-'));
            agentToCreate.Name = $"chat-assistant-{sanitizedContextId}";
            agentToCreate.BlockIds = memoryBlocksToAdd.Select(mb => mb.Id).ToList();
            agentToCreate.ToolIds = profileTools.Select(t => t.Id).ToList();
            agentToCreate.LlmConfig.Model = mergedProfile.ModelName;
            agentToCreate.LlmConfig.ContextWindow = mergedProfile.ModelMaximumContextSize;
            agentToCreate.LlmConfig.Handle = OpenAIProxyHandleTemplate.Replace("{modelName}", mergedProfile.ModelName);
            agentToCreate.Metadata.WebexContextId = contextId;
            agentToCreate.Metadata.ProfileMemoryBlocksNames = string.Join(",", profileMemoryBlocks.Select(mb => mb.Label));
            agentToCreate.Metadata.ProfileToolsNames = string.Join(",", profileTools.Select(t => t.Name));
            agentToCreate.Metadata.ProfilesNames = string.Join(",", agentProfiles.Select(p => p.Name).ToList());

            // indipendentemente dal profilo, aggiungi sempre le rule degli stop tool. Male che vada non fanno nulla.
            agentToCreate.ToolRules = _stopToolNames.Select(toolName => new LettaToolRuleDTO
            {
                Name = toolName,
                Type = StopToolRuleType,
            }).ToList();


            var tagsToAdd = new List<string> { contextId };
       
            if (tags != null)
            {
                tagsToAdd.AddRange(tags);
            }
            agentToCreate.Tags = tagsToAdd;

            return agentToCreate;
        }


        private async Task<IEnumerable<AILettaAgentMemoryBlockDTO>> GetMemoryBlocksDTOForProfile(AgentProfile profile)
        {
            var memoryBlocksToAdd = await GetLettaMemoryBlocksByNames(profile.CustomInformationNames);
            return memoryBlocksToAdd;
        }
     
        private async Task<IEnumerable<LettaToolDTO>> GetToolsDTOForProfile(AgentProfile profile)
        {
            var toolsToAdd = await GetLettaToolsByNames(profile.ToolNames);
            return toolsToAdd;
        }


        private async Task<T> LoadAgentWithDefaults<T>()
        {
            var templatePath = Path.Combine(AppContext.BaseDirectory, AgentTemplateFileName);
            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException("Agent template file not found.", templatePath);
            }

            // Read template
            var agentTemplate = await File.ReadAllTextAsync(templatePath);

            var ret = JsonSerializer.Deserialize<T>(agentTemplate, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            return ret;
        }


        /// <summary>
        /// Recupera gli Id degli strumenti e ne verifica l'esistenza nel sistema AI Letta.
        /// </summary>
        /// <param name="toolNames"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">Se si sono richiesti tool inesistenti in Letta</exception>
        private async Task<IEnumerable<LettaToolDTO>> GetLettaToolsByNames(IEnumerable<string> toolNames)
        {
            var allServerTools = await _lettaApiClient.GetAllToolsAsync();
            var configuredTools = allServerTools
                         .Where(t => toolNames.Contains(t.Name, StringComparer.OrdinalIgnoreCase))
                         .ToList();

            // throw argument exception if any tool in profile is not found in server
            var missingTools = toolNames
                .Where(tn => !configuredTools.Any(ct => string.Equals(ct.Name, tn, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (missingTools.Any())
            {
                throw new InvalidOperationException($"The following tools are configured in the agent profile but not found in the AI Letta system: {string.Join(", ", missingTools)}");
            }

            return configuredTools;
        }


        /// <summary>
        /// Recupera gli Id dei memory block e ne verifica l'esistenza nel sistema AI Letta.
        /// </summary>
        /// <param name="memoryBlockNames"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">Se si sono richiesti memory block inesistenti in Letta o questi risultano duplicati</exception>
        private async Task<IEnumerable<AILettaAgentMemoryBlockDTO>> GetLettaMemoryBlocksByNames(IEnumerable<string> memoryBlockNames)
        {
            // Trova tutti i memory block che includono "AgentBehaviour" nel loro nome
            var allServerMemoryBlocks = await _lettaApiClient.FindMemoryBlocksAsync("AgentBehaviour");

            // estrai solo gli ID che hanno name in Profilo
            var configuredMemoryBlocks = allServerMemoryBlocks
                .Where(mb => memoryBlockNames.Contains(mb.Label, StringComparer.OrdinalIgnoreCase))
                .ToList();

            // check if configuredMemoryBlocks names are not duplicated on the server
            var duplicateMemoryBlockNames = configuredMemoryBlocks
                .GroupBy(mb => mb.Label, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateMemoryBlockNames.Any())
            {
                throw new InvalidOperationException($"The following memory block names are duplicated in the AI Letta system: {string.Join(", ", duplicateMemoryBlockNames)}. Memory block names must be unique.");
            }

            // throw argument exception if any memoryBlock in profile is not found in server
            var missingMemoryBlocks = memoryBlockNames
               .Where(mbName => !configuredMemoryBlocks.Any(mb => string.Equals(mb.Label, mbName, StringComparison.OrdinalIgnoreCase)))
               .ToList();

            if (missingMemoryBlocks.Any())
            {
                throw new InvalidOperationException($"The following memory blocks are configured in the agent profile but not found in the AI Letta system: {string.Join(", ", missingMemoryBlocks)}");
            }

            return configuredMemoryBlocks;
        }


        private async Task<AILettaAgentMemoryBlockDTO> GetPersonaBlockSingleton()
        {
            var personaMemoryBlocks = await _lettaApiClient.FindMemoryBlocksAsync("persona");

            if (!personaMemoryBlocks.Any())
            {
                throw new InvalidOperationException("No 'persona' memory block found in the AI Letta system.");
            }

            try
            {
                return personaMemoryBlocks.Single();
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException("There should be exactly one 'persona' memory block configured in the AI Letta system.", ex);
            }
        }


        private ChatMessageToolResultType? GetToolResultType(string toolName)
        {
            if (_toolsResultTypes.TryGetValue(toolName, out var resultType))
            {
                return resultType;
            }
            return null;
        }


        #endregion
    }
}
