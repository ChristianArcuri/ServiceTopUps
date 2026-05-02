namespace ServiceTopUps.Core.Entities
{
    public partial class WebAgentPartner
    {
        public int PartnerId { get; set; }
        public string? PartnerType { get; set; }
        public string? PartnerName { get; set; }
        public string? PartnerLegalName { get; set; }
        public string? PartnerAddress { get; set; }
        public string? PartnerCity { get; set; }
        public string? PartnerState { get; set; }
        public string? PartnerZipCode { get; set; }
        public string? PartnerCountry { get; set; }
        public string? PartnerPhone { get; set; }
        public string? PartnerLogoPath { get; set; }
        public string? PartnerStatus { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public int? LogChangeInfoId { get; set; }
        public string? PartnerDba { get; set; }
        public string? ReceiptUrl { get; set; }
        public string? PartnerEmail { get; set; }
        public int? PartnerLanguageId { get; set; }
        public string? PartnerInvoiceType { get; set; }
        public bool? PartnerIncludeVoidWiresRptTr { get; set; }
        public bool? PartnerIncludePrevMonthWiresRptTr { get; set; }
    }
}