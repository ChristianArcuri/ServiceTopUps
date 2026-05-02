using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class TransferRecordDto
	{
        public TransferId TransferId { get; set; }
        public string SkuCode { get; set; }
        public Price Price { get; set; }
        public DateTime StartedUtc { get; set; }
        public DateTime CompletedUtc { get; set; }
        public string ProcessingState { get; set; }
        public string ReceiptText { get; set; }
        public object ReceiptParams { get; set; }
        public string AccountNumber { get; set; }
    }
}

