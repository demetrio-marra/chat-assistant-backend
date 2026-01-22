namespace ChatAssistantBackend.Models
{
    /// <summary>
    /// Represents an Access Control List entry with user permissions
    /// </summary>
    public class AclModel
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
        public AclDataDetail AclDataDetail { get; set; } = new AclDataDetail();
    }
}