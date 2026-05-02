using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class CreatePaymentModel
	{
        public int TransactionDetailId { get; set; }
        public int PaymentMethodId { get; set; }
        public int GatewayId { get; set; }
        public string GatewayToken { get; set; }
        public string LegalEntityCode { get; set; }
        public string NameOnCard { get; set; }
        public string LastFour { get; set; }
    }
}

