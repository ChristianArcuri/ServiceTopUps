using System;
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
using ServiceTopUps.Core.Application.UseCases.Receipt;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Extensions;
using static ServiceTopUps.Core.Application.Common.AppConstants;
using static ServiceTopUps.Core.Application.Common.AppConstants.Api;

namespace ServiceTopUps.Core.Application.UseCases.Transaction
{
	public class SendTransferCommandHandler : IRequestHandler<SendTransferCommand, SendTransferCommandResponse>
    {
        private ILoggerService _logger;
        private IMapper _mapper;
        private ITopUpsService _topUpsService;
        private ILocationService _locationService;
        private IPaymentService _paymentService;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IUnitOfWork _unitOfWork;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;
        private IRequestDispatcher _requestDispatcher;

        public async Task<SendTransferCommandResponse> Handle(SendTransferCommand request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);

            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            var location = await _locationService.GetLocationAsync(request.GetPartnerId(), request.GetChannelId(), request.LocationHash);

            if(location is null || !location.IsLocationAvailable)
            {
                ValidationException(request, new List<ValidationFailure>() { new ValidationFailure(nameof(request.LocationHash), ErrorMessages.InvalidLocation)});
            }

            var distributorRef = Guid.NewGuid().ToString();

            var validatedTransferResponse = await _topUpsService.ValidateTransferAsync(
                request.SkuCode,
                request.SendValue,
                request.SendCurrencyIso,
                request.AccountNumber,
                distributorRef,
                request.SettingValues);

