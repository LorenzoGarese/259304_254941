using System.Drawing;

namespace Domain.Classes
{
    public class ProductColor
    {
        private string? _name;
        private Color? hue;
        private List<Product> _products;
        public string? Name { get { return _name; } set { _name = value; } }
        public int Red { get { return hue.Value.A; } set { hue = Color.FromArgb(value, Green, Blue); } }
        public int Green { get { return hue.Value.G; } set { hue = Color.FromArgb(Red, value, Blue); } }
        public int Blue { get { return hue.Value.B; } set { hue = Color.FromArgb(Red, Green, value); } }
        public List<Product> Products { get { return _products; } set { _products = value; } }
        public ProductColor()
        {
            hue = Color.Black;
        }
    }
}
