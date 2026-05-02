using ServiceTopUps.Core.Entities.TopUps;

namespace ServiceTopUps.Core.Application.Models
{
	public class ProductWithDescription
    {
        public int Id { get; set; }
        public string ProviderCode { get; set; }
        public string SkuCode { get; set; }
        public string LocalizationKey { get; set; }
        public decimal MaxCustomerFee { get; set; }
        public decimal MaxDistributorFee { get; set; }
        public decimal MaxReceiveValue { get; set; }
        public string MaxReceiveCurrencyIso { get; set; }
        public int BundleId { get; set; }
        public List<SettingDefinitionDto> SettingDefinitions { get; set; }
        public decimal MaxReceiveValueExcludingTax { get; set; }
        public decimal MaxTaxRate { get; set; }
        public string MaxTaxName { get; set; }
        public decimal MaxSendValue { get; set; }
        public string MaxSendCurrencyIso { get; set; }
        public decimal MinCustomerFee { get; set; }
        public decimal MinDistributorFee { get; set; }
        public decimal MinReceiveValue { get; set; }
        public string MinReceiveCurrencyIso { get; set; }
        public decimal MinReceiveValueExcludingTax { get; set; }
        public decimal MinTaxRate { get; set; }
        public string MinTaxName { get; set; }
        public decimal MinSendValue { get; set; }
        public string MinSendCurrencyIso { get; set; }
        public decimal CommisionRate { get; set; }
        public string ProcessingMode { get; set; }
        public string RedemptionMechanism { get; set; }
        public string ValidityPeriodIso { get; set; }
        public string UatNumber { get; set; }
        public string DefaultDisplayText { get; set; }
        public string RegionCode { get; set; }
        public bool? LookupBillsRequired { get; set; }
        public int SuplierProviderId { get; set; }
        public string DisplayText { get; set; }
        public string DescriptionMarkdown { get; set; }
        public string ReadMoreMarkdown { get; set; }
        public int LanguageId { get; set; }

        public ProductWithDescription()
        {
            SettingDefinitions = new List<SettingDefinitionDto>();
        }
    }
}

