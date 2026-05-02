using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Infraestructure;

namespace ServiceTopUps.UnitTest.Infrastructure
{
	public class MockWebApiMessagesService : IWebApiMessagesService
    {
        ICacheService cacheService;
        IUnitOfWork unitOfWork;
		public MockWebApiMessagesService(IUnitOfWork unitOfWork, ICacheService cacheService)
		{
            this.cacheService = cacheService;
            this.unitOfWork = unitOfWork;
		}

        public Task<IEnumerable<WebApiMessage>> GetListAsync(int languageId)
        {
            return cacheService.Get("fakekey", async () => await unitOfWork.WebApiMessageRepository.GetListAsync(languageId));
        }
    }
}

