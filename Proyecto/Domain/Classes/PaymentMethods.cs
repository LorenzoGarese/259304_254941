namespace Domain.Classes
{
    public class PaymentMethod
    {
        private int _id;
        public int Id { get { return _id; } set { _id = value; } }
    }
    public class CreditCard : PaymentMethod
    {
        private string _companyName;
        public string CompanyName { get { return _companyName; } set { _companyName = value; } }
    }

    public class BankDebit : PaymentMethod
    {
        private string _bankName;
        public string BankName { get { return _bankName; } set { _bankName = value; } }
    }
    public class Paypal : PaymentMethod
    {
    }
    public class Paganza : PaymentMethod
    {

    }
}
