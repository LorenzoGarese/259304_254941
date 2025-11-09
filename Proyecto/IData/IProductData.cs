using Domain.Classes;
using Domain.DTO;

namespace IData
{
    public interface IProductData
    {
        IEnumerable<Product> GetProducts();
        void AddProduct(Product product);
        Product GetProductById(int id);
        List<Product> GetProductsFilteredByText(ProductFilterDTO productFilterDTO);

    }
}