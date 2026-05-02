using System;
using ServiceTopUps.Core.Entities;

namespace ServiceTopUps.Core.Application.DataAccess.WireSecurity
{
	public interface IWebAgentUsersRepository
	{
		Task<WebAgentUser> GetUserAsync(int userId);
	}
}

