using System.ComponentModel.DataAnnotations;

namespace ChatAssistantBackend.API.V1.DTOs
{
    public class AgentProfileDTO
    {
        public Guid? Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ModelName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "ModelMaximumContextSize must be greater than 0")]
        public int ModelMaximumContextSize { get; set; }

        public IEnumerable<string> ToolNames { get; set; } = Array.Empty<string>();

        public IEnumerable<string> CustomInformationNames { get; set; } = Array.Empty<string>();
    }

    public class CreateAgentProfileRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ModelName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "ModelMaximumContextSize must be greater than 0")]
        public int ModelMaximumContextSize { get; set; }

        public IEnumerable<string> ToolNames { get; set; } = Array.Empty<string>();

        public IEnumerable<string> CustomInformationNames { get; set; } = Array.Empty<string>();
    }

    public class UpdateAgentProfileRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ModelName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "ModelMaximumContextSize must be greater than 0")]
        public int ModelMaximumContextSize { get; set; }

        public IEnumerable<string> ToolNames { get; set; } = Array.Empty<string>();

        public IEnumerable<string> CustomInformationNames { get; set; } = Array.Empty<string>();
    }
}