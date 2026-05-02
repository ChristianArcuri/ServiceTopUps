using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Persistence.Repositories.Wiresearch
{
    public class SendersRepository : ISendersRepository
    {
        private readonly IWiresearchConnection _connection;
        public SendersRepository(IWiresearchConnection connection)
        {
            _connection = connection;
        }
        public async Task<Sender> GetSenderByWebAgentUserIdAsync(int webAgentUserId)
        {
            return await _connection.QueryFirstOrDefaultAsync<Sender>(StoredProcedures.WebApi_GetSenderByWebAgentUserId, new { webAgentUserId }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

