using System;
namespace ServiceTopUps.Core.Entities
{
    public class TransactionDetail
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? Rate { get; set; }
        public int? PlanId { get; set; }
        public int ProviderId { get; set; }
        public int RecipientId { get; set; }
        public int TopUpCurrencyId { get; set; }
        public int RegionId { get; set; }
        public int CountryId { get; set; }
        public int? ProductId { get; set; }
        public int? PromotionId { get; set; }
        public int? ErrorCodeId { get; set; }
        public decimal? SalesTax { get; set; }
        public decimal? SalesTaxPercentage { get; set; }
        public string SkuCode { get; set; }
        public decimal? TopupRecipientAmount { get; set; }
        public string ReferenceNumber { get; set; }
    }
}

