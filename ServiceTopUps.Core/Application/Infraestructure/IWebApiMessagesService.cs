using System;
using Intermex.Online.Common.Services.Definitions.Entities;

namespace ServiceTopUps.Core.Application.Infraestructure
{
	public interface IWebApiMessagesService
	{
        Task<IEnumerable<WebApiMessage>> GetListAsync(int languageId);
    }
}

