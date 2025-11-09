using Domain.Classes;

namespace Domain.DTO
{
    public class modelPrueba
    {
        public int Id { get; set; }
        public User Buyer { get; set; }

        public Purchase ToEntityPurchase()
        {
            Purchase purchase = new Purchase();
            purchase.Id = Id;
            purchase.Buyer = Buyer;
            return purchase;
        }
    }
}
