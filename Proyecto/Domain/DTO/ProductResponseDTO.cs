using Domain.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class ProductResponseDTO
    {
        private int _id;
        private string? _name;
        private int _price;
        private string? _description;
        private Brand? _brand;
        private Category? _category;
        private List<ProductColor> _colors;

        public int Id { get { return _id; } set { _id = value; } }
        public int Price { get { return _price; } set { _price = value; } }
        public string? Name { get { return _name; } set { _name = value; } }
        public string? Description { get { return _description; } set { _description = value; } }
        public Brand? Brand { get { return _brand; } set { _brand = value; } }
        public Category? Category { get { return _category; } set { _category = value; } }
        public List<ProductColor> Colors { get { return _colors; } set { _colors = value; } }
    }
}
