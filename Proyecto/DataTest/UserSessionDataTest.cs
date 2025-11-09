using Data;
using Data.Context;
using Domain.Classes;
using IData;
using Microsoft.EntityFrameworkCore;

namespace DataTest
{
    [TestClass]
    public class UserSessionDataTest
    {
        private UserSession testUserSession;

        [TestInitialize]
        public void InitTest()
        {
            testUserSession = new UserSession()
            {

                UserId = 1,
                Token = "abc12",
            };
        }

        [TestMethod]
        public void GetUserSessionByTokenOk()
        {
            IUserSessionData iUserSessionData = createUserSessionData();
            UserSession? userSessionInDb = iUserSessionData.GetSessionByToken(testUserSession.Token);

            Assert.AreEqual(userSessionInDb?.UserId, testUserSession!.UserId);
        }

        [TestMethod]
        public void LoginUserOk()
        {
            ECommerceContext dbContext = createDBContext();
            IUserSessionData iUserSessionData = new UserSessionData(dbContext);
            iUserSessionData.LoginUser(testUserSession!);
            UserSession? userSessionInDb = dbContext.UserSessions?.Where<UserSession>(x => x.UserId == testUserSession!.UserId).AsNoTracking().FirstOrDefault();

            Assert.IsNotNull(userSessionInDb);
            Assert.AreEqual(userSessionInDb?.Token, testUserSession!.Token);
        }

        [TestMethod]
        public void LogoutUserOk()
        {
            ECommerceContext dbContext = createDBContext();
            IUserSessionData iUserSessionData = new UserSessionData(dbContext);
            iUserSessionData.LoginUser(testUserSession!);

            iUserSessionData.LogoutUser(testUserSession);

            Assert.IsTrue(dbContext.UserSessions.ToList().Count == 0);
        }

        [TestMethod]
        public void DeleteUserActiveSessions()
        {
            ECommerceContext dbContext = createDBContext();
            IUserSessionData iUserSessionData = new UserSessionData(dbContext);
            iUserSessionData.LoginUser(testUserSession!);

            iUserSessionData.DeleteUserActiveSessions(testUserSession.UserId);

            Assert.IsTrue(dbContext.UserSessions.ToList().Count == 0);
        }

        private IUserSessionData createUserSessionData()
        {
            var dbContext = createDBContext();

            dbContext.UserSessions?.Add(testUserSession!);
            dbContext.SaveChanges();
            IUserSessionData iUserSessionData = new UserSessionData(dbContext);

            return iUserSessionData;
        }

        private ECommerceContext createDBContext()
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
