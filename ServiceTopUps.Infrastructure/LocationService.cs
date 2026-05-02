using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using System.Text.Json;
using RestSharp;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.DataAccess;
using static ServiceTopUps.Core.Application.Common.AppConstants.Api;

namespace ServiceTopUps.Infrastructure
{
	public class LocationService: ILocationService
    {
        private readonly ILoggerService _loggerService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cacheService;
		public LocationService(ServiceFactory serviceFactory)
		{
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _cacheService = serviceFactory.GetInstance<ICacheService>();
            _loggerService = serviceFactory.GetInstance<ILoggerService>();
        }

        public async Task<LocationModel> GetLocationHashAsync(int PartnerId, int ChannelId, string IpAddress = null, string RequestIpAddress = null, decimal? Latitude = null, decimal? Longitude = null, bool SkipThirdPartyServices = false)
        {
            try
            {
                var configuration = await _unitOfWork.ConfigParamRepository.GetConfigurationByKeyAsync(Apim.ApiManagerConfiguration);
                var ApiManagerConfiguration = JsonSerializer.Deserialize<ApiManagerSettings>(configuration.Value);
                var options = new RestClientOptions(ApiManagerConfiguration.BaseUrl);
                var client = new RestClient(options);
                var body = new
                {
                    httpContextIpAddress = IpAddress,
                    RequestIpAddress,
                    Latitude,
                    Longitude
                };
                var token = await GetToken();
                var request = new RestRequest(Location.Endpoint).AddBody(body);
                request.AddHeader("Ocp-Apim-Subscription-Key", ApiManagerConfiguration.SubscriptionKey);
                request.AddHeader("PartnerId", PartnerId);
                request.AddHeader("ChannelId", ChannelId);
                request.AddHeader(nameof(Location.ProductId), Location.ProductId);
                request.AddHeader("Authorization", $"{token.token_type} {token.access_token}");
                request.AddHeader(nameof(SkipThirdPartyServices), SkipThirdPartyServices.ToString());
                var locationResponse = await client.PostAsync<LocationModel>(request);
                return locationResponse;
            }
            catch(Exception ex)
            {
                _loggerService.Error(ex.Message, ex);
                return default;
            }
        }

        public async Task<LocationModel> GetLocationAsync(int PartnerId, int ChannelId, string LocationHash)
        {
            try
            {
                var configuration = await _unitOfWork.ConfigParamRepository.GetConfigurationByKeyAsync(Apim.ApiManagerConfiguration);
                var ApiManagerConfiguration = JsonSerializer.Deserialize<ApiManagerSettings>(configuration.Value);
                var options = new RestClientOptions(ApiManagerConfiguration.BaseUrl);
                var client = new RestClient(options);
                var parameters = new
                {
                    Hash = LocationHash
                };
                var token = await GetToken();
                var request = new RestRequest(Location.Endpoint);
                request.AddHeader("Ocp-Apim-Subscription-Key", ApiManagerConfiguration.SubscriptionKey);
                request.AddHeader("PartnerId", PartnerId);
                request.AddHeader("ChannelId", ChannelId);
                request.AddHeader(nameof(Location.ProductId), Location.ProductId);
                request.AddHeader("Authorization", $"{token.token_type} {token.access_token}");
                request.AddObject(parameters);
                var response= await client.GetAsync<LocationModel>(request);
                return response;
            }
            catch (Exception ex)
            {
                _loggerService.Error(ex.Message, ex);
                return default;
            }
        }

        private async Task<TokenModel> GetToken()
        {
            var token = await _cacheService.Get<TokenModel>(Auth0.TokenKey);
            if (token is null)
            {
                var configuration = await _unitOfWork.ConfigParamRepository.GetConfigurationByKeyAsync(Auth0.ConfigurationKey);
                var settings = JsonSerializer.Deserialize<TokenSettings>(configuration.Value);

                var options = new RestClientOptions(settings.Domain);
                var client = new RestClient(options);
                var body = new
                {
                    audience = settings.Audience,
                    client_id = settings.ClientId,
                    client_secret = settings.ClientSecret,
                    grant_type = settings.GrantType,
                };
                var request = new RestRequest().AddJsonBody(JsonSerializer.Serialize(body));
                token = await client.PostAsync<TokenModel>(request);
                if (token is not null)
                {
                    var expires = DateTime.Now.AddSeconds(token.expires_in);
                    await _cacheService.Set(Auth0.TokenKey, token, expires);
                }
                else
                {
                    return default;
                }
            }
            return token;
        }
    }
}

