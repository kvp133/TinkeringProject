namespace Tinkering.Application.Models.DTO
{
    /// <summary>
    /// Token signing options for BunnyCDN Token Authentication
    /// Official documentation: https://docs.bunny.net/docs/cdn-token-authentication
    /// </summary>
    public class TokenSigningOptions
    {
        /// <summary>
        /// Optional IP address for IP validation
        /// </summary>
        public string? UserIp { get; set; }

        /// <summary>
        /// Optional path to authenticate (if different from URL path).
        /// Allows access to any file within that path.
        /// Example: "/my-directory/" allows access to all files in that directory
        /// </summary>
        public string? TokenPath { get; set; }

        /// <summary>
        /// Optional comma-separated list of allowed country codes (e.g., "SI,GB")
        /// </summary>
        public string[]? TokenCountries { get; set; }

        /// <summary>
        /// Optional comma-separated list of blocked country codes (e.g., "SI,GB")
        /// </summary>
        public string[]? TokenCountriesBlocked { get; set; }

        /// <summary>
        /// Optional download speed limit in kilobytes per second (kB/s)
        /// </summary>
        public int? Limit { get; set; }
    }
}

