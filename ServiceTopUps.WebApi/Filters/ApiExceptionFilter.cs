using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.WebApi.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;

namespace ServiceTopUps.WebApi.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            string message = String.Empty;

            var exceptionType = context.Exception.GetType();
            if (exceptionType == typeof(UnauthorizedAccessException))
            {
                message = "Unauthorized Access";
                status = HttpStatusCode.Unauthorized;
            }
            else if (exceptionType == typeof(NotImplementedException))
            {
                message = "A server error occurred.";
                status = HttpStatusCode.NotImplemented;
            }
            else if (exceptionType == typeof(RequestValidationException))
            {
                var path = GetAbsolutePath(((DefaultHttpContext)context.HttpContext).Request);
                var errors = (context.Exception as RequestValidationException).Errors;
                var errorResponse = new ValidationError() { Message = $"Request: {path} contains validation Errors", Errors = errors };
                message = JsonConvert.SerializeObject(errorResponse, new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                });
                status = HttpStatusCode.BadRequest;
            }
            else if (exceptionType == typeof(StoredProcedureException))
            {
                message = (context.Exception as StoredProcedureException).Message;
                status = HttpStatusCode.InternalServerError;
            }
            else
            {
                message = context.Exception.Message;
                status = HttpStatusCode.NotFound;
            }
            context.ExceptionHandled = true;

            HttpResponse response = context.HttpContext.Response;
            response.StatusCode = (int)status;
            response.ContentType = "application/json";
            response.WriteAsync(message);
        }

        public string GetAbsolutePath(HttpRequest request)
        {
            return $"{request.Path}{request.QueryString}";
        }
    }
}
