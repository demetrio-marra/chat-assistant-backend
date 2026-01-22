namespace ChatAssistantBackend.Exceptions
{
    public class UnprocessableEntityException : Exception
    {
        public string Resource { get; }
        public string Reason { get; }

        public UnprocessableEntityException(string resource, string reason) : base($"Unprocessable entity for {resource}: {reason}")
        {
            Resource = resource;
            Reason = reason;
        }

        public UnprocessableEntityException(string resource, string reason, Exception innerException) : base($"Unprocessable entity for {resource}: {reason}", innerException)
        {
            Resource = resource;
            Reason = reason;
        }
    }
}