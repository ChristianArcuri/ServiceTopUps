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
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Products;
using ServiceTopUps.Core.Entities.TopUps;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public class RecommendedProvidersQueryHandlerUnitTest : RequestUnitTestBase
    {
        public RecommendedProvidersQueryHandlerUnitTest() : base()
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

        [Theory, MemberData(nameof(RecommendedProvidersQueryData))]
        public async void RecommendedProvidersQuery_Test(
            RecommendedProvidersQuery request,
            RecommendedProvidersQueryResponse response,
            AccountLookupDto accountLookup,
            IEnumerable<string> countryIsos,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockTopUpsService = new Mock<ITopUpsService>();
            mockTopUpsService.Setup(mts => mts.GetAccountLookupAsync(It.IsAny<string>())).ReturnsAsync(accountLookup);

            var mockProvidersRepository = new Mock<IProvidersRepository>();
            mockProvidersRepository.Setup(mds => mds.GetByCountryAsync(It.IsIn(countryIsos))).ReturnsAsync(response?.Providers);
            mockProvidersRepository.Setup(mds => mds.GetByCountryAsync(It.IsNotIn(countryIsos))).ReturnsAsync(new List<Provider>());

            services.AddScoped(s => mockProvidersRepository.Object);
            services.AddScoped(s => mockTopUpsService.Object);
            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new RecommendedProvidersQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<RecommendedProvidersQuery, RecommendedProvidersQueryResponse>(request);

                Assert.Empty(assertValErrors);
                Assert.NotNull(result);
                Assert.Equal(response.Providers?.Where(p => accountLookup.Items.Any(item => item.ProviderCode == p.Code)).ToList(), result.Providers);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> RecommendedProvidersQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    PhoneNumberRequired_Throw_Validations(),
                    PhoneNumberMaxLength_Throw_Validations(),
                    PhoneNumberOnlyDigits_Throw_Validations(),
                    Empty_Response(),
                    Success_Response()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new RecommendedProvidersQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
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
            var request = new RecommendedProvidersQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] PhoneNumberRequired_Throw_Validations()
        {
            var request = new RecommendedProvidersQuery()
            {
                AccountNumber = string.Empty
            };
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.AccountNumber), ErrorMessages.PhoneRequired),
                }
            };
        }

        public static object[] PhoneNumberMaxLength_Throw_Validations()
        {
            var request = new RecommendedProvidersQuery()
            {
                AccountNumber = "91823491872394817239487192349182374"
            };
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.AccountNumber), ErrorMessages.PhoneMaxLength),
                }
            };
        }

        public static object[] PhoneNumberOnlyDigits_Throw_Validations()
        {
            var request = new RecommendedProvidersQuery()
            {
                AccountNumber = "198234kjkih"
            };
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.AccountNumber), ErrorMessages.PhoneOnlyDigits),
                }
            };
        }

        public static object[] Empty_Response()
        {
            var request = new RecommendedProvidersQuery()
            {
                AccountNumber = "12345678"
            };
            return new object[]
            {
                request,
                new RecommendedProvidersQueryResponse(),
                new AccountLookupDto()
                {
                    CountryIso = "MX",
                    Items = new List<AccountLookup>()
                },
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
            };
        }

        public static object[] Success_Response()
        {
            var request = new RecommendedProvidersQuery()
            {
                AccountNumber = "123456789"
            };
            return new object[]
            {
                request,
                new RecommendedProvidersQueryResponse()
                {
                    Providers = new List<Provider>()
                    {
                        new Provider(){ Code = "code" },
                        new Provider(){Code = "codd2"}
                    }
                },
                new AccountLookupDto()
                {
                    CountryIso = "MX",
                    Items = new List<AccountLookup>()
                    {
                        new AccountLookup(){ProviderCode = "code"}
                    }
                },
                MockDingData.GetCountryIsos(),
                new List<KeyValuePair<string, string>>()
            };
        }

    }
}

