using AutoMapper;
using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using Intermex.Online.Common.Services.Definitions.Models;
using Intermex.Online.Common.Services.Definitions.Validation;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Extensions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Extensions;

namespace ServiceTopUps.Core.Application.Use_Cases.Countries
{
    public class GetCountriesQueryHandler : IRequestHandler<GetCountriesQuery, GetCountriesQueryResponse>
    {
        private ILoggerService _logger;
        private IUnitOfWork _unitOfWork;
        private IMapper _mapper;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        public async Task<GetCountriesQueryResponse> Handle(GetCountriesQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);
            await LoadPartnersAndSwitchChannels(request);
            ValidateRequest(request);
            GetCountriesQueryResponse response = new();

            var countries = await _unitOfWork.CountriesRepository.GetCountriesWithAdditionalidiAsync();
            response.CountryResponse = _mapper.Map<IEnumerable<CountryResponse>>(countries);

            return response;
        }

        private async Task LoadServices(GetCountriesQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _mapper = serviceFactory.GetInstance<IMapper>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(GetCountriesQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new GetCountriesQueryValidator(_webAgentPartners, _switchChannels);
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
        private async Task LoadPartnersAndSwitchChannels(GetCountriesQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }

    public class GetCountriesQuery : RequestBase, IRequest<GetCountriesQueryResponse>
    {
    }

    public class GetCountriesQueryValidator : RequestBaseValidation<GetCountriesQuery>
    {
        public GetCountriesQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
        }
    }

}
