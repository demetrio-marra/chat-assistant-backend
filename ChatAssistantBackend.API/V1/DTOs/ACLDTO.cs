namespace ChatAssistantBackend.API.V1.DTOs
{
    /// <summary>
    /// Represents the Data Transfer Object (DTO) for Access Control Lists (ACLs).
    /// </summary>
    public class AclDTO
    {
        /// <summary>
        /// Indicates whether the user has access to ChatAssistant.
        /// </summary>
        public bool CanAccessChatAssistant { get; set; }

        /// <summary>
        /// A list of user agent profiles associated with user
        /// </summary>
        public IEnumerable<string> UserProfiles { get; set; } = Enumerable.Empty<string>();

        /// <summary>
        /// Custom ACL data
        /// </summary>
        public AclDataDetailDTO? AclDataDetail { get; set; }
    }
}
