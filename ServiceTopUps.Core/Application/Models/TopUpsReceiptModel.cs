using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class TopUpsReceiptModel
	{
		public string PinNumber { get; set; }
		public DateTime TransactionDateTime { get; set; }
		public decimal Amount { get; set; }
		public string OriginCurrency { get; set; }
		public decimal Fee { get; set; }
		public decimal TotalAmount { get; set; }
		public string ProductName { get; set; }
		public string ProductDescription { get; set; }
		public string ValidityPeriod { get; set; }
		public string RecipientPhone { get; set; }
		public string Provider { get; set; }
		public string LegalEntityName { get; set; }
		public string LegalEntityAddress { get; set; }
		public string LECity { get; set; }
		public string LEState { get; set; }
		public string LEZip { get; set; }
		public string ReceiptDisclaimer { get; set; }
		public int PartnerId { get; set; }
	}
}

