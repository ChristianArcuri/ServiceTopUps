using System;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Core.Application.Infraestructure
{
	public interface IPartnerAndChannelService
	{
        Task<IEnumerable<WebAgentPartner>> GetPartnersAsync();
        Task<IEnumerable<SwitchChannel>> GetSwitchChannelsAsync(int partnerId);
    }
}

