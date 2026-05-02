using System;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Infrastructure
{
    public class PartnerAndChannelService : IPartnerAndChannelService
    {
        private readonly ICacheService _cacheService;
        private readonly IUnitOfWork _unitOfWork;
        public PartnerAndChannelService(ServiceFactory serviceFactory)
        {
            _cacheService = serviceFactory.GetInstance<ICacheService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
        }
        public async Task<IEnumerable<WebAgentPartner>> GetPartnersAsync()
        {
            var key = $"{AppConstants.Api.Partners.Key}";
            return await _cacheService.Get(key, _unitOfWork.WebAgentPartnerRepository.GetPartnersAsync);
        }

        public async Task<IEnumerable<SwitchChannel>> GetSwitchChannelsAsync(int partnerId)
        {
            var key = $"{AppConstants.Api.SwitchChannels.Key}-{partnerId}";
            return await _cacheService.Get(key, async () => await _unitOfWork.SwitchChannelRepository.GetChannelsByPartnerIdAsync(partnerId));
        }
    }
}

