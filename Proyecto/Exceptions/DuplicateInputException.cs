namespace Exceptions
{
    [Serializable]
    public class DuplicateInputException : Exception
    {

        public DuplicateInputException(string? message) : base(message)
        {
        }

    }
}