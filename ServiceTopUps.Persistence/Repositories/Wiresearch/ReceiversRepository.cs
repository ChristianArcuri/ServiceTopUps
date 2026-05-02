using System;
using System.Data;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Persistence.Repositories.Wiresearch
{
	public class ReceiverRepository : IReceiversRepository
    {
        private readonly IWiresearchConnection _wireSearchConnection;
        private readonly IWireTransacConnection _wireTransacConnection;
        public ReceiverRepository(IWiresearchConnection wiresearchConnection, IWireTransacConnection wireTransacConnection)
		{
            _wireSearchConnection = wiresearchConnection;
            _wireTransacConnection = wireTransacConnection;
		}

        public async Task<SaveRecipientResponse> SaveReceiverAsync(int senderId, string firstName, string lastName, string secondLastName, string phoneNumber)
        {
            var result = new SaveRecipientResponse();
            var parameters = new DynamicParameters(new { senderId, firstName, lastName, secondLastName, phoneNumber });
            parameters.Add(nameof(result.ReceiverId), result.ReceiverId, direction: ParameterDirection.Output);

            await _wireTransacConnection.ExecuteAsync(StoredProcedures.TopUps_Insert_Receiver, parameters, _wireTransacConnection.GetTransaction(true), commandType: CommandType.StoredProcedure);

            result.ReceiverId = parameters.Get<int>(nameof(result.ReceiverId));
            return result;

        }

        public async Task<Receiver> GetReceiverByIdAsync(int id)
        {
            return await _wireSearchConnection.QueryFirstOrDefaultAsync<Receiver>(StoredProcedures.WebApi_GetReceiver, new { ReceiverId = id }, _wireSearchConnection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}

