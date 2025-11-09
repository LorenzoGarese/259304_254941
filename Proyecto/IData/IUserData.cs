using Domain.Classes;

namespace IData
{
    public interface IUserData
    {
        IEnumerable<User> GetUsers();
        void AddUser(User user);
        User GetUserByEmail(string email);
        User GetUserById(int id);
        void DeleteUser(User user);
        void UpdateUser(User user);
    }
}