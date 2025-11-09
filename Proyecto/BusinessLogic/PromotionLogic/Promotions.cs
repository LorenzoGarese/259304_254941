using Domain.Classes;

namespace BusinessLogic.PromotionLogic
{
    public interface IPromotion
    {
        int GetDiscount(List<Product> products);
    }

    public class TwentyPercentOff : IPromotion
    {
        public int GetDiscount(List<Product> products)
        {
            int maxPrice = products.Max(product => product.Price);
            return (int)(maxPrice * 0.2);
        }
    }

    public class TotalLook : IPromotion
    {
        public int GetDiscount(List<Product> products)
        {
            int maxPrice = products.Max(product => product.Price);
            return (int)(maxPrice * 0.5);
        }
    }

    public class Three4Two : IPromotion
    {
        public int GetDiscount(List<Product> products)
        {
            int minPrice = products.Min(product => product.Price);
            return minPrice;
        }
    }
}

