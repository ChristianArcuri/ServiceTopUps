using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class ProductReceiptInfo
	{
		public string ProviderName { get; set; }
		public string ProductName { get; set; }
		public string ProductDescription { get; set; }
		public string ValidityPeriodIso { get; set; }
		public int BundleId { get; set; }
	}
}

