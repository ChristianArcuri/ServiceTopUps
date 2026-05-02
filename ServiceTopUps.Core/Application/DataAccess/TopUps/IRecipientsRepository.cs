using System;
namespace ServiceTopUps.Core.Application.DataAccess.TopUps
{
	public interface IRecipientsRepository
	{
		Task LinkRecipientAsync(int senderId, int receiverId, string phoneNumber, string email, int partnerId);
		Task<int> CreateRecipientAsync(int senderId, string phoneNumber, int partnerId);
	}
}

