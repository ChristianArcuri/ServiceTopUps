using System;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Infrastructure
{
	public class ConfigParamService : IConfigParamService
	{
		private readonly ICacheService _cacheService;
		private readonly IUnitOfWork _unitOfWork;
		public ConfigParamService(ICacheService cacheService, IUnitOfWork unitOfWork)
		{
			_cacheService = cacheService;
			_unitOfWork = unitOfWork;
		}

        public async Task<ConfigParam> GetConfigurationByKeyAsync(string key)
        {
            var configKey = $"{AppConstants.ConfigParamKey}-{key}";
            return await _cacheService.Get(configKey, async () => await _unitOfWork.ConfigParamRepository.GetConfigurationByKeyAsync(key));
        }

        public async Task<ConfigParam> GetConfigurationByPartnerAsync(string key, int partnerId)
        {
            var configKey = $"{AppConstants.ConfigParamKey}-{key}-{partnerId}";
            return await _cacheService.Get(configKey, async () => await _unitOfWork.ConfigParamRepository.GetConfigurationByPartnerAsync(key, partnerId));
        }
    }
}

