using Domain.DTO;

namespace Domain.Classes
{
    public class Product
    {

        private int _id;
        private int _price;
        private string? _name;
        private string? _description;
        private Brand? _brand;
        private Category? _category;
        private List<ProductColor> _colors;
        private List<Purchase> _purchases;

        public int Id { get { return _id; } set { _id = value; } }
        public int Price { get { return _price; } set { _price = value; } }
        public string? Name { get { return _name; } set { _name = value; } }
        public string? Description { get { return _description; } set { _description = value; } }
        public Brand? Brand { get { return _brand; } set { _brand = value; } }
        public Category? Category { get { return _category; } set { _category = value; } }
        public List<ProductColor> Colors { get { return _colors; } set { _colors = value; } }
        public List<Purchase> Purchases { get { return _purchases; } set { _purchases = value; } }

        public ProductResponseDTO ToProductResponseDTO()
        {
            ProductResponseDTO product = new ProductResponseDTO();
            product.Id = _id;
            product.Name = _name;
            product.Price = _price;
            product.Description = _description;
            product.Category = _category;
            product.Brand = _brand;
            product.Colors = _colors;
            return product;
        }
    }
}
