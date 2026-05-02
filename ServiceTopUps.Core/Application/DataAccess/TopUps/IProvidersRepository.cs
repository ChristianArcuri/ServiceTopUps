using System;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
	public interface IProvidersRepository
	{
		Task<Provider> GetByIdAsync(int providerId);
        Task<Provider> GetByCodeAsync(string code);
		Task<IEnumerable<Provider>> GetByCountryAsync(string countryCode);
    }
}

