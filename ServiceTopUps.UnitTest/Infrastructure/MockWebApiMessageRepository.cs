using ServiceTopUps.Core.Application.DataAccess;
using Intermex.Online.Common.Services.Definitions.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockWebApiMessageRepository : IWebApiMessageRepository
    {
        public static List<WebApiMessage> _messages;

        public MockWebApiMessageRepository()
        {
            _messages = new List<WebApiMessage>();
        }

        public MockWebApiMessageRepository(List<WebApiMessage> messages) 
        {
            _messages = messages;
        }

        public Task<IEnumerable<WebApiMessage>> GetListAsync(int id)
        {
            return Task.FromResult(_messages.Where(x => x.LanguageId == id));
        }
    }
}
