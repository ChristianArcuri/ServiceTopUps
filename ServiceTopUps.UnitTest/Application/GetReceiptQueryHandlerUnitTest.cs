using System;
using System.Collections.Generic;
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
using ServiceTopUps.Core.Application.UseCases.Receipt;
using ServiceTopUps.Core.Entities;
using ServiceTopUps.Core.Entities.TopUps;
using ServiceTopUps.Core.Entities.Wiresearch;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public class GetReceiptQueryHandlerUnitTest : RequestUnitTestBase
    {
        public GetReceiptQueryHandlerUnitTest() : base()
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


        [Theory, MemberData(nameof(GetReceiptQueryData))]
        public async void GetReceiptQueryHandler_Test(
            GetReceiptQuery request,
            GetReceiptQueryResponse response,
            TransactionReceiptInfo transactionWithDetail,
            Provider provider,
            ProductReceiptInfo product,
            Receiver receiver,
            LegalEntity legalEntity,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(mm => mm.Map<TopUpsReceiptModel>(It.IsAny<TransactionReceiptInfo>())).Returns(new TopUpsReceiptModel());
            mockMapper.Setup(mm => mm.Map(It.IsAny<ProductReceiptInfo>(), It.IsAny<TopUpsReceiptModel>())).Returns(new TopUpsReceiptModel());
            mockMapper.Setup(mm => mm.Map(It.IsAny<LegalEntity>(), It.IsAny<TopUpsReceiptModel>())).Returns(new TopUpsReceiptModel());

            var mockTransactionRepository = new Mock<ITransactionsRepository>();
            mockTransactionRepository.Setup(mts => mts.GetTransactionForReceiptAsync(It.Is<string>(s => s == transactionWithDetail.SupplierTransactionConfirmationId))).ReturnsAsync(transactionWithDetail);

            var mockProvidersRepository = new Mock<IProvidersRepository>();
            mockProvidersRepository.Setup(mps => mps.GetByIdAsync(It.Is<int>(s => s == provider.Id))).ReturnsAsync(provider);

            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository.Setup(mpp => mpp.GetProductForReceiptAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(product);

            var mockReceiversRepository = new Mock<IReceiversRepository>();
            mockReceiversRepository.Setup(mrr => mrr.GetReceiverByIdAsync(It.Is<int>(i => i == receiver.ReceiverId))).ReturnsAsync(receiver);

            var mockAgenciesRepository = new Mock<IAgenciesRepository>();
            mockAgenciesRepository.Setup(mar => mar.GetAgencyLegalEntityAsync(It.IsAny<string>())).ReturnsAsync(legalEntity);

            var mockConfigurationRepository = new Mock<IConfigParamRepository>();
            mockConfigurationRepository.Setup(mcr => mcr.GetConfigurationByPartnerAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(new ConfigParam());

            var mockConfigParamService = new Mock<IConfigParamService>();
            mockConfigParamService.Setup(mcps => mcps.GetConfigurationByPartnerAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(new ConfigParam());

            var mockDocumentService = new Mock<IDocumentService>();
            mockDocumentService.Setup(mds => mds.GetHtmlTemplateFileName(It.IsAny<string>())).Returns(string.Empty);
            mockDocumentService.Setup(mds => mds.GetHtmlTemplate(It.IsAny<string>())).Returns(string.Empty);
            mockDocumentService.Setup(mds => mds.UpdateTemplate(It.IsAny<string>(), It.IsAny<TopUpsReceiptModel>(), It.IsAny<string>())).Returns(response?.Html);

            var mockFeatureFlagService = new Mock<IFeatureFlagService>();

            services.AddScoped(s => mockTransactionRepository.Object);
            services.AddScoped(s => mockProductsRepository.Object);
            services.AddScoped(s => mockProvidersRepository.Object);
            services.AddScoped(s => mockReceiversRepository.Object);
            services.AddScoped(s => mockAgenciesRepository.Object);
            services.AddScoped(s => mockConfigurationRepository.Object);
            services.AddScoped(s => mockDocumentService.Object);
            services.AddScoped(s => mockMapper.Object);
            services.AddScoped(s => mockFeatureFlagService.Object);
            services.AddScoped(s => mockConfigParamService.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new GetReceiptQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<GetReceiptQuery, GetReceiptQueryResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response.Html, result.Html);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }

        }

        public static IEnumerable<object[]> GetReceiptQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    PinNumber_Throw_Required(),
                    PinNumber_Throw_Invalid(),
                    GetReceipt_Success()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new GetReceiptQuery();
            request.SetPartnerId(3);
            return new object[]
            {
                request,
                null,
                null,
                null,
                null,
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
            var request = new GetReceiptQuery();
            request.SetChannelId(3);
            return new object[]
            {
                request,
                null,
                null,
                null,
                null,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] PinNumber_Throw_Required()
        {
            var request = new GetReceiptQuery();
            return new object[]
            {
                request,
                null,
                null,
                null,
                null,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PinNumber), ErrorMessages.PinNumberRequired),
                }
            };
        }

        public static object[] PinNumber_Throw_Invalid()
        {
            var request = new GetReceiptQuery()
            {
                PinNumber = "FAKEPINNUMBER"
            };
            return new object[]
            {
                request,
                new GetReceiptQueryResponse()
                {
                    Html="<div>receipt<div>"
                },
                new TransactionReceiptInfo()
                {
                    AgSenderCode = "AG1",
                    SkuCode = "FAKECODE"
                },
                null,
                null,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PinNumber), ErrorMessages.PinNumberInvalid),
                }
            };
        }
        public static object[] GetReceipt_Success()
        {
            var request = new GetReceiptQuery()
            {
                PinNumber = "FAKEPINNUMBER"
            };
            return new object[]
            {
                request,
                new GetReceiptQueryResponse()
                {
                    Html="<div>receipt<div>"
                },
                new TransactionReceiptInfo()
                {
                    AgSenderCode = "AG1",
                    SkuCode = "FAKECODE",
                    ProviderId = 666,
                    ProductId = 1,
                    SupplierTransactionConfirmationId = "FAKEPINNUMBER"
                },
                new Provider()
                {
                    Id = 666,
                },
                new ProductReceiptInfo()
                {
                    ProviderName = "FAKEPROVIDER",
                },
                new Receiver()
                {
                    ReceiverId = 1
                },
                new LegalEntity(),
                null
            };
        }
    }
}

