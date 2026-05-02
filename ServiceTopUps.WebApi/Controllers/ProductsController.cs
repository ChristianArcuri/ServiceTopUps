using FluentValidation.AspNetCore;
using Intermex.Online.Common.Services.Definitions.Extensions;
using Intermex.Online.Common.WebApi.IdentityServer.Authorization;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServiceTopUps.WebApi.Controllers
{
    [ApiController]
    [Route("Products")]
    [ClaimRequirement("TrustedDevice", "True")]
    public class ProductsController : Controller
    {
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ILogger<ProductsController> logger, IRequestDispatcher requestDispatcher)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
        }
        /// <summary>
        /// Get the available products for a given provider
        /// </summary>
        /// <param name="request"></param>
        /// <returns>List of available products</returns>
        /// <response code="200">List of available products</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [ProducesResponseType(typeof(ProductsQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> GetProducts([CustomizeValidator(Skip = true)][FromQuery] ProductsQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Getting top ups Products for request {request}");

            var result = await _requestDispatcher.Send<ProductsQuery, ProductsQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
    }
}
