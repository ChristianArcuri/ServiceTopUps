using AutoMapper;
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
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Extensions;

namespace ServiceTopUps.Core.Application.Use_Cases
{
    public class ProductsQueryHandler : IRequestHandler<ProductsQuery, ProductsQueryResponse>
    {
        private ILoggerService _logger;
        private IUnitOfWork _unitOfWork;
        private IMapper _mapper;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        public async Task<ProductsQueryResponse> Handle(ProductsQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);

            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            ProductsQueryResponse response = new();
            var Products = await _unitOfWork.ProductsRepository.GetByProviderWithDescriptionAsync(request.ProviderCode, request.GetLanguageId());
            var Bundles = await _unitOfWork.ProductsRepository.GetProductsBundlesAsync(request.ProviderCode);
            response.Products = _mapper.Map<IEnumerable<Product>>(Products);
            response.Bundles = Bundles;
            return response;
        }

        private async Task LoadServices(ProductsQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _mapper = serviceFactory.GetInstance<IMapper>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(ProductsQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new ProductsQueryValidator(_webAgentPartners, _switchChannels);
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
        private async Task LoadPartnersAndSwitchChannels(ProductsQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }

    public class ProductsQuery : RequestBase, IRequest<ProductsQueryResponse>
    {
        public string ProviderCode { get; set; }
    }

    public class ProductsQueryValidator : RequestBaseValidation<ProductsQuery>
    {
        public ProductsQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.ProviderCode).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(ErrorMessages.ProviderCodeRequired)
                .MaximumLength(4).WithMessage(ErrorMessages.ProviderCodeInvalid);
        }
    }
}
