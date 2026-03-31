using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Tinkering.Domain.Models;
using System.Security.Claims;

namespace Tinkering.WEBAPI.Middleware
{
	public class RequestLoggingMiddleware
	{
		private readonly RequestDelegate _next;

		public RequestLoggingMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context, ApplicationContextDB dbContext)
		{
			var stopwatch = Stopwatch.StartNew();
			var correlationId = context.TraceIdentifier;

			string? userId = null;
			string? userName = null;
			if (context.User?.Identity?.IsAuthenticated == true)
			{
				userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
					?? context.User.FindFirstValue("sub")
					?? context.User.FindFirstValue("uid");

				userName = context.User.FindFirstValue(ClaimTypes.Name)
					?? context.User.Identity?.Name;
			}

			await BufferRequestBody(context);
			var originalResponseBodyStream = context.Response.Body;
			await using var responseBody = new MemoryStream();
			context.Response.Body = responseBody;

			Sys_Log log = new Sys_Log
			{
				CorrelationId = correlationId,
				UserId = userId,
				UserName = userName,
				Source = "Middleware",
				HttpMethod = context.Request.Method,
				Path = context.Request.Path,
				QueryString = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : null,
				Level = "Info",
				CreateDTime = DateTime.UtcNow,
				CreateBy = userName ?? "system",
				FlagActive = true
			};

			try
			{
				log.RequestBody = await ReadAndSanitizeRequestBody(context);
				await _next(context);
				log.StatusCode = context.Response.StatusCode;
				log.ResponseBody = await ReadAndSanitizeResponseBody(context);
				stopwatch.Stop();
				log.DurationMs = stopwatch.ElapsedMilliseconds;
			}
			catch (Exception ex)
			{
				stopwatch.Stop();
				log.Level = "Error";
				log.StatusCode = 500;
				log.DurationMs = stopwatch.ElapsedMilliseconds;
				log.Message = ex.Message;
				log.ExceptionType = ex.GetType().FullName;
				log.ExceptionMessage = ex.Message;
				log.ExceptionStackTrace = ex.StackTrace;
				// Return safe error response
				var problem = new
				{
					traceId = correlationId,
					status = 500,
					title = "An unexpected error occurred.",
					message = "Please try again later."
				};
				var json = JsonSerializer.Serialize(problem);
				context.Response.StatusCode = 500;
				context.Response.ContentType = "application/json";
				await context.Response.Body.WriteAsync(Encoding.UTF8.GetBytes(json));
				context.Response.Body.Seek(0, SeekOrigin.Begin);
				log.ResponseBody = Truncate(json, 4000);
				await PersistLog(dbContext, log, context.RequestAborted);
				// do not rethrow; handled globally here
			}

			await PersistLog(dbContext, log, context.RequestAborted);

			// copy the response back to the original stream
			responseBody.Seek(0, SeekOrigin.Begin);
			await responseBody.CopyToAsync(originalResponseBodyStream);
			context.Response.Body = originalResponseBodyStream;
		}

		private static async Task BufferRequestBody(HttpContext context)
		{
			context.Request.EnableBuffering();
			// Limit to avoid large uploads
			if (context.Request.ContentLength.HasValue && context.Request.ContentLength.Value > 1024 * 1024)
			{
				return;
			}
			await Task.CompletedTask;
		}

		private static async Task<string?> ReadAndSanitizeRequestBody(HttpContext context)
		{
			try
			{
				if (context.Request.Body == null || (context.Request.ContentLength.HasValue && context.Request.ContentLength.Value > 128_000))
				{
					return null;
				}
				context.Request.Body.Seek(0, SeekOrigin.Begin);
				using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
				var body = await reader.ReadToEndAsync();
				context.Request.Body.Seek(0, SeekOrigin.Begin);
				return Truncate(Sanitize(body, context.Request.ContentType), 4000);
			}
			catch
			{
				return null;
			}
		}

		private static async Task<string?> ReadAndSanitizeResponseBody(HttpContext context)
		{
			try
			{
				context.Response.Body.Seek(0, SeekOrigin.Begin);
				using var reader = new StreamReader(context.Response.Body, Encoding.UTF8, leaveOpen: true);
				var body = await reader.ReadToEndAsync();
				context.Response.Body.Seek(0, SeekOrigin.Begin);
				return Truncate(Sanitize(body, context.Response.ContentType), 4000);
			}
			catch
			{
				return null;
			}
		}

		private static string Sanitize(string? text, string? contentType)
		{
			if (string.IsNullOrEmpty(text)) return text ?? string.Empty;
			bool isJson = !string.IsNullOrEmpty(contentType) && contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase);
			try
			{
				if (isJson)
				{
					// Mask common sensitive fields in JSON
					var fields = new[] { "password", "pass", "pwd", "newPassword", "confirmPassword", "token", "accessToken", "refreshToken", "authorization" };
					string result = text;
					foreach (var field in fields)
					{
						// Replace the value part only, preserving the original JSON formatting
						var pattern = $@"(?<=[""']{Regex.Escape(field)}[""']\s*:\s*[""']).*?(?=[""'])";
						result = Regex.Replace(result, pattern, "***REDACTED***", RegexOptions.IgnoreCase);
					}
					return result;
				}
				else if (!string.IsNullOrEmpty(contentType) && contentType.Contains("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
				{
					// Mask in form-encoded bodies
					var patterns = new[] { "password", "pass", "pwd", "newPassword", "confirmPassword", "token" };
					string result = text;
					foreach (var field in patterns)
					{
						var regex = new Regex($@"(^|&)({Regex.Escape(field)})=[^&]*", RegexOptions.IgnoreCase);
						result = regex.Replace(result, m =>
						{
							var s = m.Value;
							var idx = s.IndexOf('=');
							return s.Substring(0, idx + 1) + "***REDACTED***";
						});
					}
					return result;
				}
			}
			catch
			{
				// if sanitize fails, return truncated original
				return text;
			}
			return text;
		}

		private static async Task PersistLog(ApplicationContextDB dbContext, Sys_Log log, CancellationToken cancellationToken)
		{
			try
			{
				dbContext.Sys_Logs.Add(log);
				await dbContext.SaveChangesAsync(cancellationToken);
			}
			catch
			{
				// swallow logging exceptions
			}
		}

		private static string Truncate(string value, int max)
		{
			if (string.IsNullOrEmpty(value)) return value;
			return value.Length <= max ? value : value.Substring(0, max);
		}
	}
}


