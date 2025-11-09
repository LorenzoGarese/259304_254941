using Domain.Classes;

namespace Domain.DTO
{
    public class CreatePurchaseRequestDTO
    {
        public int Id { get; set; }
        public User Buyer { get; set; }
        public List<Product> Products { get; set; }
        public string AppliedPromotion { get; set; }
        public DateTime Date { get; set; }

        public Purchase ToEntityPurchase()
        {
            Purchase purchase = new Purchase();
            purchase.Id = Id;
            purchase.Buyer = Buyer;
            purchase.Products = Products;
            purchase.AppliedPromotion = AppliedPromotion;
            purchase.PurchaseDate = Date;
            return purchase;
        }
    }
}
