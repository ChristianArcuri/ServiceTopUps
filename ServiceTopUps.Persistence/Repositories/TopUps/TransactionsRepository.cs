using System;
using System.Data;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Persistence.Repositories.TopUps
{
    public class TransactionsRepository : ITransactionsRepository
    {
        private readonly ITopUpsTransactionalConnection _connection;
        public TransactionsRepository(ITopUpsTransactionalConnection connection)
        {
            _connection = connection;
        }

        public async Task<TransactionReceiptInfo> GetTransactionForReceiptAsync(string confirmationId)
        {
            return await _connection.QueryFirstOrDefaultAsync<TransactionReceiptInfo>(StoredProcedures.GetTransactionForReceipt, new { confirmationId }, transaction: _connection.GetTransaction(false), commandType: CommandType.StoredProcedure);
        }
        public async Task<CreateTransactionResult> CreateTransactionAsync(CreateTransactionModel request)
        {
            var result = new CreateTransactionResult();
            var parameters = new DynamicParameters(request);
            parameters.Add(nameof(result.TransactionId), result.TransactionId, direction: ParameterDirection.Output);
            parameters.Add(nameof(result.TransactionDetailId), result.TransactionDetailId, direction: ParameterDirection.Output);
            parameters.Add(nameof(result.ReferenceNumber), result.ReferenceNumber, size: 50, direction: ParameterDirection.Output);

            await _connection.ExecuteAsync(StoredProcedures.CreateTransaction, parameters, _connection.GetTransaction(true), commandType: CommandType.StoredProcedure);

            result.TransactionId = parameters.Get<int>(nameof(result.TransactionId));
            result.TransactionDetailId = parameters.Get<int>(nameof(result.TransactionDetailId));
            result.ReferenceNumber = parameters.Get<string>(nameof(result.ReferenceNumber));
            return result;
        }

        public async Task CompleteTransactionAsync(CompleteTransactionModel request)
        {
            var parameters = new DynamicParameters(request);

            await _connection.ExecuteAsync(StoredProcedures.CompleteTransaction, parameters, _connection.GetTransaction(true), commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateTransactionStatusAsync(int transactionId, int status)
        {
            var parameters = new DynamicParameters(new {transactionId, status});

            await _connection.ExecuteAsync(StoredProcedures.UpdateTransactionStatus, parameters, _connection.GetTransaction(true), commandType: CommandType.StoredProcedure);
        }

        public async Task<int> CreatePaymentAsync(CreatePaymentModel paymentModel)
        {
            int paymentId = 0;
            var parameters = new DynamicParameters(paymentModel);
            parameters.Add(nameof(paymentId), paymentId, direction: ParameterDirection.Output);
            await _connection.ExecuteAsync(StoredProcedures.CreatePayment, parameters, _connection.GetTransaction(true), commandType: CommandType.StoredProcedure);
          
            return parameters.Get<int>(nameof(paymentId));
        }

        public async Task<string> GetReceiptDisclaimerAsync(string originState, string legalEntity, int partnerId)
        {
            string receiptDisclaimer = string.Empty;
            var parameters = new DynamicParameters(new { originState, legalEntity, partnerId });
            parameters.Add(nameof(receiptDisclaimer), receiptDisclaimer, direction: ParameterDirection.Output);
            await _connection.ExecuteAsync(StoredProcedures.GetReceiptDisclaimer, parameters, _connection.GetTransaction(false), commandType: CommandType.StoredProcedure);

            return parameters.Get<string>(nameof(receiptDisclaimer));
        }

        public async Task<bool> UserHasTopUpsAsync(int webAgentUserId)
        {
            bool hasTopUps = false;
            var parameters = new DynamicParameters(new { webAgentUserId });
            parameters.Add(nameof(hasTopUps), hasTopUps, direction: ParameterDirection.Output);
            await _connection.ExecuteAsync(StoredProcedures.UserHasTopUps, parameters, _connection.GetTransaction(false), commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>(nameof(hasTopUps));
        }

    }
}

