using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class CompleteTransactionModel
	{
		public int TransactionId { get; set; }
		public string SupplierTransactionId { get; set; }
		public decimal CommissionApplied { get; set; }
	}
}

