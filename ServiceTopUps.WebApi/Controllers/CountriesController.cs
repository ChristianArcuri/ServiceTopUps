using Intermex.Online.Common.Services.Definitions.Extensions;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases.Countries;
using ServiceTopUps.WebApi.Models;
using ServiceTopUps.WebApi.Controllers.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ServiceTopUps.WebApi.Controllers
{
    /// <summary>
    /// Countries controller.
    /// </summary>
    public class CountriesController : BaseApiController
    {
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<CountriesController> _logger;

        public CountriesController(ILogger<CountriesController> logger, IRequestDispatcher requestDispatcher)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
        }

        /// <summary>
        /// Gets all countries with their additional dialing information
        /// </summary>
        /// <returns>A List of CountryResponse</returns>
        /// <response code="200">Returns 200 even if the result is an empty list.</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>
        [HttpGet]
        //[ClaimRequirement("TrustedDevice", "True")]
        [ProducesResponseType(typeof(GetCountriesQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetCountries()
        {
            var request = new GetCountriesQuery();
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Get top ups countries for request {request}");

            var result = await _requestDispatcher.Send<GetCountriesQuery, GetCountriesQueryResponse>(request);

            return result is null ? NoContent() : Ok(result);
        }
    }
}
