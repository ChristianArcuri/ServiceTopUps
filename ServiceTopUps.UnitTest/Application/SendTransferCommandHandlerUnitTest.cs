using System;
using System.Collections.Generic;
using System.Reflection;
using AutoMapper;
using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Receipt;
using ServiceTopUps.Core.Application.UseCases.Transaction;
using ServiceTopUps.Core.Entities.Wiresearch;
using ServiceTopUps.Core.Entities.WireTransac;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;
using static ServiceTopUps.Core.Application.Common.AppConstants;
using static ServiceTopUps.Core.Application.Common.AppConstants.Api;

namespace ServiceTopUps.UnitTest.Application
{
    public class SendTransferCommandHandlerUnitTest : RequestUnitTestBase
    {
        public SendTransferCommandHandlerUnitTest() : base()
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

        [Theory, MemberData(nameof(SendTransferData))]
        public async void SendTransferCommand_Test(
            SendTransferCommand request,
            SendTransferCommandResponse response,
            LocationModel location,
            SendTransferDto validatedTransfer,
            CreateTransactionModel createTransactionModel,
            Sender sender,
            Agency agency,
            ProductInfo product,
            UserPaymentMethodInfo paymentMethod,
            CreateTransactionResult createTransactionResult,
            PaymentResponse paymentResponse,
            SendTransferDto sentTransfer,
            RefundResponse refundResponse,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {

            var mockLocationService = new Mock<ILocationService>();
            mockLocationService.Setup(ml => ml.GetLocationAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(location);

            var mockTopUpsService = new Mock<ITopUpsService>();
            mockTopUpsService.Setup(mts => mts.ValidateTransferAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<SettingValue>>(), It.IsAny<string>())).ReturnsAsync(validatedTransfer);
            mockTopUpsService.Setup(mts => mts.SendTransferAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<SettingValue>>(), It.IsAny<string>())).ReturnsAsync(sentTransfer);

            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(mm => mm.Map(It.IsAny<LocationModel>(), It.IsAny<CreateTransactionModel>())).Returns(createTransactionModel);
            mockMapper.Setup(mm => mm.Map(It.IsAny<SendTransferCommand>(), It.IsAny<CreateTransactionModel>())).Returns(createTransactionModel);
            mockMapper.Setup(mm => mm.Map(It.IsAny<Sender>(), It.IsAny<CreateTransactionModel>())).Returns(createTransactionModel);
            mockMapper.Setup(mm => mm.Map(It.IsAny<ProductInfo>(), It.IsAny<CreateTransactionModel>())).Returns(createTransactionModel);
            mockMapper.Setup(mm => mm.Map(It.IsAny<UserPaymentMethodInfo>(), It.IsAny<CreateTransactionModel>())).Returns(createTransactionModel);
            mockMapper.Setup(mm => mm.Map<CreatePaymentModel>(It.IsAny<UserPaymentMethodInfo>()));
            mockMapper.Setup(mm => mm.Map(It.IsAny<CreateTransactionResult>(), It.IsAny<CreatePaymentModel>())).Returns(new CreatePaymentModel());
            mockMapper.Setup(mm => mm.Map<TransferRecordDto>(It.IsAny<TransferRecord>())).Returns(response?.TransferRecord);

            var mockSenderRepository = new Mock<ISendersRepository>();
            mockSenderRepository.Setup(msr => msr.GetSenderByWebAgentUserIdAsync(It.IsAny<int>())).ReturnsAsync(sender);

            var mockAgencyRepository = new Mock<IAgenciesRepository>();
            mockAgencyRepository.Setup(mar => mar.GetAgencyByStateAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(agency);


            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository.Setup(mpr => mpr.GetProductInfoForSaveTransferAsync(It.IsAny<string>())).ReturnsAsync(product);

            var mockPaymentMethodRepository = new Mock<IUserPaymentMethodInfoRepository>();
            mockPaymentMethodRepository.Setup(pmr => pmr.GetUserPaymentMethodInfoAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(paymentMethod);

            var mockRecipientsRepository = new Mock<IRecipientsRepository>();
            mockRecipientsRepository.Setup(mrr => mrr.CreateRecipientAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(1);

            var mockTransactionsRepository = new Mock<ITransactionsRepository>();
            mockTransactionsRepository.Setup(mtr => mtr.CreateTransactionAsync(It.IsAny<CreateTransactionModel>())).ReturnsAsync(createTransactionResult);
            mockTransactionsRepository.Setup(mtr => mtr.CreatePaymentAsync(It.IsAny<CreatePaymentModel>())).ReturnsAsync(1);
            mockTransactionsRepository.Setup(mtr => mtr.CompleteTransactionAsync(It.IsAny<CompleteTransactionModel>()));
            mockTransactionsRepository.Setup(mtr => mtr.UpdateTransactionStatusAsync(It.IsAny<int>(), It.IsAny<int>()));

            var mockPaymentService = new Mock<IPaymentService>();
            mockPaymentService.Setup(mps => mps.ProcessPaymentAsync(It.IsAny<PaymentRequest>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(paymentResponse);
            mockPaymentService.Setup(mps => mps.ProcessRefundAsync(It.IsAny<RefundRequest>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(refundResponse);

            var mockEmailService = new Mock<Core.Application.Infraestructure.IEmailService>();
            mockEmailService.Setup(mes => mes.SendEmailHtmlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);

            var mockRequestDispatcher = new Mock<IRequestDispatcher>();
            mockRequestDispatcher.Setup(mrd => mrd.Send<SendReceiptEmailQuery, SendReceiptEmailQueryResponse>(It.IsAny<SendReceiptEmailQuery>(), It.IsAny<System.Threading.CancellationToken>())).ReturnsAsync(new SendReceiptEmailQueryResponse());

            services.AddScoped(t => mockLocationService.Object);
            services.AddScoped(t => mockTopUpsService.Object);
            services.AddScoped(t => mockMapper.Object);
            services.AddScoped(t => mockSenderRepository.Object);
            services.AddScoped(t => mockAgencyRepository.Object);
            services.AddScoped(t => mockProductsRepository.Object);
            services.AddScoped(t => mockPaymentMethodRepository.Object);
            services.AddScoped(t => mockRecipientsRepository.Object);
            services.AddScoped(t => mockTransactionsRepository.Object);
            services.AddScoped(t => mockPaymentService.Object);
            services.AddScoped(t => mockEmailService.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new SendTransferCommandHandler());
            try
            {
                var result = await requestDispatcher.Send<SendTransferCommand, SendTransferCommandResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response.TransferRecord, result.TransferRecord);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }

        public static IEnumerable<object[]> SendTransferData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    LocationHash_Throw_Validations(),
                    AccountNumber_Throw_Validations(),
                    SkuCode_Throw_Validations(),
                    SendValue_Throw_Validations(),
                    SendCurrencyIso_Throw_Validations(),
                    PaymentMethod_Throw_Validations(),
                    Location_Throw_Validations(),
                    Agency_Throw_Validations(),
                    Product_Throw_Validations(),
                    PaymentMethodNotFound_Throw_Validations(),
                    ProcessPaymentFailed_Throw_Validations(),
                    RefundFailed_Throw_Validations(),
                    SendTransferFailed_Throw_Validations(),
                    Success()
                };
            }
        }

        public static object[] PartnerId_Throw_Validations()
        {
            var request = new SendTransferCommand();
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
            var request = new SendTransferCommand();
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

        public static object[] LocationHash_Throw_Validations()
        {
            var request = new SendTransferCommand();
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.LocationHash), ErrorMessages.LocationHashRequired),
                }
            };
        }
        public static object[] AccountNumber_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString()
            };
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.AccountNumber), ErrorMessages.PhoneRequired),
                }
            };
        }

        public static object[] SkuCode_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
            };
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SkuCode), ErrorMessages.SkuCodeRequired),
                }
            };
        }
        public static object[] SendValue_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123"
            };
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SendValue), ErrorMessages.SendValueInvalid),
                }
            };

        }
        public static object[] SendCurrencyIso_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
            };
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SendCurrencyIso), ErrorMessages.SendCurrencyIsoRequired),
                }
            };
        }

        public static object[] PaymentMethod_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
            };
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PaymentMethodId), ErrorMessages.UserPaymentMethodInfoIdInvalid),
                }
            };
        }

        public static object[] Location_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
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
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.LocationHash), ErrorMessages.InvalidLocation),
                }
            };
        }

        public static object[] Agency_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            return new object[]
            {
                request,
            null,
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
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
                   new KeyValuePair<string, string>("AgencyId", ErrorMessages.InvalidAgency),
                }
            };
        }

        public static object[] Product_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            return new object[]
            {
                request,
            null,
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
            new Sender(),
            new Agency(),
            null,
            null,
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SkuCode), ErrorMessages.SkuCodeInvalid),
                }
            };
        }

        public static object[] PaymentMethodNotFound_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            return new object[]
            {
                request,
            null,
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
            new Sender(),
            new Agency(),
            new ProductInfo(),
            null,
            null,
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PaymentMethodId), ErrorMessages.UserPaymentMethodInfoIdInvalid),
                }
            };
        }

        public static object[] ProcessPaymentFailed_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            return new object[]
            {
                request,
            null,
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
            new Sender()
                       {
                           SenderId = 1
                       },
            new Agency(),
            new ProductInfo(),
            new UserPaymentMethodInfo()
                                      {
                                          SenderPaymentMethodId = 3
                                      },
            new CreateTransactionResult(),
            null,
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>("Payment", ErrorMessages.PaymentFailed),
                }
            };
        }

        public static object[] RefundFailed_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            return new object[]
            {
                request,
            null,
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
            new Sender()
                       {
                           SenderId = 1
                       },
            new Agency(),
            new ProductInfo(),
            new UserPaymentMethodInfo()
                                      {
                                          SenderPaymentMethodId = 3
                                      },
            new CreateTransactionResult()
                                        {
                                            TransactionId = 1
                                        },
            new PaymentResponse()
                                {
                                    Status = Payment.AUTHORIZED
                                },
            null,
            null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>("Transaction", ErrorMessages.TransactionCannotBeCompleted),
                }
            };
        }

        public static object[] SendTransferFailed_Throw_Validations()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            return new object[]
            {
                request,
            null,
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
            new Sender()
                       {
                           SenderId = 1
                       },
            new Agency(),
            new ProductInfo(),
            new UserPaymentMethodInfo()
                                      {
                                          SenderPaymentMethodId = 3
                                      },
            new CreateTransactionResult()
                                        {
                                            TransactionId = 1
                                        },
            new PaymentResponse()
                                {
                                    Status = Payment.AUTHORIZED
                                },
            null,
            new RefundResponse()
                               {
                                   Status = Refund.PENDING
                               },
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>("Transaction", ErrorMessages.TransactionCannotBeCompleted),
                }
            };
        }

        public static object[] Success()
        {
            var request = new SendTransferCommand()
            {
                LocationHash = new Guid().ToString(),
                AccountNumber = "1234567892",
                SkuCode = "MX123",
                SendValue = 1.2m,
                SendCurrencyIso = "USD",
                PaymentMethodId = 12345
            };
            var transferRecord = new TransferRecord()
            {
                AccountNumber = request.AccountNumber,
                SkuCode = request.SkuCode,
                TransferId = new TransferId()
                {
                    TransferRef = "1",
                    DistributorRef = "1"
                },
                ProcessingState= ProcessingStates.Complete
            };
            return new object[]
            {
                request,
            new SendTransferCommandResponse()
                                           {
                                            TransferRecord = new TransferRecordDto()
                                            {
                                                AccountNumber = request.AccountNumber,
                                                SkuCode = request.SkuCode,
                                                TransferId = new TransferId()
                                                {
                                                    TransferRef = "1",
                                                    DistributorRef = "1"
                                                },
                                                ProcessingState= ProcessingStates.Complete
                                            }
            },
            new LocationModel()
                              {
                                  IsLocationAvailable = true,
                              },
            new SendTransferDto()
                                {
                                    TransferRecord = new TransferRecord()
                                    {
                                        Price = new Price()
                                        {
                                            SendValue = request.SendValue,
                                            SendCurrencyIso = request.SendCurrencyIso
                                        }
                                    }
                                },
            new CreateTransactionModel(),
            new Sender()
                       {
                           SenderId = 1
                       },
            new Agency(),
            new ProductInfo(),
            new UserPaymentMethodInfo()
                                      {
                                          SenderPaymentMethodId = 3
                                      },
            new CreateTransactionResult()
                                        {
                                            TransactionId = 1
                                        },
            new PaymentResponse()
                                {
                                    Status = Payment.AUTHORIZED
                                },
            new SendTransferDto()
                                {
                                    ErrorCodes = new List<ErrorCode>(),
                                    ResultCode = 1,
                                    TransferRecord = transferRecord
                                },
            new RefundResponse()
                               {
                                   Status = Refund.PENDING
                               },
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>("Transaction", ErrorMessages.TransactionCannotBeCompleted),
                }
            };
        }
    }
}

