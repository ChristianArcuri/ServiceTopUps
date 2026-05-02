using System;
namespace ServiceTopUps.Core.Application.Request
{
	public class PaymentRequest
	{
		public int Product { get; set; }
		public string TransactionId { get; set; }
	}
}

