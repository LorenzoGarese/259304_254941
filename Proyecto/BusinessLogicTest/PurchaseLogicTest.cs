using BusinessLogic.ClassLogic;
using Domain.Classes;
using Domain.DTO;
using Domain.Enum;
using Exceptions;
using IData;
using Moq;

namespace Test.BusinessLogicTest
{
    [TestClass]
    public class PurchaseLogicTest
    {
        private Mock<IPurchaseData> mockPurchaseData;
        private Mock<IUserData>? mockUserData;
        private Mock<IUserSessionData>? mockUserSessionData;
        private PurchaseLogic purchaseLogic;
        private Purchase testPurchase;
        private UserSession testUserSession;
        private User testUser;
        private IEnumerable<Purchase> purchases;

        [TestInitialize]
        public void InitTest()
        {
            testPurchase = new Purchase
            {
                Id = 1,
                Buyer = new User { Id = 1 },
                Products = new List<Product>(),
                AppliedPromotion = "Promo123",
                PurchaseDate = DateTime.Now
            };
            testUser = new User()
            {
                Email = "unmail@gmail.com",
                Address = "Calle23",
                Role = ERole.Client
            };

            testUserSession = new UserSession()
            {
                UserId = testUser.Id,
                Token = "abc12",
            };

            mockPurchaseData = new Mock<IPurchaseData>(MockBehavior.Strict);
            mockUserData = new Mock<IUserData>(MockBehavior.Strict);
            mockUserSessionData = new Mock<IUserSessionData>(MockBehavior.Strict);
            purchaseLogic = new PurchaseLogic(mockPurchaseData.Object, mockUserSessionData.Object, mockUserData.Object);

            purchases = new List<Purchase>
            {
                testPurchase
            };
        }

        [TestMethod]
        public void AddPurchaseOk()
        {
            mockUserSessionData.Setup(x => x.GetSessionByToken(It.IsAny<string>())).Returns(new UserSession());
            mockUserData.Setup(x => x.GetUserById(It.IsAny<int>())).Returns(new User { Role = ERole.Client });
            mockPurchaseData.Setup(x => x.AddPurchase(It.IsAny<Purchase>()));

            purchaseLogic.AddPurchase(new CreatePurchaseRequestDTO(), testUserSession.Token);

            mockUserSessionData.VerifyAll();
            mockUserData.VerifyAll();
            mockPurchaseData.VerifyAll();
        }

        [TestMethod]
        [ExpectedException(typeof(PurchaseLogicException))]
        public void AddPurchaseNotOk()
        {
            mockUserSessionData.Setup(x => x.GetSessionByToken(It.IsAny<string>())).Returns(new UserSession());
            mockUserData.Setup(x => x.GetUserById(It.IsAny<int>())).Returns(new User { Role = 0 });
            mockPurchaseData.Setup(x => x.AddPurchase(It.IsAny<Purchase>()));
            purchaseLogic.AddPurchase(new CreatePurchaseRequestDTO(), testUserSession.Token);
        }

        [TestMethod]
        public void GetPurchasesOk()
        {
            mockUserSessionData.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserData.Setup(x => x.GetUserById(0)).Returns(new User { Id = 0 });
            mockPurchaseData.Setup(x => x.GetPurchases()).Returns(purchases);
            var result = purchaseLogic.GetPurchases(testUserSession.Token);
            Assert.AreEqual(purchases.Count(), result.Count());
            mockUserSessionData.VerifyAll();
            mockPurchaseData.VerifyAll();
        }

        [TestMethod]
        public void GetPurchaseByIdOk()
        {
            mockPurchaseData.Setup(x => x.GetPurchaseById(testPurchase.Id)).Returns(testPurchase);
            var result = purchaseLogic.GetPurchaseById(testPurchase.Id);
            Assert.AreEqual(testPurchase.Id, result.Id);
            mockPurchaseData.VerifyAll();
        }

        [TestMethod]
        public void DeletePurchaseByIdOk()
        {
            mockPurchaseData.Setup(x => x.DeletePurchase(testPurchase));
            mockPurchaseData.Setup(x => x.GetPurchaseById(testPurchase.Id)).Returns(testPurchase);
            purchaseLogic.DeletePurchaseById(testPurchase.Id);
            mockPurchaseData.VerifyAll();
        }

        [ExpectedException(typeof(NotFoundException))]
        [TestMethod]
        public void DeletePurchaseByIdNotOk()
        {
            int invalidPurchaseId = 51;
            mockPurchaseData.Setup(x => x.GetPurchaseById(invalidPurchaseId)).Returns((Purchase)null);
            purchaseLogic.DeletePurchaseById(invalidPurchaseId);
        }

        [TestMethod]
        public void GetDiscountedPriceWithPaganzaPayment()
        {
            int discountedPrice = purchaseLogic.GetDiscountedPrice(100, "Paganza");
            Assert.AreEqual(90, discountedPrice);
        }

        [TestMethod]
        public void GetMaxDiscount_WhenTwoProducts()
        {
            var products = new List<Product>
            {
                new Product { Price = 100 },
                new Product { Price = 150 }
            };

            var result = purchaseLogic.GetMaxDiscount(products);

            Assert.AreEqual(30, result);
        }

        [TestMethod]
        public void GetMaxDiscount_WhenThreeProductsSameColor()
        {
            var products = new List<Product>
            {
                new Product { Price = 100, Colors = new List<ProductColor> { new ProductColor { Name = "Red" } } },
                new Product { Price = 150, Colors = new List<ProductColor> { new ProductColor { Name = "Red" } } },
                new Product { Price = 200, Colors = new List<ProductColor> { new ProductColor { Name = "Red" } } }
            };

            var result = purchaseLogic.GetMaxDiscount(products);

            Assert.AreEqual(100, result);
        }

        [TestMethod]
        public void GetMaxDiscount_WhenThreeProductsSameCategory()
        {
            var products = new List<Product>
            {
                new Product { Price = 100, Category = new Category { Name = "Electronics" } },
                new Product { Price = 150, Category = new Category { Name = "Electronics" } },
                new Product { Price = 200, Category = new Category { Name = "Electronics" } }
            };

            var result = purchaseLogic.GetMaxDiscount(products);

            Assert.AreEqual(100, result);
        }


    }
}

