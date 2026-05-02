using System.Data;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Persistence.Repositories.Wiresearch
{
    public class SwitchChannelRepository : ISwitchChannelRepository
    {
        private readonly IWiresearchConnection _connection;
        public SwitchChannelRepository(IWiresearchConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<SwitchChannel>> GetChannelsByPartnerIdAsync(int id)
        {
            return await _connection.QueryAsync<SwitchChannel>(StoredProcedures.WebApi_GetChannels, new { PartnerId = id }, _connection.GetTransaction(false), commandType: CommandType.StoredProcedure);
        }
    }
}
