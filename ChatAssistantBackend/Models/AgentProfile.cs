namespace ChatAssistantBackend.Models
{
    public class AgentProfile
    {
        public string? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public int ModelMaximumContextSize { get; set; }
        public IEnumerable<string> ToolNames { get; set; } = Array.Empty<string>();
        public IEnumerable<string> CustomInformationNames { get; set; } = Array.Empty<string>();
    }
}
