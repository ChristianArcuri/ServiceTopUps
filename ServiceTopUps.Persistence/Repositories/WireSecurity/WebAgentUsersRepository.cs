using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.WireSecurity;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Persistence.Repositories.WireSecurity
{
    public class WebAgentUsersRepository : IWebAgentUsersRepository
	{
        private readonly IWireSecurityConnection _connection;
		public WebAgentUsersRepository(IWireSecurityConnection connection)
		{
            _connection = connection;
		}

        public async Task<WebAgentUser> GetUserAsync(int WebAgentUserId)
        {
            return await _connection.QueryFirstOrDefaultAsync<WebAgentUser>(StoredProcedures.WebApi_GetUserById, new { WebAgentUserId }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

