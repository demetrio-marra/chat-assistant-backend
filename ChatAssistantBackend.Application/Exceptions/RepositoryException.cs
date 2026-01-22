namespace ChatAssistantBackend.Application.Exceptions
{
    public class RepositoryException : Exception
    {
        public string EntityName { get; }

        public RepositoryException(string entityName, string message) : base(message)
        {
            EntityName = entityName;
        }

        public RepositoryException(string entityName, string message, Exception innerException) : base(message, innerException)
        {
            EntityName = entityName;
        }
    }
}