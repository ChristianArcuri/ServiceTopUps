using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Core.Application.DataAccess.Wiresearch
{
    public interface ISwitchChannelRepository
    {
        Task<IEnumerable<SwitchChannel>> GetChannelsByPartnerIdAsync(int partnerId);
    }
}
