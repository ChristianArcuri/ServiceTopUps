using System;
using System.Text.Json;
using System.Web;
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

namespace ServiceTopUps.Core.Application.UseCases.Transaction
{
    public class TransactionQueryHandler : IRequestHandler<TransactionQuery, TransactionQueryResponse>
    {
        private ILoggerService _logger;
        private IFeatureFlagService _featureFlagService;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IMapper _mapper;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IUnitOfWork _unitOfWork;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        private TopUpsDetailModel _transaction;

        public async Task<TransactionQueryResponse> Handle(TransactionQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);
            await LoadPartnersAndSwitchChannels(request);

            await ValidateRequest(request);

            var response = _mapper.Map<TransactionQueryResponse>(_transaction);

            response.Promotion = await GetPromoCodeAsync(request);

            return response;
        }

        private async Task LoadServices(TransactionQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _featureFlagService = serviceFactory.GetInstance<IFeatureFlagService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
            _mapper = serviceFactory.GetInstance<IMapper>();
        }

        private async Task ValidateRequest(TransactionQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new TransactionQueryValidator(_webAgentPartners, _switchChannels);
            var validationResults = validator.Validate(request);

            if (!validationResults.IsValid)
                failures = validationResults.Errors.ToList();

            if (failures.Count == 0)
            {
                _transaction = await LoadTransactionAsync(request.PinNumber, request.GetLanguageId(), request.GetUserId());
                if (_transaction is null)
                {
                    failures.Add(new ValidationFailure(nameof(request.PinNumber), ErrorMessages.PinNumberInvalid));
                }
            }
            if (failures.Count != 0)
            {
                var message = _logger.LogValidationErrors(request, failures);
                failures.MapApiMessages(_apiMessages, _logger);
                throw new RequestValidationException(message, failures);
            }
        }
        private async Task LoadPartnersAndSwitchChannels(TransactionQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }

        private async Task<TopUpsDetailModel> LoadTransactionAsync(string pinNumber, int languageId, int webAgentUserId)
        {
            var transaction = await _unitOfWork.TransactionsRepository.GetTransactionForReceiptAsync(pinNumber);

            if (transaction is null) return null;

            var model = _mapper.Map<TopUpsDetailModel>(transaction);

            var product = await _unitOfWork.ProductsRepository.GetProductForReceiptAsync(transaction.ProductId.Value, languageId);

            model.PaymentMethodDescription = await _unitOfWork.UserPaymentMethodInfoRepository.GetPaymentMethodDescriptionAsync(transaction.SenderPaymentMethodId, languageId);

            model.ReceiptDisclaimer = await _unitOfWork.TransactionsRepository.GetReceiptDisclaimerAsync(transaction.OriginState, string.Empty, transaction.PartnerId);

            model = _mapper.Map(product, model);

            return model;
        }
        private async Task<ReceiptPromoCodeModel> GetPromoCodeAsync(TransactionQuery request)
        {
           
            if (_featureFlagService.CheckFlag(FeatureFlags.EnableReceiptPromoCode))
            {
                var receiptPromoCode = await _unitOfWork.ConfigParamRepository.GetConfigurationByPartnerAsync(AppConstants.Receipt.PromoCodeKey, request.GetPartnerId());
                return receiptPromoCode is not null ? JsonSerializer.Deserialize<ReceiptPromoCodeModel>(receiptPromoCode.Value) : default;
            }
            return default;
        }
    }

    public class TransactionQuery : RequestBase, IRequest<TransactionQueryResponse>
    {
        public string PinNumber { get; set; }
    }

    public class TransactionQueryValidator : RequestBaseValidation<TransactionQuery>
    {
        public TransactionQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.PinNumber).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(ErrorMessages.PinNumberRequired);
        }
    }
}

