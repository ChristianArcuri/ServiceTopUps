using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class TransferRecord
	{
        public TransferId TransferId { get; set; }
		public string SkuCode { get; set; }
		public Price Price { get; set; }
		public decimal CommissionApplied { get; set; }
		public DateTime StartedUtc { get; set; }
		public DateTime CompletedUtc { get; set; }
		public string ProcessingState { get; set; }
		public string ReceiptText { get; set; }
		public object ReceiptParams { get; set; }
		public string AccountNumber { get; set; }
    }

	public class TransferId
	{
		public string TransferRef { get; set; }
		public string DistributorRef { get; set; }
    }
}