            var validatedTransfer = validatedTransferResponse.TransferRecord;
            var createTransactionModel = new CreateTransactionModel()
            {
                WebAgentUserId = request.GetUserId(),
                PartnerId = request.GetPartnerId(),
                Amount = validatedTransfer.Price.SendValue,
                TotalAmount = validatedTransfer.Price.SendValue + validatedTransfer.Price.DistributorFee,
                TopUpsRecipientAmount = validatedTransfer.Price.ReceiveValue,
                SalesTax = validatedTransfer.Price.TaxRate,
                SalesTaxPercentage = Math.Round(validatedTransfer.Price.TaxRate / (validatedTransfer.Price.SendValue + validatedTransfer.Price.DistributorFee), 4),
            };
            var topUpTransaction = new CreateTransactionResult();
            try
            {
                createTransactionModel = _mapper.Map(location, createTransactionModel);
                createTransactionModel = _mapper.Map(request, createTransactionModel);

                var sender = await _unitOfWork.SendersRepository.GetSenderByWebAgentUserIdAsync(request.GetUserId());
                createTransactionModel = _mapper.Map(sender, createTransactionModel);

                var agency = await _unitOfWork.AgenciesRepository.GetAgencyByStateAsync(location.OrigStateAbbr, request.GetPartnerId());
                if (agency is null)
                {
                    ValidationException(request, new List<ValidationFailure>() { new ValidationFailure(nameof(createTransactionModel.AgencyId), ErrorMessages.InvalidAgency) });
                }
                createTransactionModel.AgencyId = agency.AgencyId;
                createTransactionModel.AgSenderCode = agency.AgencyCode;

                var productInfo = await _unitOfWork.ProductsRepository.GetProductInfoForSaveTransferAsync(request.SkuCode);
                if (productInfo is null)
                {
                    ValidationException(request, new List<ValidationFailure> { new ValidationFailure(nameof(request.SkuCode), ErrorMessages.SkuCodeInvalid) });
                }
                createTransactionModel = _mapper.Map(productInfo, createTransactionModel);

                var paymentMethod = await _unitOfWork.UserPaymentMethodInfoRepository.GetUserPaymentMethodInfoAsync(request.GetUserId(), request.PaymentMethodId);
                if (paymentMethod is null || !paymentMethod.SenderPaymentMethodId.HasValue)
                {
                    ValidationException(request, new List<ValidationFailure> { new ValidationFailure(nameof(request.PaymentMethodId), ErrorMessages.UserPaymentMethodInfoIdInvalid) });
                }
                createTransactionModel.SenderPaymentMethodId = paymentMethod.SenderPaymentMethodId.Value;
                if (createTransactionModel.RecipientId == 0)
                {
                    createTransactionModel.RecipientId = await _unitOfWork.RecipientsRepository.CreateRecipientAsync(sender.SenderId.Value, request.AccountNumber, request.GetPartnerId());
                }

                topUpTransaction = await _unitOfWork.TransactionsRepository.CreateTransactionAsync(createTransactionModel);
                var paymentModel = _mapper.Map<CreatePaymentModel>(paymentMethod);
                paymentModel = _mapper.Map(topUpTransaction, paymentModel);
                paymentModel.LegalEntityCode = agency.LegalEntityCode;

                var createPayment = await _unitOfWork.TransactionsRepository.CreatePaymentAsync(paymentModel);
                _unitOfWork.Commit();
            }
            catch(Exception ex) {
                _logger.LogRequestException(request, ex, true);
                _unitOfWork.Rollback();
                throw;
            }
            try {
                var paymentResponse =  await _paymentService.ProcessPaymentAsync(new PaymentRequest()
                {
                    Product = ProductId,
                    TransactionId = topUpTransaction.TransactionId.ToString()
                }, request.GetPartnerId(), request.GetChannelId());

                if (paymentResponse is null || (paymentResponse.Status != Payment.COLLECTED && paymentResponse.Status != Payment.AUTHORIZED))
                {
                    await _unitOfWork.TransactionsRepository.UpdateTransactionStatusAsync(topUpTransaction.TransactionId, (int)TransactionStatus.VOID);
                    var errorMessage = paymentResponse?.Status == Payment.DECLINED ? ErrorMessages.DeclinedMessage : ErrorMessages.PaymentFailed;
                    ValidationException(request, new List<ValidationFailure> { new ValidationFailure(nameof(Payment), errorMessage) });
                }else
                {
                    await _unitOfWork.TransactionsRepository.UpdateTransactionStatusAsync(topUpTransaction.TransactionId, (int)TransactionStatus.PAID);
                }
                _unitOfWork.Commit();

                var transferResponse = await _topUpsService.SendTransferAsync(
                    request.SkuCode,
                    request.SendValue,
                    request.SendCurrencyIso,
                    request.AccountNumber,
                    topUpTransaction.ReferenceNumber,
                    request.SettingValues);

                if (transferResponse is not null && transferResponse.ErrorCodes?.Count == 0 && transferResponse.TransferRecord.ProcessingState == ProcessingStates.Complete)
                {
                    await _unitOfWork.TransactionsRepository.CompleteTransactionAsync(new CompleteTransactionModel()
                    {
                        TransactionId = topUpTransaction.TransactionId,
                        SupplierTransactionId = transferResponse.TransferRecord.TransferId.TransferRef,
                        CommissionApplied = transferResponse.TransferRecord.CommissionApplied
                    });
                }
                else
                {
                    await _unitOfWork.TransactionsRepository.UpdateTransactionStatusAsync(topUpTransaction.TransactionId, (int)TransactionStatus.PENDING_REFUND);
                    _unitOfWork.Commit();
                    var refund = await _paymentService.ProcessRefundAsync(new RefundRequest() { TransactionId = topUpTransaction.TransactionId.ToString(), Product = ProductId }, request.GetPartnerId(), request.GetChannelId());

                    if (refund is null || refund.Status.Equals(Refund.PENDING))
                    {
                        ValidationException(request, new List<ValidationFailure> { new ValidationFailure(nameof(Entities.Transaction), ErrorMessages.TransactionCannotBeCompleted) });
                    }
                }
                _unitOfWork.Commit();

                await SendReceiptEmail(request, transferResponse.TransferRecord.TransferId.TransferRef);

                var transferRecord = _mapper.Map<TransferRecordDto>(transferResponse.TransferRecord);

                return new SendTransferCommandResponse()
                {
                    TransferRecord = transferRecord
                };
            }catch(Exception ex)
            {
                _unitOfWork.Commit();
                _logger.LogRequestException(request, ex, true);
                throw;
            }
        }
        private async Task LoadServices(SendTransferCommand request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _mapper = serviceFactory.GetInstance<IMapper>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _topUpsService = serviceFactory.GetInstance<ITopUpsService>();
            _locationService = serviceFactory.GetInstance<ILocationService>();
            _paymentService = serviceFactory.GetInstance<IPaymentService>();
            _requestDispatcher = serviceFactory.GetInstance<IRequestDispatcher>();
        }

