using Domain.Enum;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ECommerceWebApi.Filters
{
    public class RoleControl : Attribute, IAuthorizationFilter
    {
        private IUserLogic iUserLogic;
        private readonly ERole[] roles;

        public RoleControl(ERole[] roles)
        {
            this.roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            iUserLogic = context.HttpContext.RequestServices.GetService<IUserLogic>();
            string token = context.HttpContext.Request.Headers["token"];

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 401,
                    Content = "Token is missing"
                };
            }else if(!iUserLogic.IsUserLogged(token))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 403,
                    Content = "User is not logged in"
                };
            }
            else if (!roles.Contains(iUserLogic.GetUserByToken(token).Role))
            {
                context.Result = new ContentResult()
                {
                    StatusCode = 405,
                    Content = "User does not have permission to access this method"
                };
            }

        }
    }
}
