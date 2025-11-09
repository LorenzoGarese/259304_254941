using Data;
using Data.Context;
using Domain.Classes;
using Domain.DTO;
using IData;
using Microsoft.EntityFrameworkCore;

namespace DataTest
{
    [TestClass]
    public class ProductDataTest
    {
        private Product testProduct;
        private List<Product> productsList;
        private ProductFilterDTO productFilterDTO;
        private ProductColor testColor;

        [TestInitialize]
        public void InitTest()
        {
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

            productsList = new List<Product>() { testProduct };
            testColor = new ProductColor
            {
                Name = "Blue",
                Red = 0,
                Green = 0,
                Blue = 255
            };

        }

        [TestMethod]
        public void AddProductOk()
        {
            ECommerceContext eCommerceContext = createDBContext();
            IProductData iProductData = new ProductData(eCommerceContext);
            iProductData.AddProduct(testProduct!);
            Product? productFromDB = eCommerceContext.Products?.Where<Product>(x => x.Id == testProduct!.Id).AsNoTracking().FirstOrDefault();

            Assert.IsNotNull(productFromDB);
            Assert.AreEqual(productFromDB?.Name, testProduct!.Name);
        }

        [TestMethod]
        public void GetProductsOk()
        {
            IProductData iProductData = createProductData();
            IEnumerable<Product>? productsFromDb = iProductData.GetProducts();

            Assert.AreEqual(productsFromDb?.ToList().Count, productsList!.Count);
            Assert.AreEqual(productsFromDb?.ToList()[0].Name, productsList[0].Name);
        }

        [TestMethod]
        public void GetProductByIdOk()
        {
            ECommerceContext dbContext = createDBContext();
            IProductData iProductData = new ProductData(dbContext);

            dbContext.Products?.Add(testProduct!);
            dbContext.SaveChanges();
            Product? productFromDb = iProductData.GetProductById(testProduct.Id);

            Assert.IsNotNull(productFromDb);
            Assert.AreEqual(productFromDb.Name, testProduct.Name);
        }

        [TestMethod]
        public void GetProductsFilteredByTextOk()
        {
            ECommerceContext dbContext = createDBContext();
            IProductData iProductData = new ProductData(dbContext);

            dbContext.Products?.Add(testProduct!);
            dbContext.SaveChanges();

            string text = "Bike";

            List<Product> productFromDb = iProductData.GetProductsFilteredByText(productFilterDTO);

            Assert.IsNotNull(productFromDb);
            Assert.IsTrue(productFromDb[0].Name.Contains(text) || productFromDb[0].Brand.ToString().Contains(text) || productFromDb[0].Category.ToString().Contains(text));
        }

        private IProductData createProductData()
        {
            var dbContext = createDBContext();

            dbContext.Products?.Add(testProduct!);
            dbContext.SaveChanges();
            IProductData iProductData = new ProductData(dbContext);

            return iProductData;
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
