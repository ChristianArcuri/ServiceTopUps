using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Entities;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockSwitchChannelRepository : ISwitchChannelRepository
    {
        public static List<SwitchChannel> _channels;

        public MockSwitchChannelRepository(List<SwitchChannel> channels) 
        {
            _channels = channels;
        }

        public MockSwitchChannelRepository()
        {
            _channels = new List<SwitchChannel> { 
                new SwitchChannel { PartnerId = 1, ChannelId = 17 }
            };
        }

        public Task<IEnumerable<SwitchChannel>> GetChannelsByPartnerIdAsync(int partnerId)
        {
            return Task.FromResult(_channels.AsEnumerable());
        }

        public Task<IEnumerable<SwitchChannel>> GetList()
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<SwitchChannel>> GetList(int id)
        {
            return Task.FromResult(_channels.AsEnumerable());
        }

        public Task<SwitchChannel> Get(int id)
        {
            throw new System.NotImplementedException();
        }
    }
}
