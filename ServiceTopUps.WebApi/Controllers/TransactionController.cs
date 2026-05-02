using System;
using FluentValidation.AspNetCore;
using Intermex.Online.Common.Services.Definitions.Extensions;
using Intermex.Online.Common.WebApi.IdentityServer.Authorization;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Receipt;
using ServiceTopUps.Core.Application.UseCases.Transaction;
using ServiceTopUps.WebApi.Extensions;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServiceTopUps.WebApi.Controllers
{
    [ApiController]
    [Route("transaction")]
    [ClaimRequirement("TrustedDevice", "True")]
    public class TransactionController : Controller
	{
        private readonly IFeatureFlagService _featureFlagService;
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<ProvidersController> _logger;
        public TransactionController(ILogger<ProvidersController> logger, IRequestDispatcher requestDispatcher, IFeatureFlagService featureFlagService)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
            _featureFlagService = featureFlagService;
        }

        /// <summary>
        /// Send a top up
        /// </summary>
        /// <param name="request"></param>
        /// <returns>information about the sent topup</returns>
        /// <response code="200">information about the sent topup</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpPost]
        [ProducesResponseType(typeof(SendTransferCommandResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> SendTransfer([CustomizeValidator(Skip = true)][FromBody] SendTransferCommand request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Sending topup transfer: {request}");

            if (_featureFlagService.CheckFlag(FeatureFlags.EnableSkipThirdPartyServices))
            {
                request.SetSkipThirdPartyServicesFromHeaders(Request);
            }

            var result = await _requestDispatcher.Send<SendTransferCommand, SendTransferCommandResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }

        /// <summary>
        /// Get details of a top up
        /// </summary>
        /// <param name="request"></param>
        /// <returns>information about the topup</returns>
        /// <response code="200">information about the topup</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [ProducesResponseType(typeof(TransactionQueryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> GetTransaction([CustomizeValidator(Skip = true)][FromQuery] TransactionQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Getting topup transfer: {request}");

            var result = await _requestDispatcher.Send<TransactionQuery, TransactionQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }

        /// <summary>
        /// Get the receipt of a top up
        /// </summary>
        /// <param name="request"></param>
        /// <returns>html formatted receipt</returns>
        /// <response code="200">html formatted receipt</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [Route("receipt")]
        [Produces("text/html")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> GetReceipt([CustomizeValidator(Skip = true)][FromQuery] GetReceiptQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Getting receipt for request {request}");

            var result = await _requestDispatcher.Send<GetReceiptQuery, GetReceiptQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Content(result.Html, "text/html");
        }

        /// <summary>
        /// send the receipt of a top up by email
        /// </summary>
        /// <param name="request"></param>
        /// <returns>success</returns>
        /// <response code="200">success</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [Route("receipt/email")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> SendReceiptEmail([CustomizeValidator(Skip = true)][FromQuery] SendReceiptEmailQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Sending receipt for request {request}");
            if (_featureFlagService.CheckFlag(FeatureFlags.EnableSkipThirdPartyServices))
            {
                request.SetSkipThirdPartyServicesFromHeaders(Request);
            }

            var result = await _requestDispatcher.Send<SendReceiptEmailQuery, SendReceiptEmailQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
        /// <summary>
        /// check if an user has topups already
        /// </summary>
        /// <param name="request"></param>
        /// <returns>true or false</returns>
        /// <response code="200">true or false</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpGet]
        [Route("hasprevioustopup")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> HasPreviousTopUp([CustomizeValidator(Skip = true)][FromQuery] HasPreviousTopUpQuery request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"Checking if the user has previous topups {request}");

            var result = await _requestDispatcher.Send<HasPreviousTopUpQuery, HasPreviousTopUpQueryResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
    }
}

