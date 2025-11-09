using Domain.DTO;
using System.Net;

namespace Domain.Classes
{
    public class Brand
    {
        private int _id;
        private string? _name;
        public int Id { get { return _id; } set { _id = value; } }
        public string? Name { get { return _name; } set { _name = value; } }

    }
}