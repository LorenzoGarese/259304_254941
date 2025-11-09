using Data;
using Data.Context;
using Domain.Classes;
using IData;
using Microsoft.EntityFrameworkCore;

namespace DataTest
{
    [TestClass]
    public class UserDataTest
    {
        private User? testUser;
        private List<User>? testUsersList;

        [TestInitialize]
        public void InitTest()
        {
            testUser = new User();
            testUser.Email = "maildeprueba@gmail.com";
            testUser.Address = "CalleA1";

            testUsersList = new List<User>() {
                testUser
            };
        }

        [TestMethod]
        public void AddUserOk()
        {
            ECommerceContext eCommerceContext = CreatDBContext();
            IUserData iUserData = new UserData(eCommerceContext);
            iUserData.AddUser(testUser!);
            User? userFromDB = eCommerceContext.Users?.Where<User>(x => x.Id == testUser!.Id).AsNoTracking().FirstOrDefault();

            Assert.IsNotNull(userFromDB);
            Assert.AreEqual(userFromDB?.Email, testUser!.Email);
        }

        [TestMethod]
        public void DeleteUserOk()
        {
            ECommerceContext dbContext = CreatDBContext();
            IUserData userManagement = new UserData(dbContext);

            userManagement.AddUser(testUser);
            userManagement.DeleteUser(testUser);

            Assert.IsTrue(dbContext.Users!.ToList().Count == 0);
        }

        [TestMethod]
        public void GetUsersOK()
        {
            IUserData iUserData = CreateUserData();
            IEnumerable<User>? usersInDB = iUserData.GetUsers();

            Assert.AreEqual(usersInDB?.ToList().Count, testUsersList!.Count);
            Assert.AreEqual(usersInDB?.ToList()[0].Email, testUsersList[0].Email);
        }

        [TestMethod]
        public void GetUserByEmailOk()
        {
            ECommerceContext dbContext = CreatDBContext();
            IUserData iUserData = new UserData(dbContext);

            dbContext.Users?.Add(testUser!);
            dbContext.SaveChanges();
            User? userFromDB = iUserData.GetUserByEmail(testUser!.Email!);

            Assert.IsNotNull(userFromDB);
            Assert.AreEqual(userFromDB.Email, testUser.Email);
        }

        [TestMethod]
        public void GetUserByIdOk()
        {
            ECommerceContext dbContext = CreatDBContext();
            IUserData userManagement = new UserData(dbContext);

            dbContext.Users?.Add(testUser!);
            dbContext.SaveChanges();
            User? userFromDB = userManagement.GetUserById(testUser!.Id);

            Assert.IsNotNull(userFromDB);
            Assert.AreEqual(userFromDB.Email, testUser.Email);
        }

        [TestMethod]
        public void UpdateUserOk()
        {
            ECommerceContext dbContext = CreatDBContext();
            IUserData iUserData = new UserData(dbContext);

            dbContext.Users?.Add(testUser!);
            dbContext.SaveChanges();

            testUser.Email = "newmail@gmail.com";

            iUserData.UpdateUser(testUser);

            User modifiedUser = dbContext.Users.FirstOrDefault(a => a.Id == testUser.Id);

            Assert.IsNotNull(modifiedUser);
            Assert.AreEqual(testUser.Email, modifiedUser.Email);
        }

        private IUserData CreateUserData()
        {
            var dbContext = CreatDBContext();

            dbContext.Users?.Add(testUser!);
            dbContext.SaveChanges();
            IUserData iUserData = new UserData(dbContext);

            return iUserData;
        }

        private ECommerceContext CreatDBContext()
        {
            var contextOptions = new DbContextOptionsBuilder<ECommerceContext>()
                .UseInMemoryDatabase("ecommercedb")
                .Options;

            var dbContext = new ECommerceContext(contextOptions);
            dbContext.Database.EnsureDeleted();
            return dbContext;
        }
    }
}