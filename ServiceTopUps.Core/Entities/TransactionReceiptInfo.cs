using System;
namespace ServiceTopUps.Core.Entities
{
	public class TransactionReceiptInfo
	{
        public string AgSenderCode { get; set; }
        public string SupplierTransactionConfirmationId { get; set; }
        public DateTime TransactionDatetime { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public decimal TotalAmount { get; set; }
        public int? SenderId { get; set; }
        public int ProviderId { get; set; }
        public string SkuCode { get; set; }
        public int? ProductId { get; set; }
        public int PartnerId { get; set; }
        public string OriginCurrency { get; set; }
        public string RecipientPhone { get; set; }
        public string SupplierName { get; set; }
        public string OriginState { get; set; }
        public decimal ReceiveAmount { get; set; }
        public string ReceiveCurrencyCode { get; set; }
        public int SenderPaymentMethodId { get; set; }
        public int PaymentMethodId { get; set; }
        public string LastFourOfCard { get; set; }
        public string PaymentMethodDescription { get; set; }
    }
}

