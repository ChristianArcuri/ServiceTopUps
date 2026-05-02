using System;
using FluentValidation;
using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using Intermex.Online.Common.Services.Definitions.Models;
using Intermex.Online.Common.Services.Definitions.Validation;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Extensions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Extensions;

namespace ServiceTopUps.Core.Application.UseCases.Location
{
    public class LocationQueryHandler : IRequestHandler<LocationQuery, LocationResponse>
    {
        private ILoggerService _logger;
        private ILocationService _locationService;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;
        public async Task<LocationResponse> Handle(LocationQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);

            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            var locationHash = await _locationService.GetLocationHashAsync(request.GetPartnerId(), request.GetChannelId(), request.IpAddress, request.RequestIpAddress, request.Latitude, request.Longitude, request.SkipThirdPartyServices);
            if (locationHash is not null && !string.IsNullOrEmpty(locationHash.Hash))
            {
                var location = await _locationService.GetLocationAsync(request.GetPartnerId(), request.GetChannelId(), locationHash.Hash);
                if (location is not null)
                {
                    return new LocationResponse()
                    {
                        IsAvailable = location.IsLocationAvailable,
                        Hash = locationHash.Hash
                    };
                }
            }
            return new LocationResponse();
        }
            
        private async Task LoadServices(LocationQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _locationService = serviceFactory.GetInstance<ILocationService>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(LocationQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new LocationQueryValidator(_webAgentPartners, _switchChannels);
            var validationResults = validator.Validate(request);

            if (!validationResults.IsValid)
                failures = validationResults.Errors.ToList();

            if (failures.Any())
            {
                var message = _logger.LogValidationErrors(request, failures);
                failures.MapApiMessages(_apiMessages, _logger);
                throw new RequestValidationException(message, failures);
            }
        }
        private async Task LoadPartnersAndSwitchChannels(LocationQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }
}
public class LocationQuery : RequestBase, IRequest<LocationResponse>
{
    public string? IpAddress { set; get; }
    public string? RequestIpAddress { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool SkipThirdPartyServices { get; set; }

    public override string ToString()
    {
        return $"IpAddress: {IpAddress}";
    }
}

public class LocationQueryValidator : RequestBaseValidation<LocationQuery>
{
    public LocationQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
    {
        RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);

        RuleFor(x => x.IpAddress)
                .Cascade(CascadeMode.StopOnFirstFailure)
                .NotEmpty().WithMessage(ErrorMessages.IpInvalid)
                .Matches(AppConstants.Regex.Ipv6).WithMessage(ErrorMessages.IpInvalid);
        RuleFor(x => x.Latitude)
            .Cascade(CascadeMode.StopOnFirstFailure)
            .NotNull().When(x => x.Longitude != null).WithMessage(ErrorMessages.LatitudeInvalid)
            .Null().When(x => x.Longitude is null).WithMessage(ErrorMessages.LatitudeInvalid);
        RuleFor(x => x.Longitude)
            .Cascade(CascadeMode.StopOnFirstFailure)
            .NotNull().When(x => x.Latitude != null).WithMessage(ErrorMessages.LongitudeInvalid)
            .Null().When(x => x.Latitude is null).WithMessage(ErrorMessages.LongitudeInvalid);

        When(x => x.Longitude != null && x.Latitude != null, () =>
        {
            RuleFor(x => x.Latitude)
               .Cascade(CascadeMode.StopOnFirstFailure)
               .LatitudeValidation();
            RuleFor(x => x.Longitude)
               .Cascade(CascadeMode.StopOnFirstFailure)
               .LongitudeValidation();
        });

    }
}

