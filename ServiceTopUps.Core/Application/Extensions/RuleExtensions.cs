using System.Text.RegularExpressions;
using FluentValidation;
using Intermex.Online.Common.Services.Definitions.Constants;
using Intermex.Online.Common.Services.Definitions.Models;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Core.Application.Extensions
{
    public static class RuleExtensions
    {

        public static IRuleBuilderOptions<T, RequestBase> PartnerIdAndChannelIdValidation<T>(this IRuleBuilder<T, RequestBase> ruleBuilder, IEnumerable<WebAgentPartner> partnerList, IEnumerable<SwitchChannel> ChannelList)
        {
            return (IRuleBuilderOptions<T, RequestBase>)ruleBuilder.Custom((rootObject, context) =>
            {
                if (!partnerList.Any(x => x.PartnerId == rootObject.GetPartnerId()))
                {
                    context.AddFailure(Common.AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid);
                }
                else
                {
                    if (!ChannelList.Any(x => x.PartnerId == rootObject.GetPartnerId() && x.ChannelId == rootObject.GetChannelId()))
                    {
                        context.AddFailure(Common.AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid);
                    }
                }
            });
        }
        public static IRuleBuilderOptions<T, decimal?> IsLatitudeOk<T>(this IRuleBuilder<T, decimal?> rule, string errorMessage)
        {
            return (IRuleBuilderOptions<T, decimal?>)rule.Custom((obj, context) =>
            {
                if (!string.IsNullOrEmpty(obj.ToString()))
                {
                    Match match = Regex.Match(obj.ToString(), AppConstants.Regex.Latitude);
                    if (!match.Success)
                        context.AddFailure(errorMessage);
                }
            });
        }

        public static IRuleBuilderOptions<T, decimal?> IsLongitudeOk<T>(this IRuleBuilder<T, decimal?> rule, string errorMessage)
        {
            return (IRuleBuilderOptions<T, decimal?>)rule.Custom((obj, context) =>
            {
                if (!string.IsNullOrEmpty(obj.ToString()))
                {
                    Match match = Regex.Match(obj.ToString(), AppConstants.Regex.Longitude);
                    if (!match.Success)
                        context.AddFailure(errorMessage);
                }
            });
        }

        public static IRuleBuilderOptions<T, decimal?> LatitudeValidation<T>(this IRuleBuilder<T, decimal?> rule)
        {
            return rule
               .IsLatitudeOk(ErrorMessages.LatitudeInvalid);
        }

        public static IRuleBuilderOptions<T, decimal?> LongitudeValidation<T>(this IRuleBuilder<T, decimal?> rule)
        {
            return rule
               .IsLongitudeOk(ErrorMessages.LongitudeInvalid);
        }
        public static IRuleBuilderOptions<T, string> NameValidation<T>(this IRuleBuilder<T, string> rule, string message1, string message2, string message3)
        {
            return rule
                .NotEmpty().WithMessage(message1)
                .MaximumLength(FieldMaxLengthConstraints.Name).WithMessage(message2)
                .IsOnlyLettersAndWhiteSpaces(message3);
        }

        public static IRuleBuilderOptions<T, string> IsOnlyLettersAndWhiteSpaces<T>(this IRuleBuilder<T, string> rule, string errorMessage)
        {
            return (IRuleBuilderOptions<T, string>)rule.Custom((obj, context) =>
            {
                if (!string.IsNullOrEmpty(obj))
                {
                    Match match = Regex.Match(obj, RegexConstants.LettersAndWhiteSpaces);
                    if (!match.Success)
                        context.AddFailure(errorMessage);
                }
            });
        }
    }
    public static class FieldMaxLengthConstraints
    {
        public const int Email = 50;
        public const int Phone = 20;
        public const int Name = 50;
    }
}
