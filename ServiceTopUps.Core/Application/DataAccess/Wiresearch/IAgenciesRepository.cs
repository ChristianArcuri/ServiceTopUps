using System;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Core.Application.DataAccess.Wiresearch
{
	public interface IAgenciesRepository
	{
		Task<LegalEntity> GetAgencyLegalEntityAsync(string agencyCode);
        Task<Agency> GetAgencyByStateAsync(string stateAbbr, int partnerId);
	}
}

