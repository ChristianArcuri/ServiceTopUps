using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Core.Application.DataAccess
{
	public interface IReceiversRepository
	{
		Task<Receiver> GetReceiverByIdAsync(int id);
        Task<SaveRecipientResponse> SaveReceiverAsync(int senderId, string firstName, string lastName, string secondLastName, string phoneNumber);
    }
}

