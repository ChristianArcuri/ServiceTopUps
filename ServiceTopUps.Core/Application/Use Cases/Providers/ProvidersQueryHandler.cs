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

namespace ServiceTopUps.Core.Application.Use_Cases
{
    public class ProvidersQueryHandler : IRequestHandler<ProvidersQuery, ProvidersQueryResponse>
    {
        private ILoggerService _logger;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IUnitOfWork _unitOfWork;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        public async Task<ProvidersQueryResponse> Handle(ProvidersQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);

            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            ProvidersQueryResponse response = new();
            var providers = await _unitOfWork.ProvidersRepository.GetByCountryAsync(request.CountryIso);

            response.Providers = providers;

            return response;
        }

        private async Task LoadServices(ProvidersQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(ProvidersQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new ProvidersQueryValidator(_webAgentPartners, _switchChannels);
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
        private async Task LoadPartnersAndSwitchChannels(ProvidersQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }

    public class ProvidersQuery : RequestBase, IRequest<ProvidersQueryResponse>
    {
        public string CountryIso { get; set; }
        public string? AccountNumber { get; set; }
    }

    public class ProvidersQueryValidator : RequestBaseValidation<ProvidersQuery>
    {
        public ProvidersQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.CountryIso).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(ErrorMessages.CountryIsoRequired);
        }
    }
}
