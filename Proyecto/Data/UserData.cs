using Data.Context;
using Domain.Classes;
using IData;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class UserData : IUserData
    {
        private ECommerceContext eCommerceContext;

        public UserData(ECommerceContext eCommerceContext)
        {
            this.eCommerceContext = eCommerceContext;
        }

        public void AddUser(User user)
        {
            eCommerceContext.Users.Add(user);
            eCommerceContext.SaveChanges();
        }
        public IEnumerable<User> GetUsers()
        {
            return eCommerceContext.Users.ToList();
        }
        public User GetUserByEmail(string email)
        {
            return eCommerceContext.Users.Where<User>(user => user.Email == email).AsNoTracking().FirstOrDefault();

        }
        public User GetUserById(int userId)
        {
            return eCommerceContext.Users.Where<User>(user => user.Id == userId).AsNoTracking().FirstOrDefault();
        }

        public void DeleteUser(User user)
        {
            eCommerceContext.Users.Remove(user);
            eCommerceContext.SaveChanges();
        }

        public void UpdateUser(User user)
        {
            eCommerceContext.Users.Attach(user);
            eCommerceContext.Entry(user).State = EntityState.Modified;
            eCommerceContext.SaveChanges();
        }
    }
}