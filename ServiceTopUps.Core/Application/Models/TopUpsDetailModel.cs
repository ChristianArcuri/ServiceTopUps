using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class TopUpsDetailModel
	{
        public string PinNumber { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public decimal Amount { get; set; }
        public string OriginCurrency { get; set; }
        public decimal Fee { get; set; }
        public decimal TotalAmount { get; set; }
        public int BundleId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string ValidityPeriod { get; set; }
        public string RecipientPhone { get; set; }
        public string Provider { get; set; }
        public string ReceiptDisclaimer { get; set; }
        public decimal ReceiveAmount { get; set; }
        public string ReceiveCurrencyCode { get; set; }
        public string LastFourOfCard { get; set; }
        public string PaymentMethodDescription { get; set; }
    }
}

