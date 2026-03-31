using System.Text.Json.Serialization;

namespace Tinkering.Application.Models.DTO
{
	public class Judge0BatchRequest
	{
		[JsonPropertyName("submissions")]
		public List<Judge0SubmissionItem> Submissions { get; set; } = new();
	}

	public class Judge0SubmissionItem
	{
		[JsonPropertyName("language_id")]
		public int LanguageId { get; set; }

		[JsonPropertyName("source_code")]
		public string SourceCode { get; set; } = string.Empty;

		[JsonPropertyName("stdin")]
		public string? Stdin { get; set; }

		[JsonPropertyName("expected_output")]
		public string? ExpectedOutput { get; set; }
	}

	public class Judge0BatchResponse
	{
		[JsonPropertyName("submissions")]
		public List<Judge0BatchSubmissionResponse> Submissions { get; set; } = new();
	}

	public class Judge0BatchSubmissionResponse
	{
		[JsonPropertyName("token")]
		public string Token { get; set; } = string.Empty;
	}

	public class Judge0Language
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;

		[JsonPropertyName("is_archived")]
		public bool? IsArchived { get; set; }

		[JsonPropertyName("version")]
		public string? Version { get; set; }
	}

	public class Judge0SubmissionResult
	{
		[JsonPropertyName("token")]
		public string Token { get; set; } = string.Empty;

		[JsonPropertyName("stdout")]
		public string? Stdout { get; set; }

		[JsonPropertyName("stderr")]
		public string? Stderr { get; set; }

		[JsonPropertyName("compile_output")]
		public string? CompileOutput { get; set; }

		[JsonPropertyName("status")]
		public object? Status { get; set; }

		[JsonExtensionData]
		public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }
	}
}


