using BusinessLogic.ClassLogic;
using Domain.Classes;
using Domain.DTO;
using Domain.Enum;
using Exceptions;
using IData;
using Moq;

namespace Test.BusinessLogicTest
{
    [TestClass]
    public class UserLogicTest
    {
        private Mock<IUserData>? mockUserData;
        private Mock<IUserSessionData>? mockUserSessionData;
        private UserLogic? userLogic;
        private User? testUser;
        private User? nullUser;
        private UserSession? testUserSession;
        private CreateUserRequestDTO? userRequestDTO;
        private IEnumerable<User>? users;
        private UserLoginDTO? userLoginDTO;
        private UpdateUserDTO? updateUserDTO;

        [TestInitialize]
        public void InitTest()
        {
            mockUserData = new Mock<IUserData>(MockBehavior.Strict);
            mockUserSessionData = new Mock<IUserSessionData>(MockBehavior.Strict);
            userLogic = new UserLogic(mockUserData.Object, mockUserSessionData.Object);

            nullUser = null;
            testUser = new User()
            {
                Email = "unmail@gmail.com",
                Address = "Calle23",
            };

            userRequestDTO = new CreateUserRequestDTO()
            {
                Email = testUser.Email,
                Address = testUser.Address,
                Role = "Administrator",
            };
            userLoginDTO = new UserLoginDTO()
            {
                Email = testUser.Email
            };
            updateUserDTO = new UpdateUserDTO()
            {
                Email = "",
                Address = "nuevoAddress",
                Role = ERole.Both.ToString(),
            };

            testUserSession = new UserSession()
            {
                UserId = testUser.Id,
                Token = "abc12",
            };

            users = new List<User> {
                testUser
            };


        }

        [TestMethod]
        public void AddUserOk()
        {
            mockUserData!.Setup(x => x.AddUser(It.IsAny<User>()!));
            mockUserData!.Setup(x => x.GetUserByEmail(testUser.Email)).Returns(nullUser);
            userLogic!.AddUser(userRequestDTO!);
            mockUserData.VerifyAll();
        }

        [TestMethod]
        public void UserLoginOk()
        {
            mockUserData!.Setup(x => x.GetUserByEmail(testUser.Email)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.LoginUser(It.IsAny<UserSession>()));
            userLogic!.UserLogin(userLoginDTO!);
            mockUserData.VerifyAll();
            mockUserSessionData.VerifyAll();
        }

