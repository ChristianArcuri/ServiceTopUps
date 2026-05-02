using FluentValidation.AspNetCore;
using Intermex.Online.Common.Services.Definitions.Extensions;
using Intermex.Online.Common.WebApi.IdentityServer.Authorization;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases.EstimatePrices;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServiceTopUps.WebApi.Controllers
{
    [ApiController]
    [Route("pricing")]
    [ClaimRequirement("TrustedDevice", "True")]
    public class PricingController : Controller
    {
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<PricingController> _logger;

        public PricingController(ILogger<PricingController> logger, IRequestDispatcher requestDispatcher)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
        }

        /// <summary>
        /// Estimate the price for a given product and send value
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Pricing information</returns>
        /// <response code="200">Pricing information</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpPost("estimate")]
        [ProducesResponseType(typeof(EstimatePricesQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> EstimatePrices([CustomizeValidator(Skip = true)][FromBody]EstimatePricesQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Getting top ups providers for request {request}");

            var result = await _requestDispatcher.Send<EstimatePricesQuery, EstimatePricesQueryResponse>(request);

            return result is null ? NoContent() : Ok(result);
        }
    }
}
