using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Constants;

namespace Tinkering.Application.Services
{
	public class Judge0Service : IJudge0Service
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IConfiguration _configuration;

		private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

		public Judge0Service(IHttpClientFactory httpClientFactory, IConfiguration configuration)
		{
			_httpClientFactory = httpClientFactory;
			_configuration = configuration;
		}

		public async Task<ApiResponse<Judge0BatchResponse>> SubmitBatchAsync(Judge0BatchRequest request, CancellationToken cancellationToken = default)
		{
			try
			{
				if (request == null)
				{
					return ApiResponse<Judge0BatchResponse>.BadRequest("Judge0 batch request is required");
				}

				var validSubmissions = request.Submissions?
					.Where(s => s != null && s.LanguageId > 0 && !string.IsNullOrWhiteSpace(s.SourceCode))
					.ToList() ?? new List<Judge0SubmissionItem>();

				if (validSubmissions.Count == 0)
				{
					return ApiResponse<Judge0BatchResponse>.BadRequest("Judge0 batch request phải chứa ít nhất một submission hợp lệ");
				}

				var sanitizedRequest = new Judge0BatchRequest
				{
					Submissions = validSubmissions
				};

				var baseUrl = _configuration[Judge0Constants.Config.BaseUrl] ?? Judge0Constants.Defaults.BaseUrl;
				var client = _httpClientFactory.CreateClient();
				var uri = $"{baseUrl.TrimEnd('/')}/submissions/batch?base64_encoded=true";

				var authToken = _configuration[Judge0Constants.Config.AuthToken] ?? string.Empty;
				var authUser = _configuration[Judge0Constants.Config.AuthUser] ?? string.Empty;

				// Serialize request manually to avoid JsonContent.Create issues
				var jsonContent = JsonSerializer.Serialize(sanitizedRequest, JsonOptions);
				using var httpRequest = new HttpRequestMessage(HttpMethod.Post, uri)
				{
					Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
				};
				if (!string.IsNullOrEmpty(authToken)) httpRequest.Headers.Add(Judge0Constants.Headers.AuthToken, authToken);
				if (!string.IsNullOrEmpty(authUser)) httpRequest.Headers.Add(Judge0Constants.Headers.AuthUser, authUser);

				using var response = await client.SendAsync(httpRequest, cancellationToken);
				var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
				
				if (!response.IsSuccessStatusCode)
				{
					return ApiResponse<Judge0BatchResponse>.Error($"Judge0 error: {(int)response.StatusCode} {response.ReasonPhrase} - {responseText}", (int)response.StatusCode);
				}

				// Judge0 batch API returns array directly, not wrapped in object
				// Try to deserialize as array first, then wrap it
				List<Judge0BatchSubmissionResponse>? submissions = null;
				try
				{
					// Try deserializing as array directly
					submissions = JsonSerializer.Deserialize<List<Judge0BatchSubmissionResponse>>(responseText, JsonOptions);
				}
				catch
				{
					// If that fails, try as object with submissions property
					try
					{
						var batchResponse = JsonSerializer.Deserialize<Judge0BatchResponse>(responseText, JsonOptions);
						submissions = batchResponse?.Submissions;
					}
					catch (JsonException jsonEx)
					{
						return ApiResponse<Judge0BatchResponse>.Error($"Failed to deserialize Judge0 response: {jsonEx.Message}. Response: {responseText}", 502);
					}
				}

				if (submissions == null || submissions.Count == 0)
				{
					return ApiResponse<Judge0BatchResponse>.Error($"Invalid response from Judge0: {responseText}", 502);
				}

				var payload = new Judge0BatchResponse
				{
					Submissions = submissions
				};

				return ApiResponse<Judge0BatchResponse>.Success(payload, Judge0Constants.Messages.SubmitSuccess);
			}
			catch (Exception ex)
			{
				return ApiResponse<Judge0BatchResponse>.Error($"Exception calling Judge0: {ex.Message}", 500);
			}
		}