        private void ValidateRequest(SendTransferCommand request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new SendTransferCommandValidator(_webAgentPartners, _switchChannels);
            var validationResults = validator.Validate(request);

            if (!validationResults.IsValid)
                failures = validationResults.Errors.ToList();

            if(failures.Count != 0 && request.RecipientId.HasValue && request.RecipientId.Value != 0)
            {
                var receiver = _unitOfWork.ReceiversRepository.GetReceiverByIdAsync(request.RecipientId.Value);
                if(receiver is null)
                {
                    failures.Add(new ValidationFailure(nameof(request.RecipientId), ErrorMessages.ReceiverIdInvalid));
                }
            }

            if (failures.Count != 0)
            {
                ValidationException(request, failures);
            }
        }
        private async Task LoadPartnersAndSwitchChannels(SendTransferCommand request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }

        private void ValidationException(SendTransferCommand request, List<ValidationFailure> failures)
        {
            var message = _logger.LogValidationErrors(request, failures);
            failures.MapApiMessages(_apiMessages, _logger);
            throw new RequestValidationException(message, failures);
        }

        private async Task SendReceiptEmail(SendTransferCommand request, string TransactionNumber)
        {
            var sendEmailQuery = new SendReceiptEmailQuery()
            {
                TransactionNumber = TransactionNumber
            };
            sendEmailQuery.SetUserId(request.GetUserId());
            sendEmailQuery.SetToken(request.GetToken());
            sendEmailQuery.SetLanguageId(request.GetLanguageId());
            sendEmailQuery.SetChannelId(request.GetChannelId());
            sendEmailQuery.SetPartnerId(request.GetPartnerId());
            sendEmailQuery.SetSkipThirdPartyServices(request.GetSkipThirdPartyServices());
            try
            {
                await _requestDispatcher.Send<SendReceiptEmailQuery, SendReceiptEmailQueryResponse>(sendEmailQuery);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
            }
        }
    }
    public class SendTransferCommand : SkipHeaderRequest, IRequest<SendTransferCommandResponse>
    {
        public string LocationHash { get; set; }
        public string SkuCode { get; set; }
        public decimal SendValue { get; set; }
        public string SendCurrencyIso { get; set; }
        public int? RecipientId { get; set; } = 0;
        public string AccountNumber { get; set; }
        public int PaymentMethodId { get; set; }
        public List<SettingValue>? SettingValues { get; set; }
    }

    public class SendTransferCommandValidator : RequestBaseValidation<SendTransferCommand>
    {
        public SendTransferCommandValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels/*, ProductRepository _productRepository*/)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(r => r.LocationHash).NotEmpty().WithMessage(ErrorMessages.LocationHashRequired);
            RuleFor(r => r.AccountNumber).NotEmpty().WithMessage(ErrorMessages.PhoneRequired);
            RuleFor(r => r.SkuCode).NotEmpty().WithMessage(ErrorMessages.SkuCodeRequired);
            RuleFor(r => r.SendValue).NotEmpty().WithMessage(ErrorMessages.SendValueInvalid);
            RuleFor(r => r.SendCurrencyIso).NotEmpty().WithMessage(ErrorMessages.SendCurrencyIsoRequired);
            RuleFor(r => r.PaymentMethodId).NotEmpty().WithMessage(ErrorMessages.UserPaymentMethodInfoIdInvalid);
        }
    }
}

