using System;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
	public interface ITransactionsRepository
	{
		Task<TransactionReceiptInfo> GetTransactionForReceiptAsync(string confirmationId);
		Task<CreateTransactionResult> CreateTransactionAsync(CreateTransactionModel request);
        Task CompleteTransactionAsync(CompleteTransactionModel request);
		Task UpdateTransactionStatusAsync(int transactionId, int status);
		Task<int> CreatePaymentAsync(CreatePaymentModel paymentModel);
		Task<string> GetReceiptDisclaimerAsync(string originState, string legalEntity, int partnerId);
		Task<bool> UserHasTopUpsAsync(int webAgentUserId);
    }
}

