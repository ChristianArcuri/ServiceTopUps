using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class CreateTransactionModel
	{
        public int WebAgentUserId { get; set; }
        public int AgencyId { get; set; }
        public string AgSenderCode { get; set; }
	    public int RecipientId { get; set; }
        public string OriginCountry { get; set; }
        public string OriginState { get; set; }
        public string OriginCurrency { get; set; }
        public string OriginIPAddress { get; set; }
        public int PartnerId  { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; } 
        public decimal TotalAmount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal AgComission { get; set; }
        public int ProviderId { get; set; }
        public int RegionId { get; set; }
        public int CountryId { get; set; }
        public int ProductId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal SalesTax { get; set; }
        public decimal SalesTaxPercentage { get; set; }
        public string SkuCode { get; set; }
        public int SupplierId { get; set; }
        public decimal TopUpsRecipientAmount { get; set; }
        public string ReceiverPhoneNumber { get; set; }
        public int PromotionId { get; set; }
        public int SenderId { get; set; }
        public string SenderEmailAddress { get; set; }
        public int SenderPaymentMethodId { get; set; }
    }
}

