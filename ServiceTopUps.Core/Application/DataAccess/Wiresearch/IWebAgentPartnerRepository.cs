using ServiceTopUps.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.DataAccess.Wiresearch
{
    public interface IWebAgentPartnerRepository
    {
        Task<IEnumerable<WebAgentPartner>> GetPartnersAsync();
    }
}
