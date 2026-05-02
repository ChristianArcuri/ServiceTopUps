using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Use_Cases.EstimatePrices;

namespace ServiceTopUps.Core.Application.Infraestructure
{
    public interface ITopUpsService
    {

        Task<Price> EstimatePriceAsync(EstimatePricesQuery request);
        Task<SendTransferDto> SendTransferAsync(string skuCode, decimal sendValue, string sendCurrencyIso, string accountNumber, string distributorRef, List<SettingValue> settings, string billRef = "");
        Task<SendTransferDto> ValidateTransferAsync(string skuCode, decimal sendValue, string sendCurrencyIso, string accountNumber, string distributorRef, List<SettingValue> settings, string billRef = "");
        Task<AccountLookupDto> GetAccountLookupAsync(string accountNumber);
    }
}
