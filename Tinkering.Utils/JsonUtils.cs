using System.Text.Json;

namespace Tinkering.Utils
{
    /// <summary>
    /// Utility class for JSON operations
    /// </summary>
    public static class JsonUtils
    {
        /// <summary>
        /// Extracts JSON value as string, handling both number and string types
        /// </summary>
        /// <param name="element">The JSON element to extract value from</param>
        /// <param name="propertyName">The property name (case-insensitive)</param>
        /// <returns>The value as string, or empty string if not found</returns>
        public static string GetJsonValueAsString(JsonElement element, string propertyName)
        {
            // Try case-sensitive first (faster)
            if (element.TryGetProperty(propertyName, out var prop))
            {
                return ConvertJsonValueToString(prop);
            }
            
            // Try case-insensitive matching
            foreach (var property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    return ConvertJsonValueToString(property.Value);
                }
            }
            
            return string.Empty;
        }

        /// <summary>
        /// Converts a JsonElement value to string based on its value kind
        /// </summary>
        private static string ConvertJsonValueToString(JsonElement prop)
        {
            return prop.ValueKind switch
            {
                JsonValueKind.String => prop.GetString() ?? string.Empty,
                JsonValueKind.Number => prop.GetInt64().ToString(),
                JsonValueKind.Null => string.Empty,
                _ => prop.GetRawText()
            };
        }

        /// <summary>
        /// Checks if Bunny.net video status indicates the video is finished/ready
        /// Supports both numeric status codes (0-8) and string status values
        /// </summary>
        /// <param name="status">Status value (can be number as string or status name)</param>
        /// <returns>True if status indicates video is finished (status code 4 or "Finished")</returns>
        public static bool IsBunnyVideoFinished(string status)
        {
            if (string.IsNullOrEmpty(status))
                return false;

            // Check if it's a numeric status code
            if (int.TryParse(status, out int statusCode))
            {
                // Status code 4 = Finished
                return statusCode == 4;
            }

            // Check string status (case-insensitive)
            return string.Equals(status, "Finished", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(status, "4", StringComparison.OrdinalIgnoreCase);
        }
    }
}

