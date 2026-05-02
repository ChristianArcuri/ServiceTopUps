using System;
namespace ServiceTopUps.Core.Application.Models
{
    public class Product
    {
        public string ProviderCode { get; set; }
        public string SkuCode { get; set; }
        public string LocalizationKey { get; set; }
        public int BundleId { get; set; }
        public IEnumerable<SettingDefinition> SettingDefinitions { get; set; }
        public Price Maximum { get; set; }
        public Price Minimum { get; set; }
        public string ProcessingMode { get; set; }
        public string RedemptionMechanism { get; set; }
        public string UatNumber { get; set; }
        public string DefaultDisplayText { get; set; }
        public string RegionCode { get; set; }
        public bool LookupBillsRequired { get; set; }
        public string DisplayText { get; set; }
        public string DescriptionMarkdown { get; set; }
        public string ReadMoreMarkdown { get; set; }
        public string ValidityPeriodIso { get; set; }
    }
}

