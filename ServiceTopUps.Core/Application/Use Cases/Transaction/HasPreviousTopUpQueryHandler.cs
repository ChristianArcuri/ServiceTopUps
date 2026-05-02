using System;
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

namespace ServiceTopUps.Core.Application.UseCases.Transaction
{
    public class HasPreviousTopUpQueryHandler : IRequestHandler<HasPreviousTopUpQuery, HasPreviousTopUpQueryResponse>
    {
        private ILoggerService _logger;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IUnitOfWork _unitOfWork;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;
        public async Task<HasPreviousTopUpQueryResponse> Handle(HasPreviousTopUpQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);
            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            return new HasPreviousTopUpQueryResponse()
            {
                HasPreviousTopUp = await _unitOfWork.TransactionsRepository.UserHasTopUpsAsync(request.GetUserId())
            };
        }
        private async Task LoadServices(HasPreviousTopUpQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
           
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
        }
        private async Task LoadPartnersAndSwitchChannels(HasPreviousTopUpQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
        private void ValidateRequest(HasPreviousTopUpQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new HasPreviousTopUpQueryValidator(_webAgentPartners, _switchChannels);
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
    }
    public class HasPreviousTopUpQuery : RequestBase, IRequest<HasPreviousTopUpQueryResponse>
	{
	}
    public class HasPreviousTopUpQueryValidator : RequestBaseValidation<HasPreviousTopUpQuery>
    {
        public HasPreviousTopUpQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
        }
    }

}

