using Domain.Classes;
using Domain.DTO;
using IBusinessLogic;
using IData;

namespace BusinessLogic.ClassLogic
{
    public class ProductLogic : IProductLogic
    {
        private readonly IProductData iProductData;


        public ProductLogic(IProductData iProductData)
        {
            this.iProductData = iProductData;
        }

        public void AddProduct(Product product)
        {
            iProductData.AddProduct(product);
        }

        public ProductResponseDTO GetProductById(int productId)
        {
            Product product = iProductData.GetProductById(productId);
            ProductResponseDTO productResponseDTO = product.ToProductResponseDTO();

            return productResponseDTO;
        }

        public IEnumerable<ProductResponseDTO> GetProducts()
        {
            IEnumerable<Product>? products = iProductData.GetProducts();
            List<ProductResponseDTO> resultList = new List<ProductResponseDTO>();
            foreach (Product product in products)
            {
                ProductResponseDTO productResponseDTO = product.ToProductResponseDTO();
                resultList.Add(productResponseDTO);
            }
            return resultList;
        }

        public List<ProductResponseDTO> GetProductsFilteredByText(ProductFilterDTO productFilterDTO)
        {
            List<ProductResponseDTO> response = new List<ProductResponseDTO>();

            List<Product> productsList = iProductData.GetProductsFilteredByText(productFilterDTO);
            foreach (Product product in productsList)
            {
                ProductResponseDTO responseDTO = product.ToProductResponseDTO();
                response.Add(responseDTO);
            }
            return response;
        }
    }
}
