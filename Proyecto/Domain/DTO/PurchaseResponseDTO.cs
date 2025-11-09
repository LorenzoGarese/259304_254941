using Domain.Classes;

namespace Domain.DTO
{
    public class PurchaseResponseDTO
    {
        private int _id;
        private User _buyer;
        private List<Product> _products;
        private string _appliedPromotion;
        private DateTime _purchaseDate;


        public int Id { get { return _id; } set { _id = value; } }
        public User Buyer { get { return _buyer; } set { _buyer = value; } }
        public List<Product> Products { get { return _products; } set { _products = value; } }
        public string AppliedPromotion { get { return _appliedPromotion; } set { _appliedPromotion = value; } }
        public DateTime PurchaseDate { get { return _purchaseDate; } set { _purchaseDate = value; } }


    }
}