		public async Task<ApiResponse<List<Judge0Language>>> GetAllLanguagesAsync(CancellationToken cancellationToken = default)
		{
			try
			{
				var baseUrl = _configuration[Judge0Constants.Config.BaseUrl] ?? Judge0Constants.Defaults.BaseUrl;
				var client = _httpClientFactory.CreateClient();
				var uri = $"{baseUrl.TrimEnd('/')}/languages";

				var authToken = _configuration[Judge0Constants.Config.AuthToken] ?? string.Empty;
				var authUser = _configuration[Judge0Constants.Config.AuthUser] ?? string.Empty;

				using var httpRequest = new HttpRequestMessage(HttpMethod.Get, uri);
				if (!string.IsNullOrEmpty(authToken)) httpRequest.Headers.Add(Judge0Constants.Headers.AuthToken, authToken);
				if (!string.IsNullOrEmpty(authUser)) httpRequest.Headers.Add(Judge0Constants.Headers.AuthUser, authUser);

				using var response = await client.SendAsync(httpRequest, cancellationToken);
				if (!response.IsSuccessStatusCode)
				{
					var errorText = await response.Content.ReadAsStringAsync(cancellationToken);
					return ApiResponse<List<Judge0Language>>.Error($"Judge0 error: {(int)response.StatusCode} {response.ReasonPhrase} - {errorText}", (int)response.StatusCode);
				}

				var payload = await response.Content.ReadFromJsonAsync<List<Judge0Language>>(JsonOptions, cancellationToken);
				if (payload == null)
				{
					return ApiResponse<List<Judge0Language>>.Error(Judge0Constants.Messages.EmptyResponse, 502);
				}

				return ApiResponse<List<Judge0Language>>.Success(payload, Judge0Constants.Messages.FetchLanguagesSuccess);
			}
			catch (Exception ex)
			{
				return ApiResponse<List<Judge0Language>>.Error($"Exception calling Judge0: {ex.Message}", 500);
			}
		}

		public async Task<ApiResponse<List<Judge0SubmissionResult>>> GetSubmissionsByTokensAsync(IEnumerable<string> tokens, string? fields = null, bool base64Encoded = true, CancellationToken cancellationToken = default)
		{
			try
			{
				var tokenList = tokens?.Where(t => !string.IsNullOrWhiteSpace(t)).ToList() ?? new List<string>();
				if (tokenList.Count == 0)
				{
					return ApiResponse<List<Judge0SubmissionResult>>.BadRequest("Tokens list is empty");
				}

				var baseUrl = _configuration[Judge0Constants.Config.BaseUrl] ?? Judge0Constants.Defaults.BaseUrl;
				var client = _httpClientFactory.CreateClient();
				var tokensParam = string.Join(',', tokenList);
				var encodedParam = base64Encoded ? "true" : "false";
				var fieldsParam = fields ?? string.Empty;
				var uri = $"{baseUrl.TrimEnd('/')}/submissions/batch?tokens={tokensParam}&base64_encoded={encodedParam}&fields={fieldsParam}";

				var authToken = _configuration[Judge0Constants.Config.AuthToken] ?? string.Empty;
				var authUser = _configuration[Judge0Constants.Config.AuthUser] ?? string.Empty;

				using var httpRequest = new HttpRequestMessage(HttpMethod.Get, uri);
				if (!string.IsNullOrEmpty(authToken)) httpRequest.Headers.Add(Judge0Constants.Headers.AuthToken, authToken);
				if (!string.IsNullOrEmpty(authUser)) httpRequest.Headers.Add(Judge0Constants.Headers.AuthUser, authUser);

				using var response = await client.SendAsync(httpRequest, cancellationToken);
				var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
				
				if (!response.IsSuccessStatusCode)
				{
					return ApiResponse<List<Judge0SubmissionResult>>.Error($"Judge0 error: {(int)response.StatusCode} {response.ReasonPhrase} - {responseText}", (int)response.StatusCode);
				}

				// Judge0 API returns array directly or object with submissions property
				List<Judge0SubmissionResult>? payload = null;
				try
				{
					using var doc = JsonDocument.Parse(responseText);
					var root = doc.RootElement;
					
					if (root.ValueKind == JsonValueKind.Array)
					{
						// It's an array directly
						payload = JsonSerializer.Deserialize<List<Judge0SubmissionResult>>(responseText, JsonOptions);
					}
					else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("submissions", out var submissionsElement))
					{
						// It's an object with submissions property
						payload = JsonSerializer.Deserialize<List<Judge0SubmissionResult>>(submissionsElement.GetRawText(), JsonOptions);
					}
					else
					{
						// Try deserializing as array anyway (fallback)
						payload = JsonSerializer.Deserialize<List<Judge0SubmissionResult>>(responseText, JsonOptions);
					}
				}
				catch (JsonException jsonEx)
				{
					return ApiResponse<List<Judge0SubmissionResult>>.Error($"Failed to deserialize Judge0 response: {jsonEx.Message}. Response: {responseText}", 502);
				}

				if (payload == null)
				{
					return ApiResponse<List<Judge0SubmissionResult>>.Error($"Invalid response from Judge0: {responseText}", 502);
				}

				return ApiResponse<List<Judge0SubmissionResult>>.Success(payload, "Fetched submissions successfully");
			}
			catch (Exception ex)
			{
				return ApiResponse<List<Judge0SubmissionResult>>.Error($"Exception calling Judge0: {ex.Message}", 500);
			}
		}
	}
}
