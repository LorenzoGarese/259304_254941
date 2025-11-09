namespace Exceptions
{
    [Serializable]
    public class PurchaseLogicException : Exception
    {
        public PurchaseLogicException(string message) : base(message)
        {

        }
    }
}
