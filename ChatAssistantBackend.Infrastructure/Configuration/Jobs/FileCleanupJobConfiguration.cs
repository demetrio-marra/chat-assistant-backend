namespace ChatAssistantBackend.Infrastructure.Configuration.Jobs
{
    /// <summary>
    /// Configuration for the file cleanup background job
    /// </summary>
    public class FileCleanupJobConfiguration
    {
        /// <summary>
        /// Interval in minutes between job executions
        /// </summary>
        public int IntervalMinutes { get; set; } = 1440; // 24 hours = 1440 minutes

        /// <summary>
        /// Maximum age in minutes for files before they are deleted
        /// </summary>
        public int FileMaxAgeMinutes { get; set; } = 43200; // 30 days = 43200 minutes

        /// <summary>
        /// Enable or disable the cleanup job
        /// </summary>
        public bool Enabled { get; set; } = true;
    }
}
