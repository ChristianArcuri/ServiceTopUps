using Intermex.Online.Common.Services.Definitions.Entities;

namespace ServiceTopUps.Core.Application.DataAccess.Wiresearch
{
    public interface IWebApiMessageRepository
    { 
        Task<IEnumerable<WebApiMessage>> GetListAsync(int languageId);
    }
}
