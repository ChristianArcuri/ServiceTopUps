using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace ServiceTopUps.WebApi.Controllers.Shared
{
    /// <summary>
    /// A base controller for web api endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class BaseApiController : Controller
    {
    }
}
