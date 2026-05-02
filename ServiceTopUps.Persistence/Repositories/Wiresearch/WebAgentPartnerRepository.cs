using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Entities;
using Dapper;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.Common;
using System.Data;

namespace ServiceTopUps.Persistence.Repositories.Wiresearch
{
    public class WebAgentPartnerRepository : IWebAgentPartnerRepository
    {
        private readonly IWiresearchConnection _connection;
        public WebAgentPartnerRepository(IWiresearchConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<WebAgentPartner>> GetPartnersAsync()
        {
            return await _connection.QueryAsync<WebAgentPartner>(StoredProcedures.WebApi_GetPartners, transaction: _connection.GetTransaction(false), commandType: CommandType.StoredProcedure);
        }
    }
}
