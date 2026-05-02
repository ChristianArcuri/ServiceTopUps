using System;
namespace ServiceTopUps.Core.Entities.Wiresearch
{
    public class Agency
    {
        public int AgencyId { get; set; }
        public string AgencyCode { get; set; }
        public string AgName { get; set; }
        public string LegalEntityCode { get; set; }
        public bool AgSender { get; set; }
        public bool AgPayer { get; set; }
        public string AgCountry { get; set; }
        public string AgState { get; set; }
        public string AgCity { get; set; }
        public string AgZip { get; set; }
        public string AgAddress { get; set; }
        public string AgAddress2 { get; set; }
        public string AgZipPlus4 { get; set; }
        public string AgPhone1 { get; set; }
        public string AgPhone2 { get; set; }
        public string AgFax1 { get; set; }
        public int AgLanguageId { get; set; }
        public bool TestAgency { get; set; }
        public string AgSenderStatus { get; set; }
        public string AgPayerStatus { get; set; }
        public bool? AgDomesticPayer { get; set; }
        public string AgShortName { get; set; }
        public string DoingBusinessAs { get; set; }
        public string StoreType { get; set; }
        public bool? AgWires { get; set; }
        public string AgCurrencyCode { get; set; }
        public int? CoBrandId { get; set; }
        public string OldAgencyCode { get; set; }
        public bool? Teledirect { get; set; }
        public string AgencyLevel { get; set; }
        public bool? AgDailyCommission { get; set; }
        public bool? CanChoosePrice { get; set; }
        public string AgStateAbbr { get; set; }
        public string AgCountryAbbr { get; set; }
        public bool? AllowSuperFX { get; set; }
        public bool? BillPayment { get; set; }
        public bool? OtherChargesManually { get; set; }
        public string AgInstallationKey { get; set; }
        public string CompanyName { get; set; }
        public double? AgMaxAgFee { get; set; }
        public bool AcceptNoFaxBack { get; set; }
        public bool? PayerOnWireRcpForDep { get; set; }
        public bool AcceptFXChange { get; set; }
        public bool AllowSenderPoints { get; set; }
        public bool AllowProdSalesTracking { get; set; }
        public int? PayerWireExpiration { get; set; }
        public bool AllowFlexPrc { get; set; }
        public bool AllowFlexPrcCostToAgent { get; set; }
        public bool AllowFlexPrcCostToCustomer { get; set; }
        public bool? AllowFlexPrcAllowLowerFX { get; set; }
        public bool AllowCFPB { get; set; }
        public short FaxServer { get; set; }
        public short? FaxServerInvoice { get; set; }
        public short? FaxServerMisc { get; set; }
        public bool? WebAgent { get; set; }
        public bool CardDirect { get; set; }
        public bool CardDirectAllowCashBack { get; set; }
        public int? SPMFeePlanId { get; set; }
        public int? CardDirectProvider { get; set; }
        public bool UseCenposKiosk { get; set; }
        public bool AllowFlexPrcCostSharing { get; set; }
        public int FlexPriceCostSharingOptionId { get; set; }
        public int BTImxCommissionPlanId { get; set; }
        public string MonerisPort { get; set; }
        public bool RemoteControlDectectionEnabled { get; set; }
        public bool ChatEnabled { get; set; }
        public string StateLicense { get; set; }
        public bool? AgencyFilterEnabled { get; set; }
        public int? BillPaymentProvider { get; set; }
        public int? RemainingAlertTime { get; set; }
    }

}

