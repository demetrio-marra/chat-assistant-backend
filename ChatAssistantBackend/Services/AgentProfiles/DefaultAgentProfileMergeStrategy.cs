using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services.AgentProfiles
{
    public class DefaultAgentProfileMergeStrategy : IAgentProfileMergeStrategy
    {
        /// <summary>
        /// Questa strategy è molto semplice: unisce i nomi degli strumenti e delle informazioni personalizzate da tutti i profili.
        /// Va migliorata in quanto la selezione del model è praticamente casuale.
        /// </summary>
        /// <param name="profiles"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public AgentProfile MergeProfiles(IEnumerable<AgentProfile> profiles)
        {
            if (profiles == null || !profiles.Any())
            {
                throw new ArgumentException("No profiles to merge");
            }

            var mergedProfile = new AgentProfile
            {
                Name = string.Join(",", profiles.Select(p => p.Name)),
                ModelName = profiles.First().ModelName,
                ModelMaximumContextSize = profiles.Max(p => p.ModelMaximumContextSize),
                ToolNames = profiles.SelectMany(p => p.ToolNames).Distinct().ToList(),
                CustomInformationNames = profiles.SelectMany(p => p.CustomInformationNames).Distinct().ToList()
            };

            return mergedProfile;
        }
    }
}
