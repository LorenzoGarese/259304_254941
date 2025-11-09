using Domain.Classes;
using Domain.DTO;

namespace IBusinessLogic
{
    public interface IUserLogic
    {
        UserResponseDTO AddUser(CreateUserRequestDTO createUserRequestDTO);
        void DeleteUser(int idUser, string token);
        UserResponseDTO GetUserById(int userId, string token);
        public User GetUserByEmail(string email);
        User GetUserByToken(string token);
        IEnumerable<UserResponseDTO> GetUsers(string token);
        public bool IsUserLogged(string token);
        void LogoutUser(string token);
        UserResponseDTO UpdateUser(int userId, UpdateUserDTO updateUserDTO, string token);
        string UserLogin(UserLoginDTO loginDto);


    }
}