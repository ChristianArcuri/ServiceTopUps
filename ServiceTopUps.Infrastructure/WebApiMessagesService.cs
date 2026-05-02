using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;

namespace ServiceTopUps.Infrastructure
{
    public class WebApiMessagesService : IWebApiMessagesService
    {
        private readonly ICacheService _cacheService;
        private readonly IUnitOfWork _unitOfWork;
        public WebApiMessagesService(ServiceFactory serviceFactory)
		{
            _cacheService = serviceFactory.GetInstance<ICacheService>();
            _unitOfWork = serviceFactory.GetInstance<IUnitOfWork>();
		}

        public async Task<IEnumerable<WebApiMessage>> GetListAsync(int languageId)
        {
            var key =  $"{AppConstants.Api.Foundation.Key}{AppConstants.Api.Foundation.ApiMessages}-{languageId}";
            return await _cacheService.Get(key, async () => await _unitOfWork.WebApiMessageRepository.GetListAsync(languageId));
        }
    }
}

