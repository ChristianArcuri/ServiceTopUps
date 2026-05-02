using System;
using System.Collections.Generic;
using System.Linq;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases;
using ServiceTopUps.Core.Entities.TopUps;

using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
	public class ProvidersQueryHandlerUnitTest : RequestUnitTestBase
    {
		public ProvidersQueryHandlerUnitTest() : base()
        {
            services.AddScoped(p => new Mock<IUnitOfWork>().Object);
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            services.AddScoped<ISwitchChannelRepository>(p => new MockSwitchChannelRepository());
            services.AddScoped<IWebAgentPartnerRepository>(p => new MockWebAgentPartnerRepository());
            services.AddScoped<IWebApiMessagesService, MockWebApiMessagesService>();
            services.AddScoped<IPartnerAndChannelService, MockPartnerAndChannelService>();
            services.AddSingleton<ILoggerService, MockLoggerService>();
            services.AddSingleton<ICacheService, MockCacheService>();
            services.AddScoped<Core.Application.DataAccess.Wiresearch.IWebApiMessageRepository>(p => new MockWebApiMessageRepository(new List<WebApiMessage>()));
            services.AddScoped<IUnitOfWork, MockUnitOfWork>();
        }

        [Theory, MemberData(nameof(ProvidersQueryData))]
        public async void ProvidersQuery_Test(
            ProvidersQuery request,
            ProvidersQueryResponse response,
            IEnumerable<string> countryIsos,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockProvidersRepository = new Mock<IProvidersRepository>();
            mockProvidersRepository.Setup(mds => mds.GetByCountryAsync(It.IsIn(countryIsos))).ReturnsAsync(response?.Providers);
            mockProvidersRepository.Setup(mds => mds.GetByCountryAsync(It.IsNotIn(countryIsos))).ReturnsAsync(new List<Provider>());

            services.AddScoped(s => mockProvidersRepository.Object);
            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new ProvidersQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<ProvidersQuery, ProvidersQueryResponse>(request);

                Assert.Empty(assertValErrors);
                Assert.NotNull(result);
                Assert.Equal(response.Providers, result.Providers);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> ProvidersQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    CountryIsoRequired_Throw_Validations(),
                    Empty_Response(),
                    Success_Response()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new ProvidersQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid),
                }
            };
        }

        public static object[] ChannelId_Throw_Validations()
        {
            var request = new ProvidersQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] CountryIsoRequired_Throw_Validations()
        {
            var request = new ProvidersQuery()
            {
                AccountNumber = string.Empty
            };
            return new object[]
            {
                request,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.CountryIso), ErrorMessages.CountryIsoRequired),
                }
            };
        }

        public static object[] Empty_Response()
        {
            var request = new ProvidersQuery()
            {
                CountryIso = "UKNOWN",
                AccountNumber = string.Empty
            };
            return new object[]
            {
                request,
                new ProvidersQueryResponse()
                {
                    Providers = new List<Provider>()
                },
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
            };
        }

        public static object[] Success_Response()
        {
            var countryIsos = MockDingData.GetCountryIsos();
            var request = new ProvidersQuery()
            {
                CountryIso = countryIsos.FirstOrDefault(),
                AccountNumber = string.Empty
            };
            return new object[]
            {
                request,
                new ProvidersQueryResponse()
                {
                    Providers = new List<Provider>()
                    {
                        new Provider(){ Code = "code" }
                    }
                },
                countryIsos,
                new List<KeyValuePair<string, string>>()
            };
        }

    }
}

