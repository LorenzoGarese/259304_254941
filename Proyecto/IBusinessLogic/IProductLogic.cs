using Domain.Classes;
using Domain.DTO;

namespace IBusinessLogic
{
    public interface IProductLogic
    {
        void AddProduct(Product product);
        ProductResponseDTO GetProductById(int productId);
        IEnumerable<ProductResponseDTO> GetProducts();
        List<ProductResponseDTO> GetProductsFilteredByText(ProductFilterDTO? productFilterDTO);
    }
}
