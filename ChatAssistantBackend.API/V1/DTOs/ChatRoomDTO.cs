using System.ComponentModel.DataAnnotations;
using ChatAssistantBackend.API.Validation;

namespace ChatAssistantBackend.API.V1.DTOs
{
    public class ChatRoomDTO
    {
        [Required]
        [StringLength(500, MinimumLength = 1)]
        public string RoomId { get; set; } = string.Empty;

        [Required]
        public bool IsChatGroup { get; set; }

        [StringLength(200)]
        public string? ChatGroupName { get; set; }

        [StringLength(200)]
        public string? ChatPersonName { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? ChatPersonEmail { get; set; }

        public List<string>? AgentProfiles { get; set; }

        [StringLength(200)]
        public string? AgentId { get; set; }
    }

    [ChatRoomValidation]
    public class CreateChatRoomRequest
    {
        [Required]
        [StringLength(500, MinimumLength = 1)]
        public string RoomId { get; set; } = string.Empty;

        [Required]
        public bool IsChatGroup { get; set; }

        [StringLength(200)]
        public string? ChatGroupName { get; set; }

        [StringLength(200)]
        public string? ChatPersonName { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? ChatPersonEmail { get; set; }

        public List<string>? AgentProfiles { get; set; }

        [StringLength(200)]
        public string? AgentId { get; set; }
    }

    [ChatRoomValidation]
    public class UpdateChatRoomRequest
    {
        [Required]
        public bool IsChatGroup { get; set; }

        [StringLength(200)]
        public string? ChatGroupName { get; set; }

        [StringLength(200)]
        public string? ChatPersonName { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? ChatPersonEmail { get; set; }

        public List<string>? AgentProfiles { get; set; }

        [StringLength(200)]
        public string? AgentId { get; set; }
    }

    public class AssignProfilesRequest
    {
        [Required]
        public List<string> ProfileNames { get; set; } = new();
    }

    public class CreateAgentResponse
    {
        public string RoomId { get; set; } = string.Empty;
        public string? AgentId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}