using System;
using Azure.Core;
using FluentValidation.AspNetCore;
using Intermex.Online.Common.Services.Definitions.Extensions;
using Intermex.Online.Common.WebApi.IdentityServer.Authorization;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using ServiceTopUps.WebApi.Extensions;

namespace ServiceTopUps.WebApi.Controllers
{
    [ApiController]
    public class LocationController : Controller
    {
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<PricingController> _logger;
        public LocationController(ILogger<PricingController> logger, IRequestDispatcher requestDispatcher)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
        }

        /// <summary>
        /// Validate if topups is available for given parameters
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Location Info</returns>
        /// <response code="200">Location Info</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpPost]
        [Route("IsAvailable")]
        [ProducesResponseType(typeof(LocationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> Location([CustomizeValidator(Skip = true)][FromBody] LocationRequest request)
        {
            var command = new LocationQuery() { SkipThirdPartyServices = HttpContext.GetBooleanHeader(AppConstants.SkipThirdPartyServices), IpAddress = HttpContext.GetRequestIpAddress(true),RequestIpAddress = request.IpAddress, Latitude = request.Latitude, Longitude = request.Longitude };
            command.SetValuesFromHeader(Request);

            var result = await _requestDispatcher.Send<LocationQuery, LocationResponse>(command);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
    }
}

