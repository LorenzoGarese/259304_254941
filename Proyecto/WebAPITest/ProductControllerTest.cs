using Domain.Classes;
using Domain.DTO;
using ECommerceWebApi.Controllers;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace WebAPITest
{
    [TestClass]
    public class ProductControllerTest
    {
        private Mock<IProductLogic>? mockProductLogic;
        private ProductController? productController;
        private List<ProductResponseDTO>? productsResponseDTO;
        private ProductResponseDTO productResponseDTO;
        private ProductFilterDTO productFilterDTO;
        private Product testProduct;


        [TestInitialize]
        public void InitTest()
        {
            mockProductLogic = new Mock<IProductLogic>(MockBehavior.Strict);
            productController = new ProductController(mockProductLogic.Object);

            testProduct = new Product()
            {
                Id = 1,
                Price = 10,
                Name = "Bike",
                Description = "This is a Bike",
                Brand = new Brand { Id = 1, Name = "Trek" },
                Category = new Category { Name = "Transport" },
                Colors = new List<ProductColor>
                {
                    new ProductColor { Name = "Red", Red = 255, Green = 0, Blue = 0 },
                    new ProductColor { Name = "Green", Red = 0, Green = 255, Blue = 0 }
                }
            };

            productFilterDTO = new ProductFilterDTO()
            {
                UserId = 1,
                Text = "Trek"
            };

            productResponseDTO = testProduct.ToProductResponseDTO();
            productsResponseDTO = new List<ProductResponseDTO>() { productResponseDTO };
        }

        [TestMethod]
        public void GetProductsOk()
        {
            mockProductLogic!.Setup(x => x.GetProducts()).Returns(productsResponseDTO!);

            var result = productController!.GetProducts();
            var objectResult = result as ObjectResult;
            var statusCode = objectResult?.StatusCode;

            mockProductLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void GetProductsFilteredByTextOk()
        {
            mockProductLogic!.Setup(x => x.GetProductsFilteredByText(productFilterDTO)).Returns(productsResponseDTO!);
            var result = productController!.GetProductsFilteredByText(productFilterDTO!);
            var objectResult = result as ObjectResult;
            var statusCode = objectResult?.StatusCode;

            mockProductLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void GetProductDetailsOk()
        {
            mockProductLogic!.Setup(x => x.GetProductById(testProduct.Id)).Returns(productResponseDTO!);

            var result = productController!.GetProductDetails(testProduct.Id);
            var objectResult = result as ObjectResult;
            var statusCode = objectResult?.StatusCode;

            mockProductLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }
    }
}
