using System;
using Dapper;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;
using ServiceTopUps.Core.Entities.WireTransac;

namespace ServiceTopUps.Persistence.Repositories.WireTransac
{
	public class UserPaymentMethodInfoRepository : IUserPaymentMethodInfoRepository
	{
        private readonly IWireTransacConnection _wireTransacConnection;
        private readonly IWiresearchConnection _wireSearchConnection;
		public UserPaymentMethodInfoRepository(IWireTransacConnection wireTransacConnection, IWiresearchConnection wiresearchConnection)
		{
            _wireTransacConnection = wireTransacConnection;
            _wireSearchConnection = wiresearchConnection;
		}

        public async Task<UserPaymentMethodInfo> GetUserPaymentMethodInfoAsync(int webAgentUserId, int userPaymentMethodId)
        {
            return await _wireTransacConnection.QueryFirstOrDefaultAsync<UserPaymentMethodInfo>(StoredProcedures.GetUserPaymentMethod, new {webAgentUserId, userPaymentMethodId}, _wireTransacConnection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<string> GetPaymentMethodDescriptionAsync(int senderPaymentMethodId, int languageId)
        {
            string paymentMethodDescription = string.Empty;
            var parameters = new DynamicParameters(new { senderPaymentMethodId, languageId });
            parameters.Add(nameof(paymentMethodDescription), paymentMethodDescription, size: 500, direction: System.Data.ParameterDirection.Output);

            await _wireSearchConnection.ExecuteAsync(StoredProcedures.WebApi_GetPaymentMethodDescription, parameters, _wireSearchConnection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);

            return parameters.Get<string>(nameof(paymentMethodDescription));
        }
    }
}

