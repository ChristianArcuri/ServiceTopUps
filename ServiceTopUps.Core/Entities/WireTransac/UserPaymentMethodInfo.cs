using System;
namespace ServiceTopUps.Core.Entities.WireTransac
{
    public class UserPaymentMethodInfo
    {
        public int UserPaymentMethodInfoId { get; set; }
        public int? WebAgentUserId { get; set; }
        public int? SenderPaymentMethodId { get; set; }
        public string SenderPaymentMethodDesc { get; set; }
        public string AbaCode { get; set; }
        public string AccountNumber { get; set; }
        public char? AccountType { get; set; }
        public string AcculynkToken { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? PendingBalance { get; set; }
        public char? SenderPaymentMethodStatus { get; set; }
        public bool? BankAccountVerifiedOK { get; set; }
        public string StatementAddress { get; set; }
        public string StatementCountry { get; set; }
        public string StatementState { get; set; }
        public string StatementCity { get; set; }
        public string StatementZipCode { get; set; }
        public string AccVerifResult { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? LastTransactionDate { get; set; }
        public string LegalEntityCode { get; set; }
        public string CardTypeCode { get; set; }
        public string LastFourOfCard { get; set; }
        public bool? PinElegible { get; set; }
        public int? LogChangeInfoId { get; set; }
        public bool? CardNumCopyPaste { get; set; }
        public string NameOnTheCard { get; set; }
        public int? GatewayId { get; set; }
        public string GatewayToken { get; set; }
    }
}

