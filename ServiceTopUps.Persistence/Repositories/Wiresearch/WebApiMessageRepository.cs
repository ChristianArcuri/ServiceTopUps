using Dapper;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;

namespace ServiceTopUps.Persistence.Repositories.Wiresearch
{
    public class WebApiMessageRepository : IWebApiMessageRepository
    {
        private readonly IWiresearchConnection _connection;
        public WebApiMessageRepository(IWiresearchConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<WebApiMessage>> GetListAsync(int languageId)
        {
            return await _connection.QueryAsync<WebApiMessage>(StoredProcedures.WebApi_GetMessages, new {LanguageId= languageId}, _connection.GetTransaction(false), commandType: System.Data.CommandType.StoredProcedure);
        }
    }
}
