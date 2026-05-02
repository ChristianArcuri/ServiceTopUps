using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Extensions;
using ServiceTopUps.Core.Application.Request;
using System;
using System.Collections.Generic;

namespace ServiceTopUps.Core.Extensions
{
    public static class LoggerServiceExtensions
    {
        public static string LogValidationErrors<T>(this ILoggerService logger, IRequest<T> request, IEnumerable<ValidationFailure> validationErrors)
        {
            var requestName = request.GetType().Name;
            var errors = validationErrors.ToErrorString();
            var message = $"Request : {requestName}, contains validation Errors: {errors}";
            logger.Error(message, errors);
            return message;
        }

        public static string LogRequestException<T>(this ILoggerService logger, IRequest<T> request, Exception ex, bool logValidationException = false)
        {
            if (((logValidationException) || !(ex is RequestValidationException)) && logger != null)
            {
                var requestName = request.GetType().Name;
                var message = $"{requestName} Error: {ex.ToString()}";
                logger.Error(message, request);
                return message;
            }
            return null;
        }
    }
}
