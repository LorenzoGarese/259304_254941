using Data.Context;
using Domain.Classes;
using Domain.DTO;
using IData;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class ProductData : IProductData
    {

        private ECommerceContext eCommerceContext;

        public ProductData(ECommerceContext dbContext)
        {
            this.eCommerceContext = dbContext;
        }

        public void AddProduct(Product? product)
        {
            eCommerceContext.Products.Add(product);
            eCommerceContext.SaveChanges();
        }
        public IEnumerable<Product> GetProducts()
        {
            return eCommerceContext.Products.Include("Colors").Include("Brand").Include("Category").ToList();
        }
        public Product GetProductById(int idProduct)
        {
            return eCommerceContext.Products.Include("Colors").Include("Brand").Include("Category").Where<Product>(product => product.Id == idProduct).AsNoTracking().FirstOrDefault();
        }

        public List<Product> GetProductsFilteredByText(ProductFilterDTO productFilterDTO)
        {
            return eCommerceContext.Products!
                .Where(x => (x.Name.Contains(productFilterDTO.Text)
                         || x.Brand.Name!.Contains(productFilterDTO.Text)
                            || x.Category.Name!.Contains(productFilterDTO.Text)))
                .Include("Colors")
                .Include("Brand")
                .Include("Category")
                .ToList();
        }

    }
}