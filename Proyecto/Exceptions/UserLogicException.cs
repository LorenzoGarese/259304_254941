namespace Exceptions
{
    [Serializable]
    public class UserLogicException : Exception
    {
        public UserLogicException(string message) : base(message)
        {

        }
    }
}
