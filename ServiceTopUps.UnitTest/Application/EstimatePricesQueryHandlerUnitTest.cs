using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.Use_Cases.EstimatePrices;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public class EstimatesPriceQueryHandlerUnitTest : RequestUnitTestBase
    {
        public EstimatesPriceQueryHandlerUnitTest() : base()
        {
            services.AddScoped<ISwitchChannelRepository>(p => new MockSwitchChannelRepository());
            services.AddScoped<IWebAgentPartnerRepository>(p => new MockWebAgentPartnerRepository());
            services.AddScoped<IWebApiMessagesService, MockWebApiMessagesService>();
            services.AddScoped<IPartnerAndChannelService, MockPartnerAndChannelService>();
            services.AddSingleton<ILoggerService, MockLoggerService>();
            services.AddSingleton<ICacheService, MockCacheService>();
            services.AddScoped<Core.Application.DataAccess.Wiresearch.IWebApiMessageRepository>(p => new MockWebApiMessageRepository(new List<WebApiMessage>()));
            services.AddScoped<IUnitOfWork, MockUnitOfWork>();
        }

        [Theory, MemberData(nameof(EstimatePriceQueryData))]
        public async void EstimatePriceQuery_Test(
            EstimatePricesQuery request,
            EstimatePricesQueryResponse response,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {

            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(mm => mm.Map<EstimatePricesQueryResponse>(It.IsAny<Price>())).Returns(response);
            var mockDingService = new Mock<ITopUpsService>();
            mockDingService.Setup(mds => mds.EstimatePriceAsync(It.IsAny<EstimatePricesQuery>())).ReturnsAsync(response);

            services.AddScoped(s => mockDingService.Object);
            services.AddScoped(s => mockMapper.Object);
            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new EstimatePricesQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<EstimatePricesQuery, EstimatePricesQueryResponse>(request);

                Assert.Empty(assertValErrors);
                Assert.NotNull(result);
                Assert.Equal(response, result);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> EstimatePriceQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    SendValueInvalid_Throw_Validations(),
                    SendCurrencyIsoRequired_Throw_Validations(),
                    SkuCodeRequired_Throw_Validations(),
                    Success_Response()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new EstimatePricesQuery();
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
            var request = new EstimatePricesQuery();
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

        public static object[] SendValueInvalid_Throw_Validations()
        {
            var request = new EstimatePricesQuery();
            return new object[]
            {
                request,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SendValue), ErrorMessages.SendValueInvalid),
                }
            };
        }

        public static object[] SendCurrencyIsoRequired_Throw_Validations()
        {
            var request = new EstimatePricesQuery()
            {
                SendValue = 1
            };
            return new object[]
            {
                request,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SendCurrencyIso), ErrorMessages.SendCurrencyIsoRequired),
                }
            };
        }

        public static object[] SkuCodeRequired_Throw_Validations()
        {
            var request = new EstimatePricesQuery()
            {
                SendValue = 1,
                SendCurrencyIso = "MON"
            };
            return new object[]
            {
                request,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SkuCode), ErrorMessages.SkuCodeRequired),
                }
            };
        }

        public static object[] Success_Response()
        {
            var request = new EstimatePricesQuery()
            {
                SendValue = 1,
                SendCurrencyIso = "MON",
                SkuCode = "SKU"
            };
            return new object[]
            {
                request,
                new EstimatePricesQueryResponse()
                {
                    SendValue = request.SendValue,
                    SendCurrencyIso = request.SendCurrencyIso,
                    ReceiveCurrencyIso = "RMON",
                    ReceiveValue = 17.3M
                },
                new List<KeyValuePair<string, string>>()
            };
        }

    }
}

