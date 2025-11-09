using Domain.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class UpdateUserDTO
    {
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Role { get; set; }

        public User ToUserEntity() 
        {
            User user = new User();
            user.Email = Email;
            user.Address = Address;

            return user;
        }
    }
}
