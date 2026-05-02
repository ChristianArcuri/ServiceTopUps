using System;
using System.Collections.Generic;
using AutoMapper;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Receipt;
using ServiceTopUps.Core.Application.UseCases.Transaction;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Entities.TopUps;
using ServiceTopUps.Core.Entities.Wiresearch;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public class GetTransactionQueryHandlerUnitTest : RequestUnitTestBase
    {
        public GetTransactionQueryHandlerUnitTest() : base()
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


        [Theory, MemberData(nameof(TransactionQueryData))]
        public async void GetTransactionQueryHandler_Test(
            TransactionQuery request,
            TransactionQueryResponse response,
            TransactionReceiptInfo transactionWithDetail,
            ProductReceiptInfo product,
            bool promoEnabled,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(mm => mm.Map<TopUpsDetailModel>(It.IsAny<TransactionReceiptInfo>())).Returns(new TopUpsDetailModel());
            mockMapper.Setup(mm => mm.Map(It.IsAny<ProductReceiptInfo>(), It.IsAny<TopUpsDetailModel>())).Returns(new TopUpsDetailModel());
            mockMapper.Setup(mm => mm.Map<TransactionQueryResponse>(It.IsAny<TopUpsDetailModel>())).Returns(response);

            var mockTransactionRepository = new Mock<ITransactionsRepository>();
            mockTransactionRepository.Setup(mts => mts.GetTransactionForReceiptAsync(It.Is<string>(s => s == transactionWithDetail.SupplierTransactionConfirmationId))).ReturnsAsync(transactionWithDetail);

            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository.Setup(mpp => mpp.GetProductForReceiptAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(product);

            var mockConfigurationRepository = new Mock<IConfigParamRepository>();
            mockConfigurationRepository.Setup(mcr => mcr.GetConfigurationByPartnerAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(new ConfigParam());

            var mockFeatureFlagService = new Mock<IFeatureFlagService>();
            mockFeatureFlagService.Setup(mffs => mffs.CheckFlag(It.IsAny<string>())).Returns(promoEnabled);

            var mockUserPaymentMethodInfoRepository = new Mock<IUserPaymentMethodInfoRepository>();
            mockUserPaymentMethodInfoRepository.Setup(mupmir => mupmir.GetPaymentMethodDescriptionAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(string.Empty);

            services.AddScoped(s => mockTransactionRepository.Object);
            services.AddScoped(s => mockProductsRepository.Object);
            services.AddScoped(s => mockConfigurationRepository.Object);
            services.AddScoped(s => mockMapper.Object);
            services.AddScoped(s => mockFeatureFlagService.Object);
            services.AddScoped(s => mockUserPaymentMethodInfoRepository.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new TransactionQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<TransactionQuery, TransactionQueryResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response, result);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }

        }

        public static IEnumerable<object[]> TransactionQueryData
        {
            get
            {
                return new[]
                {
                    //PartnerId_Throw_Validations(),
                    //ChannelId_Throw_Validations(),
                    //PinNumber_Throw_Required(),
                    //PinNumber_Throw_Invalid(),
                    GetReceipt_Success()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new TransactionQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
                null,
                null,
                false,
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(AppConstants.PartnerId, Online.Common.Services.Definitions.Common.ErrorMessages.PartnerIdInvalid),
                }
            };
        }

        public static object[] ChannelId_Throw_Validations()
        {
            var request = new TransactionQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                null,
                null,
                false,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] PinNumber_Throw_Required()
        {
            var request = new TransactionQuery();
            return new object[]
            {
                request,
                null,
                null,
                null,
                false,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PinNumber), ErrorMessages.PinNumberRequired),
                }
            };
        }

        public static object[] PinNumber_Throw_Invalid()
        {
            var request = new TransactionQuery()
            {
                PinNumber = "FAKEPINNUMBER"
            };
            return new object[]
            {
                request,
                new TransactionQueryResponse(),
                new TransactionReceiptInfo()
                {
                    AgSenderCode = "AG1",
                    SkuCode = "FAKECODE"
                },
                null,
                false,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PinNumber), ErrorMessages.PinNumberInvalid),
                }
            };
        }
        public static object[] GetReceipt_Success()
        {
            var request = new TransactionQuery()
            {
                PinNumber = "FAKEPINNUMBER"
            };
            return new object[]
            {
                request,
                new TransactionQueryResponse(),
                new TransactionReceiptInfo()
                {
                    AgSenderCode = "AG1",
                    SkuCode = "FAKECODE",
                    ProviderId = 666,
                    ProductId = 1,
                    SupplierTransactionConfirmationId = "FAKEPINNUMBER"
                },
                new ProductReceiptInfo()
                {
                    ProviderName = "FAKEPROVIDER",
                },
                false,
                null
            };
        }
    }
}

