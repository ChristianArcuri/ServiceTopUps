using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Persistence.Repositories.Wiresearch
{
	public class AgenciesRepository : IAgenciesRepository
    {
		private readonly IWiresearchConnection _connection;
		public AgenciesRepository(IWiresearchConnection connection)
		{
			_connection = connection;
		}

        public async Task<Agency> GetAgencyByStateAsync(string stateAbbr, int partnerId)
        {
            return await _connection.QueryFirstOrDefaultAsync<Agency>(StoredProcedures.WebApi_GetAgencyByState, new { stateAbbr, partnerId }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<LegalEntity> GetAgencyLegalEntityAsync(string agencyCode)
        {
            return await _connection.QueryFirstOrDefaultAsync<LegalEntity>(StoredProcedures.WebApi_GetAgencyLegalEntity, new { agencyCode }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        } 
    }
}

