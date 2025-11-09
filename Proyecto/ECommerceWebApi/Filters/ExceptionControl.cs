using Domain.DTO;
using Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ECommerceWebApi.Filters
{
    public class ExceptionControl : Attribute, IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            int statusCode = 500;

            ResponseMessageDTO response = new ResponseMessageDTO()
            {
                StatusCode = statusCode,
                Success = false,
                Message = context.Exception.Message,
            };

            if (context.Exception is DuplicateInputException)
            {
                statusCode = 409;
            }
            else if (context.Exception is NotFoundException)
            {
                statusCode = 404;
            }
            else if (context.Exception is UserLogicException ||
                context.Exception is PurchaseLogicException)
            {

                statusCode = 400;
            }

            context.Result = new ObjectResult(response)
            {
                StatusCode = statusCode,
            };
        }
    }
}
