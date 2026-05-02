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
using Microsoft.Extensions.Configuration;

namespace ServiceTopUps.Core.Application.UseCases.Receipt
{
    public class GetReceiptQueryHandler : IRequestHandler<GetReceiptQuery, GetReceiptQueryResponse>
    {
        private ILoggerService _logger;
        private IFeatureFlagService _featureFlagService;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IConfigParamService _configParamService;
        private IMapper _mapper;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IUnitOfWork _unitOfWork;
        private IDocumentService _documentService;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        private TopUpsReceiptModel _receipt; 

        public async Task<GetReceiptQueryResponse> Handle(GetReceiptQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);
            await LoadPartnersAndSwitchChannels(request);

            await ValidateRequest(request);


            var htmlString = await LoadHtml(_receipt, request.GetPartnerId());
            var response = new GetReceiptQueryResponse()
            {
                Html = HttpUtility.HtmlDecode(htmlString)
            };
            return response;
        }

        private async Task LoadServices(GetReceiptQuery request, ServiceFactory serviceFactory)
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
        }

        private async Task ValidateRequest(GetReceiptQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new GetReceiptQueryValidator(_webAgentPartners, _switchChannels);
            var validationResults = validator.Validate(request);

            if (!validationResults.IsValid)
                failures = validationResults.Errors.ToList();

            if(failures.Count == 0)
            {
                _receipt = await LoadReceiptAsync(request.PinNumber, request.GetLanguageId(), request.GetUserId());
                if(_receipt is null)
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
        private async Task LoadPartnersAndSwitchChannels(GetReceiptQuery request)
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

            if(!string.IsNullOrEmpty(partnerData.Value))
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
            if(_featureFlagService.CheckFlag(FeatureFlags.EnableReceiptPromoCode))
            {
                var receiptPromoCode = await _unitOfWork.ConfigParamRepository.GetConfigurationByPartnerAsync(AppConstants.Receipt.PromoCodeKey, partnerId);
                promoCodeModel = JsonSerializer.Deserialize<ReceiptPromoCodeModel>(receiptPromoCode.Value);
            }
            htmlTemplate = _documentService.UpdateTemplate(htmlTemplate, promoCodeModel);

            return _documentService.UpdateTemplate(htmlTemplate, receipt);
        }
    }

    public class GetReceiptQuery: RequestBase, IRequest<GetReceiptQueryResponse>
	{
        public string PinNumber { get; set; }
	}

    public class GetReceiptQueryValidator : RequestBaseValidation<GetReceiptQuery>
    {
        public GetReceiptQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.PinNumber).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(ErrorMessages.PinNumberRequired);
        }
    }
}

