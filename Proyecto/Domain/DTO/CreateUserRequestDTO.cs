using Domain.Classes;
using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class CreateUserRequestDTO
    {
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string Role { get; set; }

        public User ToEntityUser()
        {
            User user = new User();
            user.Email = Email;
            user.Address = Address;
            return user;
        }
    }
}
