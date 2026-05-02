using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServiceTopUps.Core.Application.Extensions
{
    public static class ValidationFailuresExtension
    {
        public static string ToJsonString(this IEnumerable<ValidationFailure> failures)
        {
            var sb = new StringBuilder();
            sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        public static IDictionary<string, IEnumerable<string>> ToDictionary(this IEnumerable<ValidationFailure> failures)
        {
            var errors = new Dictionary<string, IEnumerable<string>>();
            var gpErrors = failures.GroupBy(ve => ve.PropertyName);
            foreach (var er in gpErrors)
                errors.Add(er.Key, er.Select(ve => ve.ErrorMessage).ToList());
            return errors;
        }

        public static string ToErrorString(this IEnumerable<ValidationFailure> failures)
        {
            var gpErrors = failures.GroupBy(ve => ve.PropertyName);
            var sb = new StringBuilder();
            sb.AppendLine(JsonConvert.SerializeObject(failures.ToDictionary()));
            return sb.ToString();
        }
        public static void MapApiMessages(this IEnumerable<ValidationFailure> failures, IEnumerable<WebApiMessage> _apiMessages, Online.Common.Services.Definitions.Contracts.ILoggerService _logger)
        {
            foreach (var failure in failures)
            {
                var apiMessage = _apiMessages.FirstOrDefault(m => m.IsActive && m.MessageKey == failure.ErrorMessage);
                if (apiMessage == null)
                    _logger.Error($"Error Message missing for {failure.ErrorMessage}.", failure.ErrorMessage);
                else
                    failure.ErrorMessage = apiMessage.MessageDescription;
            }
        }
    }
}
