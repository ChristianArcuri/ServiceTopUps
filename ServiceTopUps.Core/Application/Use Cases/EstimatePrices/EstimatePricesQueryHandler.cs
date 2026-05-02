using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using Intermex.Online.Common.Services.Definitions.Models;
using Intermex.Online.Common.Services.Definitions.Validation;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Extensions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Extensions;

namespace ServiceTopUps.Core.Application.Use_Cases.EstimatePrices
{
    public class EstimatePricesQueryHandler : IRequestHandler<EstimatePricesQuery, EstimatePricesQueryResponse>
    {
        private IMapper _mapper;
        private ILoggerService _logger;
        private ITopUpsService _topUpsService;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        public async Task<EstimatePricesQueryResponse> Handle(EstimatePricesQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);

            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            var result = await _topUpsService.EstimatePriceAsync(request);
            return _mapper.Map<EstimatePricesQueryResponse>(result);
        }
        private async Task LoadServices(EstimatePricesQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _mapper = serviceFactory.GetInstance<IMapper>();
            _topUpsService = serviceFactory.GetInstance<ITopUpsService>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(EstimatePricesQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new EstimatePriceQueryValidator(_webAgentPartners, _switchChannels);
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
        private async Task LoadPartnersAndSwitchChannels(EstimatePricesQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }

    public class EstimatePricesQuery : RequestBase, IRequest<EstimatePricesQueryResponse>
    {
        public decimal SendValue { get; set; }
        public string SendCurrencyIso { get; set; }
        public decimal ReceiveValue { get; set; } = 0;
        public string SkuCode { get; set; }

        public string BatchItemRef { get; set; } = new Guid().ToString();
    }

    public class EstimatePriceQueryValidator : RequestBaseValidation<EstimatePricesQuery>
    {
        public EstimatePriceQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.SendValue).GreaterThan(0).WithMessage(ErrorMessages.SendValueInvalid);
            RuleFor(r => r.SendCurrencyIso).NotEmpty().WithMessage(ErrorMessages.SendCurrencyIsoRequired);
            RuleFor(r => r.SkuCode).NotEmpty().WithMessage(ErrorMessages.SkuCodeRequired);
        }
    }
}
