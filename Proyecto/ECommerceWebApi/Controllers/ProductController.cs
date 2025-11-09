using BusinessLogic.ClassLogic;
using Data;
using Domain.DTO;
using ECommerceWebApi.Filters;
using Exceptions;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceWebApi.Controllers
{
    [ApiController]
    [ExceptionControl]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private IProductLogic iProductLogic;

        public ProductController(IProductLogic iProductLogic)
        {
            this.iProductLogic = iProductLogic;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            try
            {
                return Ok(iProductLogic.GetProducts());
            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpGet("filtered")]
        public IActionResult GetProductsFilteredByText([FromQuery] ProductFilterDTO? productFilterDTO)
        {
            try
            {
                return Ok(iProductLogic.GetProductsFilteredByText(productFilterDTO));

            }
            catch (Exception ex)
            {

                return StatusCodeFromException(ex);
            }
        }

        [HttpGet("{productId:int}")]
        public IActionResult GetProductDetails(int productId)
        {
            try
            {
                return Ok(iProductLogic.GetProductById(productId));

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
