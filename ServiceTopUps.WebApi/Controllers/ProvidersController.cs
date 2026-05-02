using FluentValidation.AspNetCore;
using Intermex.Online.Common.Services.Definitions.Extensions;
using Intermex.Online.Common.WebApi.IdentityServer.Authorization;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases;
using ServiceTopUps.Core.Application.UseCases.Products;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServiceTopUps.WebApi.Controllers
{
    [ApiController]
    [Route("providers")]
    [ClaimRequirement("TrustedDevice","True")]
    public class ProvidersController : Controller
    {
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<ProvidersController> _logger;

        public ProvidersController(ILogger<ProvidersController> logger, IRequestDispatcher requestDispatcher)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
        }
        /// <summary>
        /// Get all the providers available per country
        /// </summary>
        /// <param name="request"></param>
        /// <returns>List of providers</returns>
        /// <response code="200">List of providers</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [ProducesResponseType(typeof(ProvidersQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> GetProviders([CustomizeValidator(Skip = true)][FromQuery] ProvidersQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Getting top ups providers for request {request}");

            var result = await _requestDispatcher.Send<ProvidersQuery, ProvidersQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
        /// <summary>
        /// Get the recommended providers for a given phone number
        /// </summary>
        /// <param name="request"></param>
        /// <returns>List of reccomended providers</returns>
        /// <response code="200">List of providers</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [Route("Recommended")]
        [ProducesResponseType(typeof(RecommendedProvidersQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> GetProviders([CustomizeValidator(Skip = true)][FromQuery] RecommendedProvidersQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Getting top ups recommended providers for request {request}");

            var result = await _requestDispatcher.Send<RecommendedProvidersQuery, RecommendedProvidersQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
    }
}
