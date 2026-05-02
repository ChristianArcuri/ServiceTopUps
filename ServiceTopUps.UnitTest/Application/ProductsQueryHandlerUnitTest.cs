using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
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
using ServiceTopUps.Core.Application.Use_Cases;
using ServiceTopUps.Core.Entities.TopUps;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public class ProductsQueryHandlerUnitTest : RequestUnitTestBase
    {
        public ProductsQueryHandlerUnitTest() : base()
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

        [Theory, MemberData(nameof(ProductsQueryData))]
        public async void ProductsQuery_Test(
            ProductsQuery request,
            ProductsQueryResponse response,
            IEnumerable<ProductWithDescription> products,
            IEnumerable<string> providerCodes,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository.Setup(mds => mds.GetByProviderWithDescriptionAsync(It.IsIn(providerCodes), It.IsAny<int>())).ReturnsAsync(products);
            mockProductsRepository.Setup(mds => mds.GetByProviderWithDescriptionAsync(It.IsNotIn(providerCodes), It.IsAny<int>())).ReturnsAsync(new List<ProductWithDescription>());
            mockProductsRepository.Setup(mds => mds.GetProductsBundlesAsync(It.IsIn(providerCodes))).ReturnsAsync(response?.Bundles);

            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(mm => mm.Map<Product>(It.IsAny<ProductWithDescription>()));
            mockMapper.Setup(mm => mm.Map<IEnumerable<Product>>(It.IsAny<IEnumerable<ProductWithDescription>>())).Returns(response?.Products);

            services.AddScoped(s => mockMapper.Object);
            services.AddScoped(s => mockProductsRepository.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new ProductsQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<ProductsQuery, ProductsQueryResponse>(request);

                Assert.Empty(assertValErrors);
                Assert.NotNull(result);
                Assert.Equal(response.Products, result.Products);
                Assert.Equal(response.Bundles, result.Bundles);
            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> ProductsQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    ProviderCodeRequired_Throw_Validations(),
                    ProviderCodeInvalid_Throw_Validations(),
                    Empty_Response(),
                    Success_Response()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new ProductsQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetProviderCodes(),
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid),
                }
            };
        }

        public static object[] ChannelId_Throw_Validations()
        {
            var request = new ProductsQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetProviderCodes(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] ProviderCodeRequired_Throw_Validations()
        {
            var request = new ProductsQuery()
            {
                ProviderCode = string.Empty
            };
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetProviderCodes(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.ProviderCode), ErrorMessages.ProviderCodeRequired),
                }
            };
        }

        public static object[] ProviderCodeInvalid_Throw_Validations()
        {
            var request = new ProductsQuery()
            {
                ProviderCode = "jlakjsdf"
            };
            return new object[]
            {
                request,
                null,
                null,
                MockDingData.GetProviderCodes(),
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.ProviderCode), ErrorMessages.ProviderCodeInvalid),
                }
            };
        }

        public static object[] Empty_Response()
        {
            var request = new ProductsQuery()
            {
                ProviderCode = "UKNOWN"
            };
            return new object[]
            {
                request,
                new ProductsQueryResponse()
                {
                    Products = new List<Product>(),
                    Bundles = new List<Bundle>()
                },
                new List<ProductWithDescription>(),
                MockDingData.GetProviderCodes(),
                new List<KeyValuePair<string, string>>()
            };
        }

        public static object[] Success_Response()
        {
            var providerCodes = MockDingData.GetProviderCodes();
            var request = new ProductsQuery()
            {
                ProviderCode = providerCodes.FirstOrDefault()
            };
            return new object[]
            {
                request,
                new ProductsQueryResponse()
                {
                    Products = new List<Product>()
                    {
                        new Product(){ ProviderCode = "code", SkuCode = "SkuCode" },
                    },
                    Bundles = new List<Bundle>()
                    {
                        new Bundle(){ Id = 1, Name="bundle" }
                    }
                },
                new List<ProductWithDescription>()
                    {
                        new ProductWithDescription(){ ProviderCode = "code", SkuCode = "SkuCode" }
                    },
                providerCodes,
                new List<KeyValuePair<string, string>>()
            };
        }

    }
}

