using FluentValidation.Results;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Use_Cases.EstimatePrices;
using RestSharp;
using System.Net;
using System.Text.Json;

namespace ServiceTopUps.Infrastructure
{
    public class DingService : ITopUpsService
    {
        private readonly ILoggerService _loggerService;
        private readonly DingSettings _settings;
        public DingService(ServiceFactory serviceFactory, DingSettings settings) {
            _settings = settings;
            _loggerService = serviceFactory.GetInstance<ILoggerService>();
        }
        public async Task<Price> EstimatePriceAsync(EstimatePricesQuery body)
        {
            var options = new RestClientOptions(_settings.BaseUrl);
            var client = new RestClient(options);
            var request = new RestRequest(AppConstants.Api.DingEndpoints.EstimatePrices).AddJsonBody(JsonSerializer.Serialize(new[] { body }));
            request.AddHeader("api_key", _settings.ApiKey);
            var response = await client.PostAsync<EstimatePricesDto>(request);
            if (response is null || response?.ErrorCodes.Count > 0)
            {
                var error = response?.ErrorCodes.FirstOrDefault();
                throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(error?.Context, error?.Code) });
            }
            var item = response.Items.FirstOrDefault();
            if (item is null || item?.ErrorCodes.Count > 0)
            {
                var error = item?.ErrorCodes.FirstOrDefault();
                throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(error?.Context, error?.Code)});
            }
            return item.Price;
        }

        public async Task<AccountLookupDto> GetAccountLookupAsync(string accountNumber)
        {
            var options = new RestClientOptions(_settings.BaseUrl);
            var client = new RestClient(options);
            var request = new RestRequest(AppConstants.Api.DingEndpoints.AccountLookup);
            request.AddHeader("api_key", _settings.ApiKey);
            request.AddObject(new{ accountNumber });
            var response = await client.GetAsync<AccountLookupDto>(request);
            if (response is null || response?.ErrorCodes.Count > 0)
            {
                var error = response?.ErrorCodes.FirstOrDefault();
                throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(nameof(accountNumber), error?.Code) });
            }

            return response;
        }

        public async Task<SendTransferDto> SendTransferAsync(string skuCode, decimal sendValue, string sendCurrencyIso, string accountNumber, string distributorRef, List<SettingValue> settings, string billRef = "")
        {
            return await SendTransfer(skuCode, sendValue, sendCurrencyIso, accountNumber, distributorRef, settings, false, billRef);

        }
        public async Task<SendTransferDto> ValidateTransferAsync(string skuCode, decimal sendValue, string sendCurrencyIso, string accountNumber, string distributorRef, List<SettingValue> settings, string billRef = "")
        {
            return await SendTransfer(skuCode, sendValue, sendCurrencyIso, accountNumber, distributorRef, settings, true, billRef);
        }

        private async Task<SendTransferDto> SendTransfer(string skuCode, decimal sendValue, string sendCurrencyIso, string accountNumber, string distributorRef, List<SettingValue> settings, bool validateOnly, string billRef)
        {
            try
            {
                var options = new RestClientOptions(_settings.BaseUrl);
                options.ThrowOnAnyError = false;
                options.Timeout = TimeSpan.FromSeconds(90);
                var client = new RestClient(options);
                var request = new RestRequest(AppConstants.Api.DingEndpoints.SendTransfer);
                request.AddHeader("api_key", _settings.ApiKey);
                var parameters = new
                {
                    skuCode,
                    sendValue,
                    sendCurrencyIso,
                    accountNumber,
                    distributorRef,
                    settings,
                    validateOnly,
                    billRef
                };
                request.AddBody(parameters);

                var response = await client.ExecutePostAsync<SendTransferDto>(request);
                _loggerService.Information(nameof(response), response.Content);

                if(response.StatusCode is not HttpStatusCode.OK)
                {
                    if (response.Data is null)
                    {
                        throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(nameof(response.Data), AppConstants.UnexpectedError) });
                    }
                    var error = response.Data.ErrorCodes.FirstOrDefault();
                    throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(error?.Context ?? nameof(AppConstants.UnexpectedError), error?.Code ?? AppConstants.UnexpectedError) });
                }
                return response.Data;
            }
            catch(TimeoutException ex)
            {
                if(!validateOnly)
                {
                    _loggerService.Error(ex.Message, ex);
                    var transferRecord = await ListTransferRecord(distributorRef);
                    if (transferRecord is not null)
                    {
                        return new SendTransferDto() { TransferRecord = transferRecord };
                    }
                    else
                    {
                        throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(nameof(transferRecord), ErrorMessages.TransactionCannotBeCompleted) });
                    }
                }else
                {
                    throw;
                }

            }
            catch(Exception ex)
            {
                _loggerService.Error(ex.Message, ex);
                throw;
            }

        }

        private async Task<TransferRecord> ListTransferRecord(string distributorRef, int take = 1)
        {
            try
            {
                var options = new RestClientOptions(_settings.BaseUrl);
                options.ThrowOnAnyError = false;
                options.Timeout = TimeSpan.FromSeconds(90);
                var client = new RestClient(options);
                var request = new RestRequest(AppConstants.Api.DingEndpoints.ListTransferRecords);
                request.AddHeader("api_key", _settings.ApiKey);
                var parameters = new
                {
                    distributorRef,
                    take
                };
                request.AddBody(parameters);

                var response = await client.ExecutePostAsync<ListTransferRecordsDto>(request);
                _loggerService.Information(nameof(response), response.Content);

                if (response.StatusCode is not HttpStatusCode.OK)
                {
                    if (response.Data is null)
                    {
                        throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(nameof(response.Data), AppConstants.UnexpectedError) });
                    }
                    var error = response.Data.ErrorCodes.FirstOrDefault();
                    throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(error?.Context ?? nameof(AppConstants.UnexpectedError), error?.Code ?? AppConstants.UnexpectedError) });
                }
                if(response?.Data?.Items != null && response.Data.Items.Any())
                {
                    return response.Data.Items.FirstOrDefault();
                }
                else
                {
                    throw new RequestValidationException(string.Empty, new List<ValidationFailure>() { new ValidationFailure(nameof(response), ErrorMessages.TransactionCannotBeCompleted) });
                }
            }
            catch (Exception ex)
            {
                _loggerService.Error(ex.Message, ex);
                throw;
            }
        }
    }
}
