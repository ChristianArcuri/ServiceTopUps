using System;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Response;

namespace ServiceTopUps.Core.Application.Infraestructure
{
	public interface ILocationService
	{

        Task<LocationModel> GetLocationHashAsync(int PartnerId, int ChannelId, string IpAddress = null, string RequestIpAdress = null, decimal? Latitude = null, decimal? Longitude = null, bool SkipThirdPartyServices = false);
        Task<LocationModel> GetLocationAsync(int PartnerId, int ChannelId, string LocationHash);
    }
}

