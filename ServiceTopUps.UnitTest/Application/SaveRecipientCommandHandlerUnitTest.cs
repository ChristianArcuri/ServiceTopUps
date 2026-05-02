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
using ServiceTopUps.Core.Application.Response;
using ServiceTopUps.Core.Application.UseCases.Recipient;
using ServiceTopUps.Core.Entities.Wiresearch;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
	public class SaveRecipientCommandHandlerUnitTest : RequestUnitTestBase
    {
		public SaveRecipientCommandHandlerUnitTest() : base()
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
        [Theory, MemberData(nameof(SaveRecipientData))]
        public async void SaveRecipientCommand_Test(
            SaveRecipientCommand request,
            SaveRecipientResponse response,
            Sender sender,
            IEnumerable<KeyValuePair<string, string>> assertValErrors
            )
        {
            var mockSenderRepository = new Mock<ISendersRepository>();
            mockSenderRepository.Setup(msr => msr.GetSenderByWebAgentUserIdAsync(It.Is<int>(i => i==sender.WebAgentUserId))).ReturnsAsync(sender);

            var mockReceiversRepository = new Mock<IReceiversRepository>();
            mockReceiversRepository.Setup(mrr => mrr.SaveReceiverAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(response);

            var mockRecipientsRepository = new Mock<IRecipientsRepository>();
            mockRecipientsRepository.Setup(mrsr => mrsr.LinkRecipientAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()));

            services.AddScoped(p => mockSenderRepository.Object);
            services.AddScoped(p => mockReceiversRepository.Object);
            services.AddScoped(p => mockRecipientsRepository.Object);

            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new SaveRecipientCommandHandler());
            try
            {
                var result = await requestDispatcher.Send<SaveRecipientCommand, SaveRecipientResponse>(request);

                Assert.NotNull(result);
                Assert.Equal(response, result);

            }
            catch (RequestValidationException valEx)
            {
                AssertValidationErrors(valEx, assertValErrors);
            }
        }
        public static IEnumerable<object[]> SaveRecipientData
        {
            get
            {
                return new[]
                {
                    PartnerId_Throw_Validations(),
                    ChannelId_Throw_Validations(),
                    FirstName_Throw_Required_Validations(),
                    FirstName_Throw_MaxLength_Validations(),
                    FirstName_Throw_OnlyLetters_Validations(),
                    LastName_Throw_Required_Validations(),
                    LastName_Throw_MaxLength_Validations(),
                    LastName_Throw_OnlyLetters_Validations(),
                    SecondLastName_Throw_MaxLength_Validations(),
                    SecondLastName_Throw_OnlyLetters_Validations(),
                    PhoneNumber_Throw_Required_Validations(),
                    PhoneNumber_Throw_MaxLength_Validations(),
                    PhoneNumber_Throw_OnlyDigits_Validations(),
                    Email_Throw_MaxLength_Validations(),
                    Email_Throw_InvalidFormat_Validations(),
                    Success()
                };
            }
        }
        public static object[] PartnerId_Throw_Validations()
        {
            var request = new SaveRecipientCommand();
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
            var request = new SaveRecipientCommand();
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

        public static object[] FirstName_Throw_Required_Validations()
        {
            var request = new SaveRecipientCommand();
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.FirstName), ErrorMessages.FirstNameRequired),
                }
            };
        }
        public static object[] FirstName_Throw_MaxLength_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "lakdfjalsdjfalksdjflaksjdflkajsdflkajsdlfkajsldfkjalskdfjalksdjflakjsdflakjsdflkajsdlfkajsldfkjalsdkfjalsdkjfalksdjf"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.FirstName), ErrorMessages.FirstNameMaxLength),
                }
            };
        }
        public static object[] FirstName_Throw_OnlyLetters_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "%/$%#$%&"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.FirstName), ErrorMessages.FirstNameOnlyLettersAndWhiteSpaces),
                }
            };
        }

        public static object[] LastName_Throw_Required_Validations()
        {
            var request = new SaveRecipientCommand();
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.LastName), ErrorMessages.Last1Required),
                }
            };
        }
        public static object[] LastName_Throw_MaxLength_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "lakdfjalsdjfalksdjflaksjdflkajsdflkajsdlfkajsldfkjalskdfjalksdjflakjsdflakjsdflkajsdlfkajsldfkjalsdkfjalsdkjfalksdjf"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.LastName), ErrorMessages.Last1MaxLength),
                }
            };
        }
        public static object[] LastName_Throw_OnlyLetters_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "%/$%#$%&"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.LastName), ErrorMessages.Last1OnlyLettersAndWhiteSpaces),
                }
            };
        }

        public static object[] SecondLastName_Throw_MaxLength_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                SecondLastName = "lakdfjalsdjfalksdjflaksjdflkajsdflkajsdlfkajsldfkjalskdfjalksdjflakjsdflakjsdflkajsdlfkajsldfkjalsdkfjalsdkjfalksdjf"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SecondLastName), ErrorMessages.Last2MaxLength),
                }
            };
        }
        public static object[] SecondLastName_Throw_OnlyLetters_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                SecondLastName = "%/$%#$%&"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.SecondLastName), ErrorMessages.Last2OnlyLettersAndWhiteSpaces),
                }
            };
        }
        public static object[] PhoneNumber_Throw_Required_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PhoneNumber), ErrorMessages.PhoneRequired),
                }
            };
        }
        public static object[] PhoneNumber_Throw_MaxLength_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                PhoneNumber = "1923401923840192834019283419283410392481023984"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PhoneNumber), ErrorMessages.PhoneMaxLength),
                }
            };
        }
        public static object[] PhoneNumber_Throw_OnlyDigits_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                PhoneNumber = "12341J1234J"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                   new KeyValuePair<string, string>(nameof(request.PhoneNumber), ErrorMessages.PhoneOnlyDigits),
                }
            };
        }
        public static object[] Email_Throw_MaxLength_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                PhoneNumber = "1234567891",
                Email = "lakdfjalsdjfalksdjflaksjdflkajsdflkajsdlfkajsldfkjalskdfjalksdjflakjsdflakjsdflkajsdlfkajsldfkjalsdkfjalsdkjfalksdjf"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(nameof(request.Email), ErrorMessages.EmailMaxLength)
                }
            };
        }
        public static object[] Email_Throw_InvalidFormat_Validations()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                PhoneNumber = "1234567891",
                Email = "lakdfjalsdjfalksdjfla"
            };
            return new object[]
            {
                request,
                null,
                null,
                new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>(nameof(request.Email), ErrorMessages.InvalidEmailFormat)
                }
            };
        }
        public static object[] Success()
        {
            var request = new SaveRecipientCommand()
            {
                FirstName = "Valid",
                LastName = "Valid",
                PhoneNumber = "1234567891",
                Email = "test@test.com"
            };
            request.SetUserId(666);
            return new object[]
            {
                request,
                new SaveRecipientResponse()
                {
                    ReceiverId = 12345
                },
                new Sender()
                {
                    WebAgentUserId = 666,
                    SenderId = 1
                },
                null
            };
        }
    }
}

