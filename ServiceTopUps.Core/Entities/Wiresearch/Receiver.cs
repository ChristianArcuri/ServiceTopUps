using System;
namespace ServiceTopUps.Core.Entities.Wiresearch
{
    public class Receiver
    {
        public int SearchReceiverId { get; set; }
        public int ReceiverId { get; set; }
        public int? DataEntryReceiverId { get; set; }
        public int ReceiverGroupId { get; set; }
        public string RcvFullName { get; set; }
        public string RcvFirstName { get; set; }
        public string RcvLast1 { get; set; }
        public string RcvLast2 { get; set; }
        public string RcvAddress { get; set; }
        public string RcvCountry { get; set; }
        public string RcvState { get; set; }
        public string RcvCity { get; set; }
        public string RcvZip { get; set; }
        public string RcvPhone { get; set; }
        public bool NoSecLastName { get; set; }
        public int LastVersionID { get; set; }
        public string CPF { get; set; }
        public DateTime? RcvDOB { get; set; }
        public bool? IsCellPhone { get; set; }
        public string RcvAdditionalPhone { get; set; }
        public bool RcvShow { get; set; }
        public string Nickname { get; set; }
        public bool IsFavorite { get; set; }
    }
}

