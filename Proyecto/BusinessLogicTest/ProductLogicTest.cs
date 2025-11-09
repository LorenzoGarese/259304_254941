using BusinessLogic.ClassLogic;
using Domain.Classes;
using Domain.DTO;
using IData;
using Moq;

namespace Test.BusinessLogicTest
{
    [TestClass]
    public class ProductLogicTest
    {
        private Mock<IProductData>? mockProductData;
        private ProductLogic? productLogic;
        private Product? testProduct;
        private Product? nullProduct;
        private ProductFilterDTO? productFilterDTO;
        private List<Product>? products;
        private UserSession? testUserSession;
        private User? testUser;

        [TestInitialize]
        public void InitTest()
        {
            mockProductData = new Mock<IProductData>(MockBehavior.Strict);
            productLogic = new ProductLogic(mockProductData.Object);

            nullProduct = null;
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
                Text = "Trek",
            };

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

            products = new List<Product>
        {
            testProduct
        };
        }

        [TestMethod]
        public void AddProductOk()
        {
            mockProductData!.Setup(x => x.AddProduct(It.IsAny<Product>()!));
            productLogic!.AddProduct(testProduct!);
            mockProductData.VerifyAll();
        }

        [TestMethod]
        public void GetProductByIdOk()
        {

            mockProductData!.Setup(p => p.GetProductById(testProduct.Id)).Returns(testProduct);
            var productResult = productLogic!.GetProductById(testProduct.Id);

            mockProductData.VerifyAll();
        }

        [TestMethod]
        public void GetProductFilteredByTextOk()
        {
            mockProductData!.Setup(x => x.GetProductsFilteredByText(productFilterDTO)).Returns(products!);
            productLogic!.GetProductsFilteredByText(productFilterDTO);
            mockProductData.VerifyAll();
        }

        [TestMethod]
        public void GetProductsOk()
        {
            mockProductData.Setup(x => x.GetProducts()).Returns(products);
            var result = productLogic.GetProducts();
            mockProductData.VerifyAll();
        }

    }
}
