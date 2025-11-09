using Data;
using Domain.DTO;
using Domain.Enum;
using ECommerceWebApi.Filters;
using Exceptions;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApi.Controllers
{
    [ApiController]
    [ExceptionControl]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private IUserLogic iUserLogic;
        public UserController(IUserLogic iUserLogic)
        {
            this.iUserLogic = iUserLogic;
        }
        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserRequestDTO userDTO)
        {
            try
            {
                return Ok(iUserLogic.AddUser(userDTO));
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }
        [HttpDelete("{id:int}")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Both })]
        public IActionResult DeleteUser([FromRoute] int id, [FromHeader] string token)
        {
            try
            {
                iUserLogic.DeleteUser(id, token);
                return Ok();
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
            
        }

        [HttpGet("{id:int}")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Both })]
        public IActionResult GetUserById([FromRoute] int id, [FromHeader] string? token)
        {
            try
            {
                return Ok(iUserLogic.GetUserById(id, token));
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpGet("token")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Client, ERole.Both })]
        public IActionResult GetUserByToken([FromHeader] string? token)
        {
            try
            {
                return Ok(iUserLogic.GetUserByToken(token));
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }


        [HttpGet]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Both })]
        public IActionResult GetUsers([FromHeader] string token)
        {
            try
            {
                return Ok(iUserLogic.GetUsers(token));
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpPost("session")]
        public IActionResult LoginUser([FromBody] UserLoginDTO userLoginDto)
        {
            try
            {
                return Ok(iUserLogic.UserLogin(userLoginDto));
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }

        }

        [HttpDelete("session")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Client, ERole.Both })]
        public IActionResult LogoutUser([FromHeader] string token)
        {
            try
            {
                iUserLogic.LogoutUser(token);
                return Ok();
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpPut("{id:int}")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Both })]
        public IActionResult UpdateUser([FromRoute] int id, [FromBody] UpdateUserDTO userDto, [FromHeader] string token)
        {
            try
            {
                return Ok(iUserLogic.UpdateUser(id, userDto, token));
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        private IActionResult StatusCodeFromException(Exception ex)
        {
            int statusCode = 500;

            if (ex is DuplicateInputException)
            {
                statusCode = 409;
            }
            else if (ex is NotFoundException)
            {
                statusCode = 404;
            }
            else if (ex is UserLogicException || ex is PurchaseLogicException)
            {
                statusCode = 400;
            }

            var response = new ResponseMessageDTO
            {
                StatusCode = statusCode,
                Success = false,
                Message = ex.Message,
            };

            return new ObjectResult(response)
            {
                StatusCode = statusCode,
            };
        }
    }
}