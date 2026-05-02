using System;
using Intermex.Online.Common.Services.Definitions.Constants;
using Intermex.Online.Common.Services.Definitions.Models;
using System.Reflection;
using ServiceTopUps.Core.Application.Infraestructure;
using Intermex.Online.Common.Services.Definitions.Utilities;
using System.Net.Mail;
using ServiceTopUps.Core.Application.Models;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace ServiceTopUps.Infrastructure
{
    public class SendgridService : IEmailService
    {
        private readonly SendgridSettings _config;
        private readonly Intermex.Online.Common.Services.Definitions.Contracts.ILoggerService _loggerService;

        public SendgridService(SendgridSettings config, Intermex.Online.Common.Services.Definitions.Contracts.ILoggerService loggerService)
        {
            _config = Check.NotNull(config);
            _loggerService = Check.NotNull(loggerService);
        }

        private async Task<bool> SendAsync(EmailModel email)
        {
            var apiKey = _config.Key;
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(_config.Username, _config.User);
            var subject = email.Subject;
            var to = new EmailAddress(email.ToEmail, email.ToName);
            var plainTextContent = email.PlainTextContent;
            var htmlContent = email.HtmlContent;
            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
            var response = await client.SendEmailAsync(msg);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SendEmailHtmlAsync(string ToEmail, string ToName, string Subject, string Html)
        {
            try
            {
                var emailModel = new EmailModel
                {
                    ToEmail = ToEmail,
                    ToName = ToName,
                    PlainTextContent = Html,
                    HtmlContent = Html,
                    Subject = Subject,
                };

                var response = await SendAsync(emailModel);

                return response;
            }
            catch(Exception ex)
            {
                _loggerService.Error(ex.Message, ex);
                return false;
            }
        }
    }
}

