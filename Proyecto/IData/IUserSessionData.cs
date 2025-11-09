using Domain.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IData
{
    public interface IUserSessionData
    {
        void DeleteUserActiveSessions(int userId);
        UserSession GetSessionByToken(string token);
        void LoginUser(UserSession userSession);
        void LogoutUser(UserSession userSession);
    }
}
