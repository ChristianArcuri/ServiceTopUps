using System;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.Infraestructure
{
	public interface IConfigParamService
	{
        Task<ConfigParam> GetConfigurationByKeyAsync(string key);
        Task<ConfigParam> GetConfigurationByPartnerAsync(string key, int partnerId);
    }
}

