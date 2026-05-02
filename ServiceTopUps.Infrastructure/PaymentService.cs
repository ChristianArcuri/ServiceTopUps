using System;
using System.Text.Json;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using RestSharp;
using static ServiceTopUps.Core.Application.Common.AppConstants.Api;

namespace ServiceTopUps.Infrastructure
{
	public class PaymentService : IPaymentService
	{
        private readonly ILoggerService _loggerService;
        private readonly ICacheService _cacheService;
        private readonly IUnitOfWork _unitOfWork;
		public PaymentService(ServiceFactory serviceFactory)
		{
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
            _cacheService = serviceFactory.GetInstance<ICacheService>();
            _loggerService = serviceFactory.GetInstance<ILoggerService>();
        }

        public async Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest paymentRequest, int partnerId, int channelId)
        {
            try
            {
                var token = await GetToken();
                var configuration = await _unitOfWork.ConfigParamRepository.GetConfigurationByKeyAsync(Apim.ApiManagerConfiguration);
                var ApiManagerConfiguration = JsonSerializer.Deserialize<ApiManagerSettings>(configuration.Value);
                var options = new RestClientOptions(ApiManagerConfiguration.BaseUrl);
                var client = new RestClient(options);

                var request = new RestRequest(Payment.PaymentEndpoint).AddBody(paymentRequest);
                request.AddHeader("Ocp-Apim-Subscription-Key", ApiManagerConfiguration.SubscriptionKey);
                request.AddHeader("PartnerId", partnerId);
                request.AddHeader("ChannelId", channelId);
                request.AddHeader(nameof(AppConstants.ProductId), AppConstants.ProductId);
                request.AddHeader("Authorization", $"{token.token_type} {token.access_token}");
                var response = await client.PostAsync<PaymentResponse>(request);
                return response;
            }
            catch(Exception ex)
            {
                _loggerService.Error(ex.Message, ex);
                return default;
            }
        }

        public async Task<RefundResponse> ProcessRefundAsync(RefundRequest refundRequest, int partnerId, int channelId)
        {
            try
            {
                var token = await GetToken();
                var configuration = await _unitOfWork.ConfigParamRepository.GetConfigurationByKeyAsync(Apim.ApiManagerConfiguration);
                var ApiManagerConfiguration = JsonSerializer.Deserialize<ApiManagerSettings>(configuration.Value);
                var options = new RestClientOptions(ApiManagerConfiguration.BaseUrl);
                var client = new RestClient(options);

                var request = new RestRequest(Payment.RefundEndpoint).AddBody(refundRequest);
                request.AddHeader("Ocp-Apim-Subscription-Key", ApiManagerConfiguration.SubscriptionKey);
                request.AddHeader("PartnerId", partnerId);
                request.AddHeader("ChannelId", channelId);
                request.AddHeader(nameof(AppConstants.ProductId), AppConstants.ProductId);
                request.AddHeader("Authorization", $"{token.token_type} {token.access_token}");
                var response = await client.PostAsync<RefundResponse>(request);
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

