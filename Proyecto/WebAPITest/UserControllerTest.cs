using Domain.Classes;
using Domain.DTO;
using Domain.Enum;
using ECommerceWebApi.Controllers;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace WebAPITest
{
    [TestClass]
    public class UserControllerTest
    {
        private Mock<IUserLogic>? mockIUserLogic;
        private UserController? userController;
        private User? testUser;
        private IEnumerable<User>? usersList;
        private CreateUserRequestDTO? testUserDTO;
        private UserLoginDTO? testloginDTO;
        private UpdateUserDTO? updateUserDTO;

        [TestInitialize]
        public void InitTest()
        {
            mockIUserLogic = new Mock<IUserLogic>(MockBehavior.Strict);
            userController = new UserController(mockIUserLogic.Object);

            testUser = new User();
            testUser.Email = "elmail@gmail.com";
            testUser.Address = "bulevar 12";
            testUser.Role = ERole.Both;

            usersList = new List<User>() { testUser };
            testUserDTO = new CreateUserRequestDTO();
            testUserDTO.Email = testUser.Email;
            testUser.Address = testUser.Address;

            updateUserDTO = new UpdateUserDTO();
            updateUserDTO.Email = testUser.Email;
            updateUserDTO.Address = testUser.Address;
        }

        [TestMethod]
        public void AddUserOk()
        {
            mockIUserLogic!.Setup(x => x.AddUser(It.IsAny<CreateUserRequestDTO>())).Returns(testUser!.ToUserResponse());
            var result = userController!.CreateUser(testUserDTO!);
            OkObjectResult objectResult = result as OkObjectResult;
            var statusCorde = objectResult?.StatusCode;
        }

        [TestMethod]
        public void LoginUserOk()
        {
            string token = "abc12";
            mockIUserLogic!.Setup(x => x.UserLogin(It.IsAny<UserLoginDTO>())).Returns(token);
            ObjectResult result = (ObjectResult)userController!.LoginUser(testloginDTO);
            var statusCode = result?.StatusCode;

            mockIUserLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void LogoutUserOk()
        {
            string token = "abc12";
            mockIUserLogic!.Setup(x => x.LogoutUser(It.IsAny<string>()));
            var result = userController!.LogoutUser(token);
            var objectResult = result as OkResult;
            var statusCode = objectResult?.StatusCode;

            mockIUserLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void GetUsersOk()
        {
            string token = "abc12";
            List<UserResponseDTO> usersResponseList = new List<UserResponseDTO>();
            foreach (User user in usersList!)
            {
                usersResponseList.Add(user.ToUserResponse());
            }
            mockIUserLogic!.Setup(x => x.GetUsers(token)).Returns(usersResponseList);
            var result = userController!.GetUsers(token);
            OkObjectResult objectResult = result as OkObjectResult;
            var statusCorde = objectResult?.StatusCode;
        }

        [TestMethod]
        public void GetUserByIdOk()
        {
            int userId = 1;
            testUser!.Id = userId;
            mockIUserLogic!.Setup(x => x.GetUserById(userId, "123ab")).Returns(testUser!.ToUserResponse());
            var result = userController!.GetUserById(userId, "123ab");
            OkObjectResult objectResult = result as OkObjectResult;
            var statusCode = objectResult?.StatusCode;

            mockIUserLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void DeleteUserOk()
        {
            mockIUserLogic!.Setup(x => x.DeleteUser(It.IsAny<int>(), "abc12"));
            var result = userController!.DeleteUser(testUser.Id, "abc12");
            var objectResult = result as OkResult;
            var statusCode = objectResult?.StatusCode;

            mockIUserLogic.VerifyAll();
            Assert.AreEqual(200, statusCode);
        }

        [TestMethod]
        public void UpdateUserOK()
        {
            int userId = 1;
            mockIUserLogic!.Setup(u => u.UpdateUser(userId, It.IsAny<UpdateUserDTO>(), "abc12")).Returns(testUser.ToUserResponse());
            var result = userController!.UpdateUser(userId, updateUserDTO, "abc12");
            var objectResult = result as ObjectResult;
            var statusCode = objectResult.StatusCode;
            var body = objectResult.Value as UserResponseDTO;

            Assert.AreEqual(200, objectResult.StatusCode); ;
            Assert.IsTrue(testUser.ToUserResponse().Email.Equals(body.Email));
        }
    }
}