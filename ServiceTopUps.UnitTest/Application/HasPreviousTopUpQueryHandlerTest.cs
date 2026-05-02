using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Transaction;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
	public class HasPreviousTopUpQueryHandlerTest : RequestUnitTestBase
    {
		public HasPreviousTopUpQueryHandlerTest() : base()
		{
		    services.AddScoped<ISwitchChannelRepository>(p => new MockSwitchChannelRepository());
            services.AddScoped<IWebAgentPartnerRepository>(p => new MockWebAgentPartnerRepository());
            services.AddScoped<IWebApiMessagesService, MockWebApiMessagesService>();
            services.AddScoped<IPartnerAndChannelService, MockPartnerAndChannelService>();
            services.AddSingleton<ILoggerService, MockLoggerService>();
            services.AddSingleton<ICacheService, MockCacheService>();
            services.AddScoped<Core.Application.DataAccess.Wiresearch.IWebApiMessageRepository>(p => new MockWebApiMessageRepository(new List<Online.Common.Services.Definitions.Entities.WebApiMessage>()));
            services.AddScoped<IUnitOfWork, MockUnitOfWork>();
		}
        [Theory, MemberData(nameof(HasPreviosTopUpData))]
        public async Task HasPreviousTopUpQuery_Test(
            HasPreviousTopUpQuery request,
            HasPreviousTopUpQueryResponse response,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
        )
        {
            var mockTransactionsRepository = new Mock<ITransactionsRepository>();
            mockTransactionsRepository.Setup(mts => mts.UserHasTopUpsAsync(It.IsAny<int>())).ReturnsAsync(response is not null && response.HasPreviousTopUp);

            services.AddScoped(s => mockTransactionsRepository.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new HasPreviousTopUpQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<HasPreviousTopUpQuery, HasPreviousTopUpQueryResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response.HasPreviousTopUp, result.HasPreviousTopUp);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }
        public static IEnumerable<object[]> HasPreviosTopUpData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    HasPreviousTopup_True(),
                    HasPreviousTopup_False()
                };
            }
        }
        public static object[] PartnerId_Throw_Validations()
        {
            var request = new HasPreviousTopUpQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid),
                }
            };
        }

        public static object[] ChannelId_Throw_Validations()
        {
            var request = new HasPreviousTopUpQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }
        public static object[] HasPreviousTopup_True()
        {
            var request = new HasPreviousTopUpQuery();
            return new object[]
            {
                request,
                new HasPreviousTopUpQueryResponse(){HasPreviousTopUp= true},
                null
            };
        }
        public static object[] HasPreviousTopup_False()
        {
            var request = new HasPreviousTopUpQuery();
            return new object[]
            {
                request,
                new HasPreviousTopUpQueryResponse(){HasPreviousTopUp= false},
                null
            };
        }
    }

}

