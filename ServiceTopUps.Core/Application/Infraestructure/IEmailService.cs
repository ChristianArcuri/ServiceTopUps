using System;
namespace ServiceTopUps.Core.Application.Infraestructure
{
	public interface IEmailService
	{
		Task<bool> SendEmailHtmlAsync(string ToEmail, string ToName, string Subject, string Html);
	}
}

