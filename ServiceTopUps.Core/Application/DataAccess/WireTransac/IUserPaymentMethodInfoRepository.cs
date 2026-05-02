using System;
using ServiceTopUps.Core.Entities.WireTransac;

namespace ServiceTopUps.Core.Application.DataAccess.WireTransac
{
	public interface IUserPaymentMethodInfoRepository
	{
		Task<UserPaymentMethodInfo> GetUserPaymentMethodInfoAsync(int webAgentUserId, int paymentMethodInfoId);
		Task<string> GetPaymentMethodDescriptionAsync(int senderPaymentMethodId, int languageId);
	}
}

