using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class UserResponseDTO
    {
        private int _id;
        private string _email;
        private string _address;
        private ERole _role;

        public int Id { get { return _id; } set { _id = value; } }
        public string? Email { get { return _email; } set { _email = value; } }
        public string? Address { get { return _address; } set { _address = value; } }
        public ERole Role { get { return _role; } set { _role = value; } }
    }
}
