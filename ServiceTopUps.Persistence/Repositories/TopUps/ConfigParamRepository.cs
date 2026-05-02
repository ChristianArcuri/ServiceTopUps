using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Persistence.Repositories.TopUps
{
	public class ConfigParamRepository : IConfigParamRepository
    {
        private readonly ITopUpsTransactionalConnection _connection;
		public ConfigParamRepository(ITopUpsTransactionalConnection connection)
		{
            _connection = connection;
		}

        public async Task<ConfigParam> GetConfigurationByKeyAsync(string key)
        {
            return await _connection.QueryFirstOrDefaultAsync<ConfigParam>(StoredProcedures.GetConfigParam, new { key }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<ConfigParam> GetConfigurationByPartnerAsync(string key, int partnerId)
        {
            return await _connection.QueryFirstOrDefaultAsync<ConfigParam>(StoredProcedures.GetConfigParamByPartner, new { key, partnerId }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

