using BusinessLogic.ClassLogic;
using Data;
using Domain.Classes;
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
    public class PurchaseController : ControllerBase
    {
        private IPurchaseLogic iPurchaseLogic;

        public PurchaseController(IPurchaseLogic iPurchaseLogic)
        {
            this.iPurchaseLogic = iPurchaseLogic;
        }

        [HttpPost]
        [RoleControl(new ERole[] { ERole.Client, ERole.Both })]
        public IActionResult CreatePurchase([FromBody] CreatePurchaseRequestDTO purchaseDTO, [FromHeader] string token)
        {
            try
            {
                return Ok(iPurchaseLogic.AddPurchase(purchaseDTO, token));

            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpGet]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Both })]
        public IActionResult GetPurchases([FromHeader] string token)
        {
            try
            {
                return Ok(iPurchaseLogic.GetPurchases(token));

            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpGet("{id:int}")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Client, ERole.Both })]
        public IActionResult GetPurchaseById([FromRoute] int purchaseId)
        {
            try
            {
                return Ok(iPurchaseLogic.GetPurchaseById(purchaseId));

            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpDelete("{id:int}")]
        [RoleControl(new ERole[] { ERole.Administrator, ERole.Both })]
        public IActionResult DeletePurchase([FromRoute] int id)
        {
            try
            {
                iPurchaseLogic.DeletePurchaseById(id);
                return Ok();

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

