using System;
using FluentValidation.AspNetCore;
using Intermex.Online.Common.Services.Definitions.Extensions;
using Intermex.Online.Common.WebApi.IdentityServer.Authorization;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Recipient;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServiceTopUps.WebApi.Controllers
{
    [ApiController]
    [Route("Recipient")]
    [ClaimRequirement("TrustedDevice", "True")]
    public class RecipientController : Controller
	{
        private readonly IRequestDispatcher _requestDispatcher;
        private readonly ILogger<RecipientController> _logger;
        public RecipientController(ILogger<RecipientController> logger, IRequestDispatcher requestDispatcher)
        {
            _logger = logger;
            _requestDispatcher = requestDispatcher;
        }
        /// <summary>
        /// Insert a new receiver for topups
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Receiver Id</returns>
        /// <response code="200">Receiver id</response>
        /// <response code="400">If request is invalid</response>  
        /// <response code="403">If user is unauthorized (forbidden)</response>  
        /// <response code="412">If a precondition is missing in order to continue</response> 
        [HttpPost]
        [ProducesResponseType(typeof(SaveRecipientResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status412PreconditionFailed)]
        public async Task<IActionResult> SaveRecipient([CustomizeValidator(Skip = true)][FromBody] SaveRecipientCommand request)
        {
            request.SetValuesFromHeader(Request);

            _logger.LogInformation($"saving recipient for request {request}");

            var result = await _requestDispatcher.Send<SaveRecipientCommand, SaveRecipientResponse>(request);

            return result is null ? NoContent() : (IActionResult)Ok(result);
        }
    }
}

