using AutoMapper;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases.Countries;
using ServiceTopUps.Core.Entities.TopUps;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ServiceTopUps.UnitTest.Application.Countries
{
    public class GetCountriesQueryHandlerUnitTest : RequestUnitTestBase
    {
        public GetCountriesQueryHandlerUnitTest() : base()
        {
            services.AddScoped(p => new Mock<IUnitOfWork>().Object);
            services.AddScoped<ISwitchChannelRepository>(p => new MockSwitchChannelRepository());
            services.AddScoped<IWebAgentPartnerRepository>(p => new MockWebAgentPartnerRepository());
            services.AddScoped<IWebApiMessagesService, MockWebApiMessagesService>();
            IServiceCollection serviceCollection = services.AddScoped<IPartnerAndChannelService, MockPartnerAndChannelService>();
            services.AddSingleton<ILoggerService, MockLoggerService>();
            services.AddSingleton<ICacheService, MockCacheService>();
            services.AddScoped<Core.Application.DataAccess.Wiresearch.IWebApiMessageRepository>(p => new MockWebApiMessageRepository(new List<WebApiMessage>()));
            services.AddScoped<IUnitOfWork, MockUnitOfWork>();
        }

        [Theory, MemberData(nameof(GetCountriesQueryData))]
        public async Task GetCountriesQueryUnitTest(
            GetCountriesQuery request,
            GetCountriesQueryResponse response,
            IEnumerable<CountryWithAdditionalIdi> countries,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockCountriesRepository = new Mock<ICountriesRepository>();
            mockCountriesRepository.Setup(mds => mds.GetCountriesWithAdditionalidiAsync()).ReturnsAsync(countries);

            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(mm => mm.Map<IEnumerable<CountryResponse>>(It.IsAny<IEnumerable<CountryWithAdditionalIdi>>())).Returns(response?.CountryResponse);

            services.AddScoped(s => mockMapper.Object);
            services.AddScoped(s => mockCountriesRepository.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new GetCountriesQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<GetCountriesQuery, GetCountriesQueryResponse>(request);

                Assert.Empty(assertValErrors);
                Assert.NotNull(result);
                Assert.Equal(response.CountryResponse, result.CountryResponse);
            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> GetCountriesQueryData
        {
            get
            {
                return
                [
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    Empty_Response(),
                    Success_Response()
                ];
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new GetCountriesQuery();
            request.SetPartnerId(3);
            return
            [
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid),
                }
            ];
        }

        public static object[] ChannelId_Throw_Validations()
        {
            var request = new GetCountriesQuery();
            request.SetChannelId(3);
            return
            [
            request,
            null,
            null,
            new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
            }
            ];
        }

        public static object[] Empty_Response()
        {
            return
            [
            new GetCountriesQuery() { },
            new GetCountriesQueryResponse()
            {
                CountryResponse = new List<CountryResponse>(),
            },
            new List<CountryWithAdditionalIdi>(){ },
            new List<KeyValuePair<string, string>>()
            ];
        }

        public static object[] Success_Response()
        {
            return
            [
            new GetCountriesQuery() { },
            new GetCountriesQueryResponse()
            {
                CountryResponse = new List<CountryResponse>()
                {
                    new CountryResponse(){ Iso = "code", Name = "name" },
                }
            },
            new List<CountryWithAdditionalIdi>()
                {
                    new CountryWithAdditionalIdi(){ Iso = "code", Name = "name" }
                },
            new List<KeyValuePair<string, string>>()
            ];
        }

    }
}
