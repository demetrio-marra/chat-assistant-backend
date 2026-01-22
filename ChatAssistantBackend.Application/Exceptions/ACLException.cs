namespace ChatAssistantBackend.Application.Exceptions
{
    public class AclException : Exception
    {
        public string User { get; set; }

        public AclException(string user, string message) : base(message)
        {
            User = user;
        }
    }
}
