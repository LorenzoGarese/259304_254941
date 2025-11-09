using BusinessLogic.PromotionLogic;
using Domain.Classes;

namespace Test.BusinessLogicTest
{
    [TestClass]
    public class PromotionLogicTest
    {

        [TestInitialize]
        public void InitTest()
        {
        }

        [TestMethod]
        public void GetDiscountForTwentyPercentOffPromotion()
        {
            var promotion = new TwentyPercentOff();
            var products = new List<Product> { new Product { Price = 100 }, new Product { Price = 150 } };

            var discount = promotion.GetDiscount(products);
            Assert.AreEqual(30, discount);
        }

        [TestMethod]
        public void GetDiscountForTotalLookPromotion()
        {
            var promotion = new TotalLook();
            var products = new List<Product> { new Product { Price = 100 }, new Product { Price = 150 } };

            var discount = promotion.GetDiscount(products);

            Assert.AreEqual(75, discount);
        }

        [TestMethod]
        public void GetDiscountForThree4TwoPromotion()
        {
            var promotion = new Three4Two();
            var products = new List<Product> { new Product { Price = 100 }, new Product { Price = 150 }, new Product { Price = 80 } };

            var discount = promotion.GetDiscount(products);

            Assert.AreEqual(80, discount);
        }
    }
}
