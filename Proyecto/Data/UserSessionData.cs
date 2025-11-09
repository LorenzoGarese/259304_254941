using Data.Context;
using Domain.Classes;
using IData;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Data
{
    public class UserSessionData : IUserSessionData
    {
        private ECommerceContext eCommerceContext;

        public UserSessionData(ECommerceContext context)
        {
            this.eCommerceContext = context;
        }

        public UserSession GetSessionByToken(string token)
        {
            return eCommerceContext.UserSessions.Where<UserSession>(userSession => userSession.Token == token).AsNoTracking().FirstOrDefault();

        }

        public void LoginUser(UserSession userSession)
        {
            eCommerceContext.UserSessions.Add(userSession);
            eCommerceContext.SaveChanges();
        }

        public void LogoutUser(UserSession userSession)
        {
            eCommerceContext.UserSessions.Remove(userSession);
            eCommerceContext.SaveChanges();
        }

        public void DeleteUserActiveSessions(int userId)
        {
            var userSessionToRemove = eCommerceContext.UserSessions.Where(c => c.UserId == userId);
            eCommerceContext.UserSessions.RemoveRange(userSessionToRemove);
            eCommerceContext.SaveChanges();
        }
    }
}
