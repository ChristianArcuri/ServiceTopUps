using System;
namespace ServiceTopUps.Core.Application.Common
{
	public enum TransactionStatus
	{
		IN_PROCESS = 1,
		PAID = 2,
		PENDING_REFUND = 3,
		SUCCESS = 4,
		VOID = 5,
		REFUNDED = 6
	}
}

