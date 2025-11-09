using Domain.Classes;
using Domain.DTO;
using Domain.Enum;
using Exceptions;
using IBusinessLogic;
using IData;
using System.Text.RegularExpressions;

namespace BusinessLogic.ClassLogic
{
    public class UserLogic : IUserLogic
    {
        private readonly IUserData iUserData;
        private readonly IUserSessionData iUserSessionData;
        private static Regex emailRegex = new Regex("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+.[a-zA-Z]{2,}$");

        public UserLogic(IUserData iUserData, IUserSessionData iUserSessionData)
        {
            this.iUserData = iUserData;
            this.iUserSessionData = iUserSessionData;
        }

        public UserResponseDTO AddUser(CreateUserRequestDTO userRequestDTO)
        {
            ValidateRoleString(userRequestDTO.Role);
            User user = userRequestDTO.ToEntityUser();
            user.Role = GetERoleByString(userRequestDTO.Role);
            validateUser(user!);
            iUserData.AddUser(user);

            UserResponseDTO userResponse = user.ToUserResponse();
            userResponse.Id = user.Id;
            return userResponse;
        }

        private void validateUser(User user)
        {
            isValidEmail(user.Email);
            ValidateRoleString(user.Role.ToString());
        }

        private bool isValidEmail(string email)
        {
            if (!emailRegex.IsMatch(email) || string.IsNullOrEmpty(email))
            {
                throw new UserLogicException("Email format is incorrect");
            }
            userNotUnique(email);

            return true;
        }

        private bool userNotUnique(string email)
        {
            if (GetUserByEmail(email) != null)
            {
                throw new DuplicateInputException("This email already exists");
            }
            return true;
        }

        public IEnumerable<UserResponseDTO> GetUsers(string token)
        {
            UserSession actualUserSession = iUserSessionData.GetSessionByToken(token);
            if (iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Administrator && iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Both)
            {
                throw new UserLogicException("You must be an Administrator to view registered users");
            }
            IEnumerable<User>? users = iUserData.GetUsers();
            List<UserResponseDTO> listResult = new List<UserResponseDTO>();
            foreach (User user in users)
            {
                listResult.Add(user.ToUserResponse());
            }
            return listResult;
        }

        public User GetUserByEmail(string email)
        {
            return iUserData.GetUserByEmail(email);
        }


        public UserResponseDTO GetUserById(int userId, string? token)
        {
            User user = iUserData.GetUserById(userId);

            if (user == null)
            {
                throw new NotFoundException("User does not exist");
            }
            UserResponseDTO userResponseDTO = user.ToUserResponse();
            return userResponseDTO;
        }

        public string UserLogin(UserLoginDTO userLoginDTO)
        {
            User user = validateLogin(userLoginDTO);
            string token = Guid.NewGuid().ToString().Substring(0, 5);
            UserSession userSession = new UserSession();
            userSession.UserId = user.Id;
            userSession.Token = token;

            iUserSessionData.LoginUser(userSession);
            return token;
        }

        private User validateLogin(UserLoginDTO userLoginDTO)
        {
            User user = GetUserByEmail(userLoginDTO.Email);
            if (user == null)
            {
                throw new NotFoundException("Email does not exist");
            }
            return user;
        }

        public bool IsUserLogged(string token)
        {
            return iUserSessionData.GetSessionByToken(token) != null;
        }

        public User GetUserByToken(string token)
        {
            int userId = iUserSessionData.GetSessionByToken(token).UserId;
            User user = iUserData.GetUserById(userId);
            if (user == null)
            {
                throw new NotFoundException("User does not exist");
            }
            return user;
        }

        public void DeleteUser(int userId, string token)
        {
            User user = iUserData.GetUserById(userId);

            if (user == null)
            {
                throw new NotFoundException("User does not exist");
            }
            if (iUserSessionData.GetSessionByToken(token).UserId != userId && GetUserByToken(token).Role == ERole.Client)
            {
                throw new UserLogicException("You must be an Administrator to delete this user");
            }
            iUserData.DeleteUser(user);
        }

        public void LogoutUser(string token)
        {
            UserSession userSession = iUserSessionData.GetSessionByToken(token);
            iUserSessionData.LogoutUser(userSession);
        }

        public UserResponseDTO UpdateUser(int idUser, UpdateUserDTO userToUpdate, string token)
        {
            User user = iUserData.GetUserById(idUser);
            if (user == null)
            {
                throw new NotFoundException("User does not exist");
            }
            UserSession actualUserSession = iUserSessionData.GetSessionByToken(token);
            if (actualUserSession.UserId != idUser && iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Administrator && iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Both)
            {
                throw new UserLogicException("You must be an Administrator to modify users");
            }
            validateUserToUpdate(user, userToUpdate);
            User entityUser = userToUpdate.ToUserEntity();
            entityUser.Id = idUser;
            if (userToUpdate.Role != null)
            {
                entityUser.Role = GetERoleByString(userToUpdate.Role);
            }
            else
            {
                entityUser.Role = user.Role;
            }
            iUserData.UpdateUser(entityUser);

            return entityUser.ToUserResponse();
        }

        private ERole GetERoleByString(string role)
        {
            Enum.TryParse<ERole>(role, true, out var responseRole);
            return responseRole;
        }


        private void validateUserToUpdate(User user, UpdateUserDTO userToUpdate)
        {
            userToUpdate.Email = string.IsNullOrEmpty(userToUpdate.Email) ? user.Email : userToUpdate.Email;
            userToUpdate.Address = string.IsNullOrEmpty(userToUpdate.Address) ? user.Address : userToUpdate.Address;
            userToUpdate.Role = string.IsNullOrEmpty(userToUpdate.Role) ? user.Role.ToString() : userToUpdate.Role;
            if (!string.IsNullOrWhiteSpace(userToUpdate.Email) && userToUpdate.Email != user.Email)
            {
                this.isValidEmail(userToUpdate.Email);
            }
            else
            {
                userToUpdate.Email = user.Email;
            }
            if (string.IsNullOrWhiteSpace(userToUpdate.Address) || userToUpdate.Address == user.Address)
            {
                userToUpdate.Address = user.Address;
            }
        }

        public void ValidateRoleString(string role)
        {
            if (!role.ToLower().Equals("administrator") && !role.ToLower().Equals("client") && !role.ToLower().Equals("both"))
            {
                throw new UserLogicException("Select a valid role");
            }
        }
    }

}