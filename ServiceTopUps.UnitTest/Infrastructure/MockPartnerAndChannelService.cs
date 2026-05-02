using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Entities;


namespace ServiceTopUps.UnitTest.Infrastructure
{
	public class MockPartnerAndChannelService : IPartnerAndChannelService
    {
        ICacheService _cacheService;
        IUnitOfWork _unitOfWork;
        public MockPartnerAndChannelService(IUnitOfWork unitOfWork, ICacheService cacheService)
		{
            _unitOfWork = unitOfWork;
            _cacheService = cacheService;
		}

        public Task<IEnumerable<WebAgentPartner>> GetPartnersAsync()
        {
            return _cacheService.Get("fakekey", _unitOfWork.WebAgentPartnerRepository.GetPartnersAsync);
        }

        public Task<IEnumerable<SwitchChannel>> GetSwitchChannelsAsync(int partnerId)
        {
            return _cacheService.Get("fakekey2", async () => await _unitOfWork.SwitchChannelRepository.GetChannelsByPartnerIdAsync(partnerId));
        }
    }
}

