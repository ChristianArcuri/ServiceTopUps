using System;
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

namespace ServiceTopUps.Core.Application.UseCases.Products
{
    public class RecommendedProvidersQueryHandler : IRequestHandler<RecommendedProvidersQuery, RecommendedProvidersQueryResponse>
    {
        private ILoggerService _logger;
        private IUnitOfWork _unitOfWork;
        private ITopUpsService _topUpsService;
        private IPartnerAndChannelService _partnerAndChannelService;
        private IWebApiMessagesService _webApiMessagesService;
        private IEnumerable<WebApiMessage> _apiMessages;
        private IEnumerable<SwitchChannel> _switchChannels;
        private IEnumerable<WebAgentPartner> _webAgentPartners;

        public async Task<RecommendedProvidersQueryResponse> Handle(RecommendedProvidersQuery request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            await LoadServices(request, serviceFactory);

            await LoadPartnersAndSwitchChannels(request);

            ValidateRequest(request);

            RecommendedProvidersQueryResponse response = new();
            var accountLookup = await _topUpsService.GetAccountLookupAsync(request.AccountNumber);
            if(accountLookup is not null && accountLookup.Items.Count() > 0)
            {
                var providers = await _unitOfWork.ProvidersRepository.GetByCountryAsync(accountLookup.CountryIso);

                response = new RecommendedProvidersQueryResponse()
                {
                    Providers = providers?.Where(p => accountLookup.Items.Any(item => item.ProviderCode == p.Code))?.ToList()
                };
            }
            return response;
        }

        private async Task LoadServices(RecommendedProvidersQuery request, ServiceFactory serviceFactory)
        {
            _logger = serviceFactory.GetInstance<ILoggerService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _topUpsService = serviceFactory.GetInstance<ITopUpsService>();
            _partnerAndChannelService = serviceFactory.GetInstance<IPartnerAndChannelService>();
            _webApiMessagesService = serviceFactory.GetInstance<IWebApiMessagesService>();
            _apiMessages = await _webApiMessagesService.GetListAsync(request.GetLanguageId());
        }

        private void ValidateRequest(RecommendedProvidersQuery request)
        {
            var failures = new List<ValidationFailure>();
            var validator = new RecommendedProvidersQueryValidator(_webAgentPartners, _switchChannels);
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
        private async Task LoadPartnersAndSwitchChannels(RecommendedProvidersQuery request)
        {
            _webAgentPartners = await _partnerAndChannelService.GetPartnersAsync();
            _switchChannels = await _partnerAndChannelService.GetSwitchChannelsAsync(request.GetPartnerId());
        }
    }

    public class RecommendedProvidersQuery : RequestBase, IRequest<RecommendedProvidersQueryResponse>
    {
        public string AccountNumber { get; set; }
    }

    public class RecommendedProvidersQueryValidator : RequestBaseValidation<RecommendedProvidersQuery>
    {
        public RecommendedProvidersQueryValidator(IEnumerable<WebAgentPartner> webAgentPartners, IEnumerable<SwitchChannel> switchChannels)
        {
            RuleFor(r => (RequestBase)r).PartnerIdAndChannelIdValidation(webAgentPartners, switchChannels);
            RuleFor(c => c.AccountNumber).NotEmpty().WithMessage(ErrorMessages.PhoneRequired)
                .MaximumLength(FieldMaxLengthConstraints.Phone).WithMessage(ErrorMessages.PhoneMaxLength)
                .Matches(RegexConstants.Phone).WithMessage(ErrorMessages.PhoneOnlyDigits);
        }
    }
}

