using Domain.Classes;
using Domain.DTO;
using ECommerceWebApi.Controllers;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace WebAPITest
{
    [TestClass]
    public class PurchaseControllerTest
    {
        private Mock<IPurchaseLogic>? mockPurchaseLogic;
        private PurchaseController? purchaseController;
        private Purchase? testPurchase;
        private User? testUser;
        private IEnumerable<Purchase>? purchaseList;
        private CreatePurchaseRequestDTO? purchaseRequestDTO;
        private UserSession? testUserSession;

        [TestInitialize]
        public void InitTest()
        {
            mockPurchaseLogic = new Mock<IPurchaseLogic>(MockBehavior.Strict);
            purchaseController = new PurchaseController(mockPurchaseLogic.Object);

            testPurchase = new Purchase();
            testPurchase.Id = 1;
            testPurchase.Buyer = new User();
            testPurchase.Products = new List<Product>();
            testPurchase.AppliedPromotion = "Promo";
            testPurchase.PurchaseDate = new System.DateTime();

            purchaseList = new List<Purchase>() { testPurchase };

            purchaseRequestDTO = new CreatePurchaseRequestDTO();
            purchaseRequestDTO.Id = testPurchase.Id;
            purchaseRequestDTO.Buyer = testPurchase.Buyer;
            purchaseRequestDTO.Products = new List<Product>();
            purchaseRequestDTO.AppliedPromotion = testPurchase.AppliedPromotion;
            purchaseRequestDTO.Date = testPurchase.PurchaseDate;
            testUser = new User()
            {
                Email = "unmail@gmail.com",
                Address = "Calle23",
            };
            testUserSession = new UserSession()
            {
                UserId = testUser.Id,
                Token = "abc12",
            };


        }

        [TestMethod]
        public void AddPurchaseOk()
        {
            mockPurchaseLogic.Setup(x => x.AddPurchase(It.IsAny<CreatePurchaseRequestDTO>(), "abc12")).Returns(testPurchase.ToPurchaseResponse());

            var result = purchaseController.CreatePurchase(purchaseRequestDTO, "abc12");
            OkObjectResult objectResult = result as OkObjectResult;
            var statusCode = objectResult?.StatusCode;

            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void GetPurchasesOk()
        {
            List<PurchaseResponseDTO> purchasesResponseList = new List<PurchaseResponseDTO>();
            foreach (Purchase purchase in purchaseList!)
            {
                purchasesResponseList.Add(purchase.ToPurchaseResponse());
            }
            mockPurchaseLogic!.Setup(x => x.GetPurchases(testUserSession.Token)).Returns(purchasesResponseList);

            var result = purchaseController!.GetPurchases(testUserSession.Token);

            OkObjectResult objectResult = result as OkObjectResult;
            var statusCode = objectResult?.StatusCode;

            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void GetPurchaseById()
        {
            int purchaseId = 1;
            testPurchase!.Id = purchaseId;
            mockPurchaseLogic!.Setup(x => x.GetPurchaseById(purchaseId)).Returns(testPurchase!.ToPurchaseResponse());
            var result = purchaseController!.GetPurchaseById(purchaseId);
            OkObjectResult objectResult = result as OkObjectResult;
            var statusCode = objectResult?.StatusCode;

            mockPurchaseLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void DeletePurchaseOk()
        {
            mockPurchaseLogic!.Setup(x => x.DeletePurchaseById(It.IsAny<int>()));
            var result = purchaseController!.DeletePurchase(testPurchase.Id);
            var objectResult = result as OkResult;
            var statusCode = objectResult?.StatusCode;

            mockPurchaseLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }
    }
}

