using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
    public interface ICountriesRepository
    {
        public Task<IEnumerable<CountryWithAdditionalIdi>> GetCountriesWithAdditionalidiAsync();
    }
}
