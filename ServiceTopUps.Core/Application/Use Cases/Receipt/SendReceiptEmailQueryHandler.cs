using System;
using System.Reflection;
using System.Text.Json;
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
using static ServiceTopUps.Core.Application.Common.AppConstants;
using IEmailService = ServiceTopUps.Core.Application.Infraestructure.IEmailService;

namespace ServiceTopUps.Core.Application.UseCases.Receipt
{
	public class SendReceiptEmailQueryHandler : IRequestHandler<SendReceiptEmailQuery, SendReceiptEmailQueryResponse>
    {
        private ILoggerService _logger;
        private IFeatureFlagService _featureFlagService;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IConfigParamService _configParamService;
        private IEmailService _emailService;
        private IMapper _mapper;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IUnitOfWork _unitOfWork;
        private IDocumentService _documentService;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        private TopUpsReceiptModel _receipt;

        public async Task<SendReceiptEmailQueryResponse> Handle(SendReceiptEmailQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);
            await LoadPartnersAndSwitchChannels(request);

            await ValidateRequest(request);

            var user = await _unitOfWork.WebAgentUsersRepository.GetUserAsync(request.GetUserId());
            var htmlString = await LoadHtml(_receipt, request.GetPartnerId());
            var subject = _apiMessages.FirstOrDefault(msg => msg.IsActive && msg.MessageKey == TopUpReceiptSubject && msg.LanguageId == request.GetLanguageId());
            var success = await _emailService.SendEmailHtmlAsync(user.WebAgentUserName, user.RegFirstName, subject?.MessageDescription, htmlString);
            return new SendReceiptEmailQueryResponse()
            {
                Success = success
            };
        }
        private async Task LoadServices(SendReceiptEmailQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _featureFlagService = serviceFactory.GetInstance<IFeatureFlagService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
            _documentService = serviceFactory.GetInstance<IDocumentService>();
            _mapper = serviceFactory.GetInstance<IMapper>();
            _configParamService = serviceFactory.GetInstance<IConfigParamService>();
            _emailService = serviceFactory.GetInstance<IEmailService>();
        }
        private async Task ValidateRequest(SendReceiptEmailQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new SendReceiptEmailQueryValidator(_webAgentPartners, _switchChannels);
            var validationResults = validator.Validate(request);

            if (!validationResults.IsValid)
                failures = validationResults.Errors.ToList();

            if (failures.Count == 0)
            {
                _receipt = await LoadReceiptAsync(request.TransactionNumber, request.GetLanguageId(), request.GetUserId());
                if (_receipt is null)
                {
                    failures.Add(new ValidationFailure(nameof(request.TransactionNumber), ErrorMessages.TransactionNumberInvalid));
                }
            }
            if (failures.Count != 0)
            {
                var message = _logger.LogValidationErrors(request, failures);
                failures.MapApiMessages(_apiMessages, _logger);
                throw new RequestValidationException(message, failures);
            }
        }
        private async Task LoadPartnersAndSwitchChannels(SendReceiptEmailQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }

        private async Task<TopUpsReceiptModel> LoadReceiptAsync(string pinNumber, int languageId, int webAgentUserId)
        {
            var transaction = await _unitOfWork.TransactionsRepository.GetTransactionForReceiptAsync(pinNumber);

            if (transaction is null) return null;

            var model = _mapper.Map<TopUpsReceiptModel>(transaction);

            var product = await _unitOfWork.ProductsRepository.GetProductForReceiptAsync(transaction.ProductId.Value, languageId);

            var legalEntity = await _unitOfWork.AgenciesRepository.GetAgencyLegalEntityAsync(transaction.AgSenderCode);

            model.ReceiptDisclaimer = await _unitOfWork.TransactionsRepository.GetReceiptDisclaimerAsync(transaction.OriginState, legalEntity.LegalEntityCode, transaction.PartnerId);

            model = _mapper.Map(product, model);
            model = _mapper.Map(legalEntity, model);

            return model;
        }


        private async Task<string> LoadHtml(TopUpsReceiptModel receipt, int partnerId)
        {
            var fileName = _documentService.GetHtmlTemplateFileName(AppConstants.ReceiptTemplate);

            var htmlTemplate = _documentService.GetHtmlTemplate(fileName);

            var partnerData = await _configParamService.GetConfigurationByPartnerAsync(AppConstants.Receipt.PartnerDataKey, partnerId);
            var supplierData = await _configParamService.GetConfigurationByPartnerAsync(AppConstants.Receipt.SupplierDataKey, partnerId);

            var partner = _webAgentPartners.Where(p => p.PartnerId == partnerId).FirstOrDefault();

            PartnerReceiptDataModel partnerReceiptModel;
            SupplierReceiptDataModel supplierReceiptModel;

            if (!string.IsNullOrEmpty(partnerData.Value))
            {
                partnerReceiptModel = JsonSerializer.Deserialize<PartnerReceiptDataModel>(partnerData.Value);
                partnerReceiptModel.PartnerName = partner.PartnerName;
                htmlTemplate = _documentService.UpdateTemplate(htmlTemplate, partnerReceiptModel);
            }

            if (!string.IsNullOrEmpty(supplierData.Value))
            {
                supplierReceiptModel = JsonSerializer.Deserialize<SupplierReceiptDataModel>(supplierData.Value);
                htmlTemplate = _documentService.UpdateTemplate(htmlTemplate, supplierReceiptModel);
            }

            var promoCodeModel = new ReceiptPromoCodeModel();
            if (_featureFlagService.CheckFlag(FeatureFlags.EnableReceiptPromoCode))
            {
                var receiptPromoCode = await _unitOfWork.ConfigParamRepository.GetConfigurationByPartnerAsync(AppConstants.Receipt.PromoCodeKey, partnerId);
                promoCodeModel = JsonSerializer.Deserialize<ReceiptPromoCodeModel>(receiptPromoCode.Value);
            }
            htmlTemplate = _documentService.UpdateTemplate(htmlTemplate, promoCodeModel);

            return _documentService.UpdateTemplate(htmlTemplate, receipt);
        }
    }
    public class SendReceiptEmailQuery : SkipHeaderRequest, IRequest<SendReceiptEmailQueryResponse>
    {
        public string TransactionNumber { get; set; }
    }
    public class SendReceiptEmailQueryValidator : RequestBaseValidation<SendReceiptEmailQuery>
    {
        public SendReceiptEmailQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.TransactionNumber).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(ErrorMessages.TransactionNumberRequired);
        }
    }
}

