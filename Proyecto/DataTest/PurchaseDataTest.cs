using Data;
using Data.Context;
using Domain.Classes;
using IData;
using Microsoft.EntityFrameworkCore;

namespace DataTest
{
    [TestClass]
    public class PurchaseDataTest
    {
        private Purchase testPurchase;
        private List<Purchase> purchasesList;

        [TestInitialize]
        public void InitTest()
        {
            testPurchase = new Purchase()
            {
                Id = 1,
                Buyer = new User { Id = 1, Email = "buyer@example.com" },
                Products = new List<Product>(),
                AppliedPromotion = "Promo1",
                PurchaseDate = DateTime.Now
            };
            purchasesList = new List<Purchase>()
            {
                testPurchase
            };
        }

        [TestMethod]
        public void AddPurchaseOk()
        {
            ECommerceContext eCommerceContext = createDBContext();
            IPurchaseData iPurchaseData = new PurchaseData(eCommerceContext);
            iPurchaseData.AddPurchase(testPurchase!);
            Purchase? purchaseFromDB = eCommerceContext.Purchases?.Where<Purchase>(x => x.Id == testPurchase!.Id).AsNoTracking().FirstOrDefault();

            Assert.IsNotNull(purchaseFromDB);
            Assert.AreEqual(purchaseFromDB?.Id, testPurchase!.Id);
        }

        [TestMethod]
        public void GetPurchasesOk()
        {
            IPurchaseData iPurchaseData = createPurchaseData();
            IEnumerable<Purchase> purchasesFromDB = iPurchaseData.GetPurchases();

            Assert.AreEqual(purchasesFromDB.ToList().Count, purchasesList.Count);
            Assert.AreEqual(purchasesFromDB.ToList()[0].AppliedPromotion, purchasesList[0].AppliedPromotion);
        }

        [TestMethod]
        public void GetPurchaseByIdOk()
        {
            ECommerceContext dbContext = createDBContext();
            IPurchaseData iPurchaseData = new PurchaseData(dbContext);

            dbContext.Purchases.Add(testPurchase);
            dbContext.SaveChanges();
            Purchase purchaseFromDb = iPurchaseData.GetPurchaseById(testPurchase.Id);

            Assert.IsNotNull(purchaseFromDb);
            Assert.AreEqual(purchaseFromDb.AppliedPromotion, testPurchase.AppliedPromotion);
        }

        [TestMethod]
        public void DeletePurchaseOk()
        {
            ECommerceContext dbContext = createDBContext();

            dbContext.Purchases.Add(testPurchase);
            dbContext.SaveChanges();

            IPurchaseData purchaseData = new PurchaseData(dbContext);
            purchaseData.DeletePurchase(testPurchase);

            Assert.IsTrue(dbContext.Purchases.ToList().Count == 0);
        }


        private IPurchaseData createPurchaseData()
        {
            var dbContext = createDBContext();

            dbContext.Purchases.Add(testPurchase);
            dbContext.SaveChanges();
            IPurchaseData iPurchaseData = new PurchaseData(dbContext);

            return iPurchaseData;
        }

        private ECommerceContext createDBContext()
        {
            var contextOptions = new DbContextOptionsBuilder<ECommerceContext>()
                .UseInMemoryDatabase("ecommercedb")
                .Options;

            var dbContext = new ECommerceContext(contextOptions);
            dbContext.Database.EnsureDeleted();
            return dbContext;
        }
    }
}
