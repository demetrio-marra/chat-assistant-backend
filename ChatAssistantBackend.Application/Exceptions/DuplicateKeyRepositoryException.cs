namespace ChatAssistantBackend.Application.Exceptions
{
    public class DuplicateKeyRepositoryException : RepositoryException
    {
        public DuplicateKeyRepositoryException(string entityName, string message) : base(entityName, message)
        {
        }

        public DuplicateKeyRepositoryException(string entityName, string message, Exception innerException) : base(entityName, message, innerException)
        {
        }
    }
}
