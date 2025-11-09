using Domain.DTO;
using Domain.Enum;

namespace Domain.Classes
{
    public class User
    {
        private int _id;
        private string? _email;
        private string? _address;
        private ERole _role;


        public int Id { get { return _id; } set { _id = value; } }
        public string? Email { get { return _email; } set { _email = value; } }
        public string? Address { get { return _address; } set { _address = value; } }
        public ERole Role { get { return _role; } set { _role = value; } }


        public UserResponseDTO ToUserResponse()
        {
            UserResponseDTO user = new UserResponseDTO();
            user.Id = _id;
            user.Email = _email;
            user.Address = _address;
            user.Role = _role;
            return user;
        }
    }
}

