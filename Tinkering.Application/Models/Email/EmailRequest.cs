namespace Tinkering.Application.Models.Email
{
	public class EmailRequest
	{
		public string ToEmail { get; set; } = string.Empty;
		public string? ToName { get; set; }
		public string Subject { get; set; } = string.Empty;
		public string HtmlBody { get; set; } = string.Empty;
		public string? TextBody { get; set; }
	}
}


