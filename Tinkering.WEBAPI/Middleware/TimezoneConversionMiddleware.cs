using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tinkering.WEBAPI.Middleware
{
    public class TimezoneConversionMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public TimezoneConversionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Get timezone from header
            var timezoneHeader = context.Request.Headers["Timezone"].FirstOrDefault();
            
            // If no timezone header, proceed without conversion
            if (string.IsNullOrWhiteSpace(timezoneHeader))
            {
                await _next(context);
                return;
            }

            // Get user's timezone - support both timezone ID and UTC offset
            TimeZoneInfo? userTimeZone = GetTimeZoneFromHeader(timezoneHeader);
            
            if (userTimeZone == null)
            {
                // If timezone cannot be determined, proceed without conversion
                await _next(context);
                return;
            }

            // Capture the original response stream
            var originalBodyStream = context.Response.Body;

            try
            {
                // Create a new memory stream for the response
                using var responseBody = new MemoryStream();
                context.Response.Body = responseBody;

                // Continue with the request pipeline
                await _next(context);

                // Check if response is JSON (by ContentType or by trying to parse)
                responseBody.Seek(0, SeekOrigin.Begin);
                var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();

                // Try to process as JSON if ContentType indicates JSON or if response looks like JSON
                bool isJsonResponse = context.Response.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true
                    || (responseBodyText.Length > 0 && 
                        (responseBodyText.TrimStart().StartsWith("{") || responseBodyText.TrimStart().StartsWith("[")));

                if (isJsonResponse && !string.IsNullOrWhiteSpace(responseBodyText))
                {
                    try
                    {
                        // Parse and convert DateTime properties
                        var convertedJson = ConvertDateTimeInJson(responseBodyText, userTimeZone);

                        // Write the converted response back
                        var convertedBytes = Encoding.UTF8.GetBytes(convertedJson);
                        context.Response.Body = originalBodyStream;
                        
                        // Ensure ContentType is set to JSON
                        if (string.IsNullOrEmpty(context.Response.ContentType))
                        {
                            context.Response.ContentType = "application/json; charset=utf-8";
                        }
                        
                        context.Response.ContentLength = convertedBytes.Length;
                        await context.Response.Body.WriteAsync(convertedBytes);
                    }
                    catch
                    {
                        // If conversion fails, copy original response
                        responseBody.Seek(0, SeekOrigin.Begin);
                        await responseBody.CopyToAsync(originalBodyStream);
                        context.Response.Body = originalBodyStream;
                    }
                }
                else
                {
                    // For non-JSON responses, copy as-is
                    responseBody.Seek(0, SeekOrigin.Begin);
                    await responseBody.CopyToAsync(originalBodyStream);
                    context.Response.Body = originalBodyStream;
                }
            }
            catch
            {
                // If conversion fails, proceed without conversion
                context.Response.Body = originalBodyStream;
                throw;
            }
        }

        private string ConvertDateTimeInJson(string json, TimeZoneInfo targetTimeZone)
        {
            try
            {
                using var document = JsonDocument.Parse(json);
                var converted = ConvertDateTimeProperties(document.RootElement, targetTimeZone);
                return JsonSerializer.Serialize(converted, _jsonOptions);
            }
            catch
            {
                // If parsing fails, return original JSON
                return json;
            }
        }

        private object? ConvertDateTimeProperties(JsonElement element, TimeZoneInfo targetTimeZone)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Object => ConvertObject(element, targetTimeZone),
                JsonValueKind.Array => ConvertArray(element, targetTimeZone),
                JsonValueKind.String => ConvertDateTimeString(element.GetString(), targetTimeZone),
                _ => element.GetRawText()
            };
        }

        private Dictionary<string, object?> ConvertObject(JsonElement element, TimeZoneInfo targetTimeZone)
        {
            var result = new Dictionary<string, object?>();
            
            foreach (var property in element.EnumerateObject())
            {
                var value = property.Value;
                
                if (value.ValueKind == JsonValueKind.String)
                {
                    var stringValue = value.GetString();
                    // Try to parse as DateTimeOffset or DateTime
                    if (DateTimeOffset.TryParse(stringValue, out var dateTimeOffset))
                    {
                        // Convert from UTC to target timezone
                        var utcDateTime = dateTimeOffset.UtcDateTime;
                        var convertedDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, targetTimeZone);
                        result[property.Name] = convertedDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else if (DateTime.TryParse(stringValue, out var dateTime))
                    {
                        // Check if it's explicitly UTC (ends with Z or has UTC offset)
                        bool isExplicitUtc = stringValue.EndsWith("Z", StringComparison.OrdinalIgnoreCase) ||
                            stringValue.Contains("+00:00", StringComparison.OrdinalIgnoreCase) ||
                            dateTime.Kind == DateTimeKind.Utc;

                        // Check if it's a database DateTime field (CreateDTime, LogUpdDTime, ProcessedAt, etc.)
                        // These are typically stored as UTC in database
                        var propertyNameLower = property.Name.ToLowerInvariant();
                        bool isDatabaseDateTimeField = propertyNameLower.Contains("time") || 
                            propertyNameLower.Contains("date") ||
                            propertyNameLower.Contains("created") ||
                            propertyNameLower.Contains("updated") ||
                            propertyNameLower.Contains("processed") ||
                            propertyNameLower.Contains("timestamp");

                        // Convert if explicitly UTC or if it's a database DateTime field
                        if (isExplicitUtc || isDatabaseDateTimeField)
                        {
                            var utcDateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                            var convertedDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, targetTimeZone);
                            result[property.Name] = convertedDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        else
                        {
                            // Assume UTC for ISO 8601 format without timezone indicator (common in ASP.NET Core)
                            // Format: "2024-01-15T14:30:45" (without Z or offset)
                            if (stringValue.Contains("T") && stringValue.Length >= 19)
                            {
                                var utcDateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                                var convertedDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, targetTimeZone);
                                result[property.Name] = convertedDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            else
                            {
                                // Keep as-is for other formats
                                result[property.Name] = stringValue;
                            }
                        }
                    }
                    else
                    {
                        result[property.Name] = stringValue;
                    }
                }
                else
                {
                    result[property.Name] = ConvertDateTimeProperties(value, targetTimeZone);
                }
            }
            
            return result;
        }

        private List<object?> ConvertArray(JsonElement element, TimeZoneInfo targetTimeZone)
        {
            var result = new List<object?>();
            
            foreach (var item in element.EnumerateArray())
            {
                result.Add(ConvertDateTimeProperties(item, targetTimeZone));
            }
            
            return result;
        }

        private object? ConvertDateTimeString(string? value, TimeZoneInfo targetTimeZone)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            // Try to parse as DateTime or DateTimeOffset
            if (DateTimeOffset.TryParse(value, out var dateTimeOffset))
            {
                // Convert from UTC to target timezone
                var utcDateTime = dateTimeOffset.UtcDateTime;
                var convertedDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, targetTimeZone);
                // Format as ISO 8601 with timezone offset
                return convertedDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else if (DateTime.TryParse(value, out var dateTime))
            {
                // Check if explicitly UTC
                bool isExplicitUtc = value.EndsWith("Z", StringComparison.OrdinalIgnoreCase) ||
                    value.Contains("+00:00", StringComparison.OrdinalIgnoreCase) ||
                    dateTime.Kind == DateTimeKind.Utc;

                // Convert if explicitly UTC or if it's ISO 8601 format without timezone (assume UTC)
                if (isExplicitUtc || (value.Contains("T") && value.Length >= 19))
                {
                    var utcDateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                    var convertedDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, targetTimeZone);
                    return convertedDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
            }

            return value;
        }

        private TimeZoneInfo? GetTimeZoneFromHeader(string? timezoneHeader)
        {
            if (string.IsNullOrWhiteSpace(timezoneHeader))
                return null;

            // Try to parse as UTC offset first (e.g., +7, -7, +07:00, -07:00, +7:00, etc.)
            TimeSpan? offset = ParseUtcOffset(timezoneHeader);
            if (offset.HasValue)
            {
                // Create a custom timezone from UTC offset
                try
                {
                    var timezoneId = $"UTC{(offset.Value.TotalHours >= 0 ? "+" : "")}{offset.Value.TotalHours:0.##}";
                    return TimeZoneInfo.CreateCustomTimeZone(
                        timezoneId,
                        offset.Value,
                        timezoneId,
                        timezoneId);
                }
                catch
                {
                    return null;
                }
            }

            // Try to find timezone by ID (Windows format: "SE Asia Standard Time", IANA format: "Asia/Ho_Chi_Minh")
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timezoneHeader);
            }
            catch (TimeZoneNotFoundException)
            {
                // If timezone is invalid, try common alternatives
                // Map common timezone strings to Windows timezone IDs
                var timezoneMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { "UTC", "UTC" },
                    { "GMT", "GMT Standard Time" },
                    { "Asia/Ho_Chi_Minh", "SE Asia Standard Time" },
                    { "Asia/Hanoi", "SE Asia Standard Time" },
                    { "Asia/Bangkok", "SE Asia Standard Time" },
                    { "Asia/Jakarta", "SE Asia Standard Time" },
                    { "Asia/Kuala_Lumpur", "Singapore Standard Time" },
                    { "Asia/Singapore", "Singapore Standard Time" },
                    { "Asia/Tokyo", "Tokyo Standard Time" },
                    { "Asia/Shanghai", "China Standard Time" },
                    { "America/New_York", "Eastern Standard Time" },
                    { "America/Los_Angeles", "Pacific Standard Time" }
                };

                if (timezoneMap.TryGetValue(timezoneHeader, out var mappedTimezone))
                {
                    try
                    {
                        return TimeZoneInfo.FindSystemTimeZoneById(mappedTimezone);
                    }
                    catch
                    {
                        return null;
                    }
                }
            }

            return null;
        }

        private TimeSpan? ParseUtcOffset(string? offsetString)
        {
            if (string.IsNullOrWhiteSpace(offsetString))
                return null;

            // Remove whitespace
            offsetString = offsetString.Trim();

            // Check if it starts with + or -
            if (!offsetString.StartsWith("+") && !offsetString.StartsWith("-"))
                return null;

            // Try parsing formats: +7, -7, +07, -07, +7:00, -7:00, +07:00, -07:00, +07:30, etc.
            try
            {
                // Handle formats with colon: +7:00, -7:00, +07:30, -07:30, etc.
                if (offsetString.Contains(":"))
                {
                    var parts = offsetString.Split(':');
                    if (parts.Length == 2)
                    {
                        var signValue = offsetString[0] == '+' ? 1 : -1;
                        var hoursPart = parts[0].Substring(1); // Remove + or -
                        if (int.TryParse(hoursPart, out var hoursValue) &&
                            int.TryParse(parts[1], out var minutesValue))
                        {
                            return TimeSpan.FromHours(hoursValue * signValue) + TimeSpan.FromMinutes(minutesValue * signValue);
                        }
                    }
                    return null;
                }

                // Handle simple formats like +7, -7, +07, -07, +12, -12, etc.
                var sign = offsetString[0] == '+' ? 1 : -1;
                var numericPart = offsetString.Substring(1);
                
                if (int.TryParse(numericPart, out var hours))
                {
                    // Validate hour range (-12 to +14)
                    var totalHours = hours * sign;
                    if (totalHours >= -12 && totalHours <= 14)
                    {
                        return TimeSpan.FromHours(totalHours);
                    }
                }
            }
            catch
            {
                return null;
            }

            return null;
        }
    }
}

