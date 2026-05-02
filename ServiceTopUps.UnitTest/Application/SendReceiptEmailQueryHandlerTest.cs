using System;
using System.Collections.Generic;
using AutoMapper;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.Services.Definitions.Entities;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireSecurity;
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
    public class SendReceiptEmailQueryHandlerUnitTest : RequestUnitTestBase
    {
        public SendReceiptEmailQueryHandlerUnitTest() : base()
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


        [Theory, MemberData(nameof(SendReceiptEmailQueryData))]
        public async void SendReceiptEmailQueryHandler_Test(
            SendReceiptEmailQuery request,
            SendReceiptEmailQueryResponse response,
            TransactionReceiptInfo transactionWithDetail,
            Provider provider,
            ProductReceiptInfo product,
            Receiver receiver,
            LegalEntity legalEntity,
            WebAgentUser user,
            string receiptHtml,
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
            mockDocumentService.Setup(mds => mds.UpdateTemplate(It.IsAny<string>(), It.IsAny<TopUpsReceiptModel>(), It.IsAny<string>())).Returns(receiptHtml);

            var mockFeatureFlagService = new Mock<IFeatureFlagService>();

            var mockWebAgentUsersRepository = new Mock<IWebAgentUsersRepository>();
            mockWebAgentUsersRepository.Setup(mwus => mwus.GetUserAsync(It.IsAny<int>())).ReturnsAsync(user);

            var mockEmailService = new Mock<Core.Application.Infraestructure.IEmailService>();
            mockEmailService.Setup(mes => mes.SendEmailHtmlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);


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
            services.AddScoped(s => mockWebAgentUsersRepository.Object);
            services.AddScoped(s => mockEmailService.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new SendReceiptEmailQueryHandler());
            try
            {
                var result = await requestDispatcher.Send<SendReceiptEmailQuery, SendReceiptEmailQueryResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response.Success, result.Success);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }

        }

        public static IEnumerable<object[]> SendReceiptEmailQueryData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    TransactionNumber_Throw_Required(),
                    TransactionNumber_Throw_Invalid(),
                    GetReceipt_Success()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new SendReceiptEmailQuery();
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
            var request = new SendReceiptEmailQuery();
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
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(AppConstants.ChannelId, Online.Common.Services.Definitions.Common.ErrorMessages.ChannelIdInvalid),
                }
            };
        }

        public static object[] TransactionNumber_Throw_Required()
        {
            var request = new SendReceiptEmailQuery();
            return new object[]
            {
                request,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.TransactionNumber), ErrorMessages.TransactionNumberRequired),
                }
            };
        }

        public static object[] TransactionNumber_Throw_Invalid()
        {
            var request = new SendReceiptEmailQuery()
            {
                TransactionNumber = "FAKETransactionNumber"
            };
            return new object[]
            {
                request,
                new SendReceiptEmailQueryResponse(),
                new TransactionReceiptInfo()
                {
                    AgSenderCode = "AG1",
                    SkuCode = "FAKECODE"
                },
                null,
                null,
                null,
                null,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.TransactionNumber), ErrorMessages.TransactionNumberInvalid),
                }
            };
        }
        public static object[] GetReceipt_Success()
        {
            var request = new SendReceiptEmailQuery()
            {
                TransactionNumber = "FAKETransactionNumber"
            };
            return new object[]
            {
                request,
                new SendReceiptEmailQueryResponse()
                {
                    Success=true
                },
                new TransactionReceiptInfo()
                {
                    AgSenderCode = "AG1",
                    SkuCode = "FAKECODE",
                    ProviderId = 666,
                    ProductId = 1,
                    SupplierTransactionConfirmationId = "FAKETransactionNumber"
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
                new WebAgentUser()
                {
                    RegFirstName="fameName",
                    WebAgentUserName="email@fake.com"
                },
                "<div>receipt<div>",
                null
            };
        }
    }
}

