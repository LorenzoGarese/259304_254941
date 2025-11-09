namespace Domain.DTO
{
    public class ResponseMessageDTO
    {
        private int _statusCode;
        private bool _success;
        private string _message; 

        public int StatusCode { get { return _statusCode; } set { _statusCode = value; } }
        public bool Success { get {return _success; } set { _success = value; } }
        public string Message { get { return _message; } set { _message = value; } }
    }
}