        [TestMethod]
        public void UserLogoutOk()
        {
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserSessionData.Setup(x => x.LogoutUser(It.IsAny<UserSession>()));
            userLogic!.LogoutUser(testUserSession.Token);
            mockUserData!.VerifyAll();
            mockUserSessionData.VerifyAll();
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public void LoginEmailNotOk()
        {
            mockUserData!.Setup(x => x.GetUserByEmail(testUser.Email)).Returns(nullUser);
            mockUserSessionData!.Setup(x => x.LoginUser(It.IsAny<UserSession>()));
            userLogic!.UserLogin(userLoginDTO);
        }

        [ExpectedException(typeof(UserLogicException))]
        [TestMethod]
        public void InsertUserInvalidEmailFormat()
        {
            userRequestDTO!.Email = "mailincorrecto.com";
            mockUserData!.Setup(x => x.AddUser(testUser));
            userLogic!.AddUser(userRequestDTO);
            mockUserData.VerifyAll();
        }

        [ExpectedException(typeof(DuplicateInputException))]
        [TestMethod]
        public void AddEmailDuplicated()
        {
            mockUserData!.Setup(x => x.GetUserByEmail(testUser.Email)).Returns(testUser!);
            userLogic!.AddUser(userRequestDTO!);
        }

        [TestMethod]
        public void GetUsersOk()
        {
            mockUserData!.Setup(x => x.GetUsers()).Returns(users);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserData.Setup(x => x.GetUserById(It.IsAny<int>())).Returns(testUser);

            userLogic!.GetUserById(testUser.Id, testUserSession.Token);
            userLogic.GetUsers(testUserSession.Token);

            mockUserData.VerifyAll();
        }

        [TestMethod]
        [ExpectedException(typeof(UserLogicException))]
        public void GetUsersNotOk()
        {
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            testUser.Role = ERole.Client;

            userLogic!.GetUsers(testUserSession.Token);
        }



        [TestMethod]
        public void GetUserByIdOk()
        {
            testUser.Id = 1;
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            userLogic!.GetUserById(testUser.Id, testUserSession!.Token);
            mockUserData!.VerifyAll();
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public void GetUserByIdUserNotExists()
        {
            int nonExistentUserId = 99;
            mockUserData!.Setup(x => x.GetUserById(nonExistentUserId)).Returns((User)null);

            userLogic!.GetUserById(nonExistentUserId, testUserSession!.Token);
        }


        [TestMethod]
        public void GetUserByEmailOk()
        {
            mockUserData!.Setup(x => x.GetUserByEmail("mimail@gmail.com")).Returns(testUser!);
            userLogic!.GetUserByEmail("mimail@gmail.com");
            mockUserData.VerifyAll();
        }

        [TestMethod]
        public void GetLoggedUserById()
        {
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            userLogic!.GetUserById(testUser.Id, testUserSession.Token);
            mockUserData!.VerifyAll();
        }

        [TestMethod]
        public void GetUserByTokenOk()
        {
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserData!.Setup(x => x.GetUserById(testUserSession.Id)).Returns(testUser);
            userLogic!.GetUserByToken(testUserSession.Token);
            mockUserData!.VerifyAll();
            mockUserSessionData.VerifyAll();
        }

        [TestMethod]
        [ExpectedException(typeof(NotFoundException))]
        public void GetUserByTokenNotOk()
        {
            testUserSession!.UserId = 5;
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserData!.Setup(x => x.GetUserById(testUserSession.UserId)).Returns(nullUser);
            userLogic!.GetUserByToken(testUserSession.Token);
            mockUserData!.VerifyAll();
            mockUserSessionData.VerifyAll();
        }

        [TestMethod]
        public void GetLoggedUserByIdOk()
        {
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            userLogic!.GetUserById(testUser.Id, testUserSession.Token);
            mockUserData.VerifyAll();
        }

        [TestMethod]
        public void IsUserLoggedOk()
        {
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            bool isUserLogged = userLogic!.IsUserLogged(testUserSession.Token);
            mockUserSessionData!.VerifyAll();
            Assert.IsTrue(isUserLogged);
        }

        [TestMethod]
        public void DeleteUserOk()
        {
            testUser!.Id = 1;
            testUserSession!.UserId = 1;
            mockUserData!.Setup(x => x.DeleteUser(testUser));
            mockUserSessionData!.Setup(x => x.GetSessionByToken("abc12")).Returns(testUserSession);
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.DeleteUserActiveSessions(testUser.Id));
            userLogic!.DeleteUser(testUser.Id, "abc12");
            mockUserData.VerifyAll();
        }

        [ExpectedException(typeof(NotFoundException))]
        [TestMethod]
        public void DeleteUserIdNotOk()
        {
            testUser!.Id = 51;
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(nullUser);
            userLogic!.DeleteUser(testUser.Id, "abc123");
        }

        [ExpectedException(typeof(UserLogicException))]
        [TestMethod]
        public void DeleteUserNotLogged()
        {
            testUser.Id = 51;
            testUserSession.UserId = 34;
            testUser.Role = ERole.Client;
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserSessionData.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            mockUserData.Setup(x => x.GetUserById(testUserSession.UserId)).Returns(testUser);
            userLogic!.DeleteUser(testUser.Id, "abc12");
        }

        [TestMethod]
        public void UpdateUserOk()
        {
            testUser!.Id = 1;
            testUserSession!.UserId = 88;
            updateUserDTO!.Email = "unmail@gmail.com";
            mockUserData!.Setup(x => x.UpdateUser(It.IsAny<User>()));
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserData!.Setup(x => x.GetUserById(testUserSession.UserId)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            userLogic!.UpdateUser(testUser.Id, updateUserDTO!, testUserSession.Token);
            mockUserData.VerifyAll();
        }

        [ExpectedException(typeof(NotFoundException))]
        [TestMethod]
        public void UpdateUserNotOk()
        {
            testUser.Id = 1;
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(nullUser);
            userLogic!.UpdateUser(testUser.Id, updateUserDTO, testUserSession.Token);
        }

        [ExpectedException(typeof(UserLogicException))]
        [TestMethod]
        public void UpdateUserEmailFormatNotOk()
        {
            testUser!.Id = 9;
            testUserSession!.UserId = 11;
            updateUserDTO!.Email = "mailinvalido";
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserData!.Setup(x => x.GetUserById(testUserSession.UserId)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            userLogic!.UpdateUser(testUser.Id, updateUserDTO!, testUserSession.Token);
        }

        [ExpectedException(typeof(UserLogicException))]
        [TestMethod]
        public void UpdateNotLoggedUser()
        {
            testUser!.Id = 11;
            testUserSession!.UserId = 44;
            testUser.Role = ERole.Client;
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserData!.Setup(x => x.GetUserById(testUserSession.UserId)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);
            userLogic!.UpdateUser(testUser.Id, updateUserDTO, "abc12");
        }

        [TestMethod]
        [ExpectedException(typeof(UserLogicException))]
        public void UpdateUserRoleNotOk()
        {
            int userId = 1;
            string invalidRole = "InvalidRole";
            testUser!.Id = userId;
            testUser.Role = ERole.Client;
            testUserSession!.UserId = 88;
            updateUserDTO!.Role = invalidRole;

            mockUserData!.Setup(x => x.UpdateUser(It.IsAny<User>()));
            mockUserData!.Setup(x => x.GetUserById(testUser.Id)).Returns(testUser);
            mockUserData!.Setup(x => x.GetUserById(testUserSession.UserId)).Returns(testUser);
            mockUserSessionData!.Setup(x => x.GetSessionByToken(testUserSession.Token)).Returns(testUserSession);

            userLogic!.UpdateUser(userId, updateUserDTO!, testUserSession.Token);
            mockUserData.VerifyAll();
            mockUserSessionData.VerifyAll();
        }

        [TestMethod]
        public void ValidateRoleStringValid()
        {
            var userLogic = new UserLogic(mockUserData.Object, mockUserSessionData.Object);
            string validRole = "Administrator";

            userLogic.ValidateRoleString(validRole);
        }

        [TestMethod]
        [ExpectedException(typeof(UserLogicException))]
        public void ValidateRoleStringInvalid()
        {
            var userLogic = new UserLogic(mockUserData.Object, mockUserSessionData.Object);
            string invalidRole = "InvalidRole";

            userLogic.ValidateRoleString(invalidRole);
        }



    }
}