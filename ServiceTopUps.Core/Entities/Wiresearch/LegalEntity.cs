using System;
namespace ServiceTopUps.Core.Entities.Wiresearch
{
    public class LegalEntity
    {
        public int RecordID { get; set; }
        public string LegalEntityCode { get; set; }
        public string LegalEntityName { get; set; }
        public int? LEPayerId { get; set; }
        public string LEPayerCode { get; set; }
        public string CurrencyCode { get; set; }
        public string LegalEntityType { get; set; }
        public string LegalEntityAddress { get; set; }
        public string LEState { get; set; }
        public string LECity { get; set; }
        public string LEZip { get; set; }
        public string LEPhoneNumber { get; set; }
        public string LEAgContactPhoneNumber { get; set; }
        public string LECustomerPhoneNumber { get; set; }
        public string LegalEntityDBA { get; set; }
    }

}

