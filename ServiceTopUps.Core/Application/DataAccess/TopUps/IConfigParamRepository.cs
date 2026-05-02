using System;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
	public interface IConfigParamRepository
	{
		Task<ConfigParam> GetConfigurationByKeyAsync(string key);
		Task<ConfigParam> GetConfigurationByPartnerAsync(string key, int partnerId);
	}
}

