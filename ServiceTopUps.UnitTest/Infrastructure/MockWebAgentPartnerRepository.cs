using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockWebAgentPartnerRepository : IWebAgentPartnerRepository
    {
        public static List<WebAgentPartner> _partners;

        public MockWebAgentPartnerRepository(List<WebAgentPartner> partner) 
        {
            _partners = partner;
        }

        public MockWebAgentPartnerRepository()
        {
            _partners = new List<WebAgentPartner> {
                new WebAgentPartner { PartnerId = 1 } 
            };
        }

        public Task<IEnumerable<WebAgentPartner>> GetPartnersAsync()
        {
            return Task.FromResult(_partners.AsEnumerable());
        }

        public Task<IEnumerable<WebAgentPartner>> GetList()
        {
            return Task.FromResult(_partners.AsEnumerable());
        }

        public Task<IEnumerable<WebAgentPartner>> GetList(int id)
        {
            throw new System.NotImplementedException();
        }

        public Task<WebAgentPartner> Get(int id)
        {
            throw new System.NotImplementedException();
        }
    }
}
