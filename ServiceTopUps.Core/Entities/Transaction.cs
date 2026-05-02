using System;
namespace ServiceTopUps.Core.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        public int AgencyId { get; set; }
        public int StatusId { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime TransactionDatetime { get; set; }
        public int? WebAgentUserId { get; set; }
        public int SuplierId { get; set; }
        public int RecipientId { get; set; }
        public string OriginCountry { get; set; }
        public string OriginState { get; set; }
        public string OriginIPAddress { get; set; }
        public int TransactionSourceId { get; set; }
        public int PartnerId { get; set; }
        public int? SenderId { get; set; }
        public string SenderEmailAddress { get; set; }
    }
}

