namespace ChatAssistantBackend.Exceptions
{
    public class ValidationException : Exception
    {
        public string Resource { get; }
        public string ValidationReason { get; }

        public ValidationException(string resource, string validationReason) : base($"Validation failed for {resource}: {validationReason}")
        {
            Resource = resource;
            ValidationReason = validationReason;
        }

        public ValidationException(string resource, string validationReason, Exception innerException) : base($"Validation failed for {resource}: {validationReason}", innerException)
        {
            Resource = resource;
            ValidationReason = validationReason;
        }
    }
}