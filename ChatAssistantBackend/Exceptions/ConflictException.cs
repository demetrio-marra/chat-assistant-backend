namespace ChatAssistantBackend.Exceptions
{
    public class ConflictException : Exception
    {
        public string Resource { get; }
        public string ConflictReason { get; }

        public ConflictException(string resource, string conflictReason) : base($"Conflict occurred with {resource}: {conflictReason}")
        {
            Resource = resource;
            ConflictReason = conflictReason;
        }

        public ConflictException(string resource, string conflictReason, Exception innerException) : base($"Conflict occurred with {resource}: {conflictReason}", innerException)
        {
            Resource = resource;
            ConflictReason = conflictReason;
        }
    }
}