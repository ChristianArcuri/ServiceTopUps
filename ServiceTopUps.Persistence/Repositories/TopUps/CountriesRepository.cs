using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Persistence.Repositories.TopUps
{
    public class CountriesRepository : ICountriesRepository
    {
        private ITopUpsCatalogsConnection _connection;

        public CountriesRepository(ITopUpsCatalogsConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<CountryWithAdditionalIdi>> GetCountriesWithAdditionalidiAsync()
        {
            var result = await _connection.QueryAsync<CountryWithAdditionalIdi, AdditionalIdiDto, CountryWithAdditionalIdi>(StoredProcedures.WebApi_GetCountriesWithAdditionalIdi, (country, additionalIdi) => {
                if (additionalIdi is not null) country.AdditionalIdi.Add(additionalIdi);
                return country;
            }, new {  },
            _connection.GetTransaction(false),
            commandType: System.Data.CommandType.StoredProcedure,
            splitOn: "AdditionalIdiId");

            return result.GroupBy(c => c.Id).Select(
                g =>
                {
                    var gCountry = g.First();
                    gCountry.AdditionalIdi = g.Select(a => a.AdditionalIdi.SingleOrDefault()).ToList();
                    return gCountry;
                }
                ).ToList();
        }
    }
}
