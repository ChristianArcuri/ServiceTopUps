

using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Constants;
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
using Microsoft.VisualBasic;

namespace ServiceTopUps.Core.Application.UseCases.Recipient
{
	public class SaveRecipientCommandHandler : IRequestHandler<SaveRecipientCommand, SaveRecipientResponse>
    {
        private ILoggerService _logger;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IUnitOfWork _unitOfWork;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;
        public async Task<SaveRecipientResponse> Handle(SaveRecipientCommand request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);
            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);
            try
            {
                var sender = await _unitOfWork.SendersRepository.GetSenderByWebAgentUserIdAsync(request.GetUserId());
                var response = await _unitOfWork.ReceiversRepository.SaveReceiverAsync(sender.SenderId.Value, request.FirstName, request.LastName, request.SecondLastName, request.PhoneNumber);
                await _unitOfWork.RecipientsRepository.LinkRecipientAsync(sender.SenderId.Value, response.ReceiverId, request.PhoneNumber, request.Email, request.GetPartnerId());

                _unitOfWork.Commit();
                return response;
            }
            catch(Exception ex)
            {
                _logger.LogRequestException(request, ex);
                _unitOfWork.Rollback();
                throw;
            }
        }
        private async Task LoadServices(SaveRecipientCommand request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(SaveRecipientCommand request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new SaveRecipientCommandValidator(_webAgentPartners, _switchChannels);
            var validationResults = validator.Validate(request);

            if (!validationResults.IsValid)
                failures = validationResults.Errors.ToList();

            if (failures.Count != 0)
            {
                var message = _logger.LogValidationErrors(request, failures);
                failures.MapApiMessages(_apiMessages, _logger);
                throw new RequestValidationException(message, failures);
            }
        }
        private async Task LoadPartnersAndSwitchChannels(SaveRecipientCommand request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }

	public class SaveRecipientCommand : RequestBase, IRequest<SaveRecipientResponse>
    {
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string? SecondLastName { get; set; }
		public string PhoneNumber { get; set; }
        public string Email { get; set; }
	}

    public class SaveRecipientCommandValidator : RequestBaseValidation<SaveRecipientCommand>
    {
        public SaveRecipientCommandValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(c => c.FirstName).NameValidation(ErrorMessages.FirstNameRequired, ErrorMessages.FirstNameMaxLength, ErrorMessages.FirstNameOnlyLettersAndWhiteSpaces);
            RuleFor(c => c.LastName).NameValidation(ErrorMessages.Last1Required, ErrorMessages.Last1MaxLength, ErrorMessages.Last1OnlyLettersAndWhiteSpaces);
            RuleFor(c => c.PhoneNumber).NotEmpty().WithMessage(ErrorMessages.PhoneRequired)
                .MaximumLength(FieldMaxLengthConstraints.Phone).WithMessage(ErrorMessages.PhoneMaxLength)
                .Matches(RegexConstants.Phone).WithMessage(ErrorMessages.PhoneOnlyDigits);

            When(c => !string.IsNullOrEmpty(c.Email), () =>
            {
                RuleFor(r => r.Email)
                .Cascade(CascadeMode.StopOnFirstFailure)
                .MaximumLength(FieldMaxLengthConstraints.Email).WithMessage(ErrorMessages.EmailMaxLength)
                .EmailAddress().WithMessage(ErrorMessages.InvalidEmailFormat)
                .Matches(RegexConstants.Email).WithMessage(ErrorMessages.InvalidEmailFormat);
            });

            When(c => !string.IsNullOrEmpty(c.SecondLastName), () =>
            {
                RuleFor(c => c.SecondLastName).NameValidation(ErrorMessages.Last2Required, ErrorMessages.Last2MaxLength, ErrorMessages.Last2OnlyLettersAndWhiteSpaces);
            });
        }
    }
}

