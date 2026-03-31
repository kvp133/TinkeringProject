using Microsoft.Extensions.Options;
using Tinkering.Application.Services;
using Tinkering.Domain.Models.Email;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Tinkering.WEBAPI
{
	public class SmtpEmailService : IEmailService
	{
		private readonly SmtpOptions _options;

		public SmtpEmailService(IOptions<SmtpOptions> options)
		{
			_options = options.Value;
		}

		public async Task SendAsync(string toEmail, string subject, string htmlBody, string? toName = null, string? textBody = null, CancellationToken cancellationToken = default)
		{
			using var smtp = new SmtpClient(_options.Host, _options.Port)
			{
				Credentials = new NetworkCredential(_options.Username, _options.Password),
				EnableSsl = _options.EnableSsl
			};

			using var message = new MailMessage()
			{
				From = new MailAddress(_options.FromEmail, _options.FromName, Encoding.UTF8),
				Subject = subject,
				Body = htmlBody,
				IsBodyHtml = true,
				BodyEncoding = Encoding.UTF8,
				SubjectEncoding = Encoding.UTF8
			};
			message.To.Add(new MailAddress(toEmail, toName, Encoding.UTF8));
			if (!string.IsNullOrEmpty(textBody))
			{
				var alternate = AlternateView.CreateAlternateViewFromString(textBody, Encoding.UTF8, "text/plain");
				message.AlternateViews.Add(alternate);
			}

			using var reg = cancellationToken.Register(() => smtp.SendAsyncCancel());
			await smtp.SendMailAsync(message);
		}
	}
}


