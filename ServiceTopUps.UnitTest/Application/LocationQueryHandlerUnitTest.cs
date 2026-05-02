using System;
using System.Collections.Generic;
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
using ServiceTopUps.Core.Application.UseCases.Location;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
	public class LocationQueryHandlerUnitTest : RequestUnitTestBase
    {
		public LocationQueryHandlerUnitTest() : base()
		{
            services.AddScoped(p => new Mock<IUnitOfWork>().Object);
            services.AddScoped<ISwitchChannelRepository>(p => new MockSwitchChannelRepository());
            services.AddScoped<IWebAgentPartnerRepository>(p => new MockWebAgentPartnerRepository());
            services.AddScoped<IWebApiMessagesService, MockWebApiMessagesService>();
            services.AddScoped<IPartnerAndChannelService, MockPartnerAndChannelService>();
            services.AddSingleton<ILoggerService, MockLoggerService>();
            services.AddSingleton<ICacheService, MockCacheService>();
            services.AddScoped<Core.Application.DataAccess.Wiresearch.IWebApiMessageRepository>(p => new MockWebApiMessageRepository(new List<WebApiMessage>()));
            services.AddScoped<IUnitOfWork, MockUnitOfWork>();
        }
        [Theory, MemberData(nameof(LocationQueryData))]
        public async void ProductsQuery_Test(
            LocationQuery request,
            LocationResponse response,
            LocationModel locationResponse,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockLocationService = new Mock<ILocationService>();
            mockLocationService.Setup(mls => mls.GetLocationHashAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<bool>())).ReturnsAsync(locationResponse);
            mockLocationService.Setup(mls => mls.GetLocationAsync(It.IsAny<int>(), It.IsAny<int>(), It.Is<string>(p => p.Equals(locationResponse.Hash)))).ReturnsAsync(locationResponse);

            var mockConfigParamRepository = new Mock<IConfigParamRepository>();
            mockConfigParamRepository.Setup(mcpr => mcpr.GetConfigurationByKeyAsync(It.IsAny<string>()));

            services.AddScoped(s => mockLocationService.Object);
            services.AddScoped(s => mockConfigParamRepository.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new LocationQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<LocationQuery, LocationResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response.IsAvailable, result.IsAvailable);
                Assert.Equal(response.Hash, result.Hash);
            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> LocationQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    IpAddress_Throw_Validations(),
                    Latitude_Throw_Validations(),
                    Longitude_Throw_Validations(),
                    Success()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new LocationQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid),
                }
            };
        }

        public static object[] ChannelId_Throw_Validations()
        {
            var request = new LocationQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] IpAddress_Throw_Validations()
        {
            var request = new LocationQuery()
            {
                IpAddress="12345"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.IpAddress), ErrorMessages.IpInvalid),
                }
            };
        }

        public static object[] Latitude_Throw_Validations()
        {
            var request = new LocationQuery()
            {
                IpAddress = "121.0.0.0",
                Latitude = 12345,
                Longitude = -70.1m
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.Latitude), ErrorMessages.LatitudeInvalid),
                }
            };
        }
        public static object[] Longitude_Throw_Validations()
        {
            var request = new LocationQuery()
            {
                IpAddress = "121.0.0.0",
                Latitude = 40.4m,
                Longitude = 12345
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.Longitude), ErrorMessages.LongitudeInvalid),
                }
            };
        }
        public static object[] Success()
        {
            var hash = new Guid().ToString();
            var request = new LocationQuery()
            {
                IpAddress = "121.0.0.0",
                Latitude = 40.4m,
                Longitude = -70.1m
            };
            return new object[]
            {
                request,
                new LocationResponse()
                {
                    Hash = hash,
                    IsAvailable= true
                },
                new LocationModel()
                {
                    Hash = hash,
                    IsLocationAvailable = true
                },
                null
            };
        }

    }
}

