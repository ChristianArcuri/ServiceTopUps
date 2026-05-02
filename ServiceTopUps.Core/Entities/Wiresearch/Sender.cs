using System;
namespace ServiceTopUps.Core.Entities.Wiresearch
{
    public class Sender
    {
        public int SearchSenderId { get; set; }
        public int? SenderId { get; set; }
        public int? DataEntrySenderId { get; set; }
        public string SndFullName { get; set; }
        public string SndFirstName { get; set; }
        public string SndLast1 { get; set; }
        public string SndLast2 { get; set; }
        public string SndAddress { get; set; }
        public string SndCountry { get; set; }
        public string SndState { get; set; }
        public string SndCity { get; set; }
        public string SndZip { get; set; }
        public string SndPhone { get; set; }
        public int? LastVersionId { get; set; }
        public int? SenderGroupId { get; set; }
        public bool? NoSecLastName { get; set; }
        public DateTime? DOB { get; set; }
        public string Occupation { get; set; }
        public bool SenderPhotoIdOnFile { get; set; }
        public bool SenderSSOnFile { get; set; }
        public DateTime CREATED { get; set; }
        public string SndEmail { get; set; }
        public bool IsCellPhone { get; set; }
        public int? SameSenderId { get; set; }
        public bool? CRM_LastSender { get; set; }
        public bool? LoyaltyCard { get; set; }
        public string OptStatus { get; set; }
        public int WebAgentUserId { get; set; }
        public string Citizenship { get; set; }
        public string SndAdditionalPhone { get; set; }
        public string OptStatusPromo { get; set; }
        public string LoyaltyCardNumber { get; set; }
        public bool InvalidPhoneNumber { get; set; }
        public string SndPhoneCountryCode { get; set; }
        public bool ZipCodeUpdate { get; set; }
    }
}
