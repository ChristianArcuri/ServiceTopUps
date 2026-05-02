using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Persistence.Repositories.TopUps
{
	public class RecipientsRepository : IRecipientsRepository
    {
        private readonly ITopUpsTransactionalConnection _connection;
		public RecipientsRepository(ITopUpsTransactionalConnection connection)
		{
            _connection = connection;
		}

        public async Task<int> CreateRecipientAsync(int senderId, string phoneNumber, int partnerId)
        {
            var recipientId = 0;
            var parameters = new DynamicParameters(new { senderId, phoneNumber, partnerId });
            parameters.Add(nameof(recipientId), recipientId, direction: System.Data.ParameterDirection.Output);

            await _connection.ExecuteAsync(StoredProcedures.CreateRecipient, parameters, _connection.GetTransaction(true), commandType: System.Data.CommandType.StoredProcedure);

            return parameters.Get<int>(nameof(recipientId));
        }

        public async Task LinkRecipientAsync(int senderId, int receiverId, string phoneNumber, string email, int partnerId)
        {
            await _connection.ExecuteAsync(StoredProcedures.LinkRecipient, new {senderId, receiverId, phoneNumber, email, partnerId}, _connection.GetTransaction(true), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

