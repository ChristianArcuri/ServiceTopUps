using System;
using ServiceTopUps.Core.Entities.Wiresearch;

namespace ServiceTopUps.Core.Application.DataAccess.Wiresearch
{
    public interface ISendersRepository
    {
        Task<Sender> GetSenderByWebAgentUserIdAsync(int webAgentUserId);
    }
}

