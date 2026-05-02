using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class ProductInfo
	{
        public int ProviderId { get; set; }
        public int RegionId { get; set; }
        public int CountryId { get; set; }
        public int ProductId { get; set; }
        public int TopUpsCurrencyId { get; set; }
        public int SupplierId { get; set; }
        public decimal CommissionRate { get; set; }
        public string SkuCode { get; set; }
        public string SendCurrency { get; set; }
        public string ReceiveCurrency { get; set; }
    }
}

