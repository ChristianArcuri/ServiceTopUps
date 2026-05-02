using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class CreateTransactionResult
	{
		public int TransactionId { get; set; }
		public int TransactionDetailId { get; set; }
		public string ReferenceNumber { get; set; }
	}
}