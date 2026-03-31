using System.Threading.Tasks;

namespace Tinkering.Application.Services
{
	public interface IEmailService
	{
		Task SendAsync(string toEmail, string subject, string htmlBody, string? toName = null, string? textBody = null, CancellationToken cancellationToken = default);
	}
}


