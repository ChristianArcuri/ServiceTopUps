using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Persistence.Repositories.TopUps
{
    public class ProvidersRepository : IProvidersRepository
    {
        private readonly ITopUpsCatalogsConnection _connection;
        public ProvidersRepository(ITopUpsCatalogsConnection connection)
        {
            _connection = connection;
        }

        public async Task<Provider> GetByCodeAsync(string code)
        {
            return await _connection.QueryFirstOrDefaultAsync<Provider>(StoredProcedures.WebApi_GetProviderByCode, new { code }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Provider>> GetByCountryAsync(string countryCode)
        {
            return await _connection.QueryAsync<Provider>(StoredProcedures.WebApi_GetProviders, new { countryCode }, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Provider> GetByIdAsync(int providerId)
        {
            return await _connection.QueryFirstOrDefaultAsync<Provider>(StoredProcedures.WebApi_GetProviderById, new {providerId}, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

