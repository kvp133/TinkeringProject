using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using System.Security.Cryptography;
using System.Linq;
using Tinkering.Utils;

namespace Tinkering.Application.Services
{
    public class BunnyService : IBunnyService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BunnyService> _logger;

        public BunnyService(HttpClient httpClient, IConfiguration configuration, ILogger<BunnyService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<BunnyVideoInfo> UploadVideoAsync(IFormFile videoFile, string title, string? description = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var apiKey = _configuration["Bunny:ApiKey"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(apiKey))
                {
                    throw new InvalidOperationException("Cấu hình Bunny.net bị thiếu. Vui lòng thiết lập Bunny:LibraryId và Bunny:ApiKey trong appsettings.json");
                }

                // Step 1: Create video object in Bunny.net library
                var createVideoRequest = new
                {
                    title = title,
                    description = description ?? string.Empty
                };

                var createVideoJson = JsonSerializer.Serialize(createVideoRequest);
                var createVideoContent = new StringContent(createVideoJson, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var createResponse = await _httpClient.PostAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos", 
                    createVideoContent, 
                    cancellationToken);

                if (!createResponse.IsSuccessStatusCode)
                {
                    var errorContent = await createResponse.Content.ReadAsStringAsync(cancellationToken);
                    throw new HttpRequestException($"Không thể tạo video trong Bunny.net: {createResponse.StatusCode} - {errorContent}");
                }

                var createResult = await createResponse.Content.ReadAsStringAsync(cancellationToken);
                var createVideoResponse = JsonSerializer.Deserialize<BunnyCreateVideoResponse>(createResult, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (createVideoResponse?.Guid == null)
                {
                    throw new InvalidOperationException("Không thể lấy ID video từ phản hồi của Bunny.net");
                }

                // Step 2: Upload video file
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                using var videoStream = videoFile.OpenReadStream();
                var videoContent = new StreamContent(videoStream);
                videoContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(videoFile.ContentType ?? "video/mp4");

                var uploadResponse = await _httpClient.PutAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos/{createVideoResponse.Guid}", 
                    videoContent, 
                    cancellationToken);

                if (!uploadResponse.IsSuccessStatusCode)
                {
                    var errorContent = await uploadResponse.Content.ReadAsStringAsync(cancellationToken);
                    throw new HttpRequestException($"Không thể tải video lên Bunny.net: {uploadResponse.StatusCode} - {errorContent}");
                }

                // Step 3: Get video details
                var videoDetails = await GetVideoDetailsAsync(createVideoResponse.Guid, cancellationToken);

                var cdnUrl = _configuration["Bunny:CdnUrl"] ?? $"https://{libraryId}.b-cdn.net";
                var embedUrl = _configuration["Bunny:EmbedUrl"] ?? $"https://iframe.mediadelivery.net/embed/{libraryId}";

                // Lấy durationVideo từ videoDetails nếu có, nếu không thì lấy tạm bằng 0
                var durationVideo = int.Parse(videoDetails?.length ?? "0");
                var widthVideo = int.Parse(videoDetails?.Width ?? "0");
                var heightVideo = int.Parse(videoDetails?.Height ?? "0");
                //var sizeVideo = long.Parse(videoDetails?.Size ?? "0");

                return new BunnyVideoInfo
                {
                    VideoId = createVideoResponse.Guid,
                    Title = title,
                    Description = description ?? string.Empty,
                    PlayerUrl = $"{cdnUrl}/{createVideoResponse.Guid}/playlist.m3u8",
                    EmbedUrl = $"{embedUrl}/{createVideoResponse.Guid}",
                    ThumbnailUrl = $"{cdnUrl}/{createVideoResponse.Guid}/thumbnail.jpg",
                    SizeBytes = videoFile.Length,
                    DurationSeconds = durationVideo,
                    Width = widthVideo,
                    Height = heightVideo,
                    ContentType = videoFile.ContentType ?? "video/mp4",
                    CreatedAt = DateTime.UtcNow,
                    Status = Mst_Video.VideoStatus.Processing
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải video lên Bunny.net");
                throw;
            }
        }

        public async Task<BunnyPlayerInfo> GetPlayerInfoAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var apiKey = _configuration["Bunny:ApiKey"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(apiKey))
                {
                    return new BunnyPlayerInfo
                    {
                        IsReady = false,
                        ErrorMessage = "Cấu hình Bunny.net bị thiếu"
                    };
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await _httpClient.GetAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos/{bunnyVideoId}", 
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return new BunnyPlayerInfo
                    {
                        IsReady = false,
                        ErrorMessage = $"Không thể lấy thông tin video: {response.StatusCode}"
                    };
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var videoInfo = JsonSerializer.Deserialize<BunnyVideoDetails>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (videoInfo == null)
                {
                    return new BunnyPlayerInfo
                    {
                        IsReady = false,
                        ErrorMessage = "Không thể phân tích thông tin video"
                    };
                }

                var cdnUrl = _configuration["Bunny:CdnUrl"] ?? $"https://{libraryId}.b-cdn.net";
                var embedUrl = _configuration["Bunny:EmbedUrl"] ?? $"https://iframe.mediadelivery.net/embed/{libraryId}";

                var isReady = JsonUtils.IsBunnyVideoFinished(videoInfo.Status);
                return new BunnyPlayerInfo
                {
                    PlayerUrl = $"{cdnUrl}/{bunnyVideoId}/play.mp4",
                    EmbedUrl = $"{embedUrl}/{bunnyVideoId}",
                    ThumbnailUrl = $"{cdnUrl}/{bunnyVideoId}/thumbnail.jpg",
                    IsReady = isReady,
                    ErrorMessage = !isReady ? $"Trạng thái video: {videoInfo.Status}" : null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin player từ Bunny.net cho video {VideoId}", bunnyVideoId);
                return new BunnyPlayerInfo
                {
                    IsReady = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        public async Task<bool> DeleteVideoAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var apiKey = _configuration["Bunny:ApiKey"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogError("Cấu hình Bunny.net bị thiếu");
                    return false;
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await _httpClient.DeleteAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos/{bunnyVideoId}", 
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Video {VideoId} đã được xóa khỏi Bunny.net", bunnyVideoId);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Không thể xóa video {VideoId} khỏi Bunny.net: {StatusCode} - {Error}", 
                        bunnyVideoId, response.StatusCode, errorContent);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa video khỏi Bunny.net: {VideoId}", bunnyVideoId);
                return false;
            }
        }

        public Task<string?> GetThumbnailUrlAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var cdnUrl = _configuration["Bunny:CdnUrl"];
                
                if (string.IsNullOrEmpty(libraryId))
                {
                    return Task.FromResult<string?>(null);
                }

                if (string.IsNullOrEmpty(cdnUrl))
                {
                    cdnUrl = $"https://{libraryId}.b-cdn.net";
                }

                return Task.FromResult<string?>($"{cdnUrl}/{bunnyVideoId}/thumbnail.jpg");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thumbnail từ Bunny.net cho video {VideoId}", bunnyVideoId);
                return Task.FromResult<string?>(null);
            }
        }

        public async Task<BunnyHeatmapData?> GetVideoHeatmapAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var apiKey = _configuration["Bunny:ApiKey"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(apiKey))
                {
                    return null;
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await _httpClient.GetAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos/{bunnyVideoId}/play/heatmap", 
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Không thể lấy dữ liệu heatmap cho video {VideoId}: {StatusCode}", bunnyVideoId, response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var heatmapData = JsonSerializer.Deserialize<BunnyHeatmapData>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return heatmapData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy dữ liệu heatmap từ Bunny.net cho video {VideoId}", bunnyVideoId);
                return null;
            }
        }

        public async Task<BunnyVideoInfo?> GetVideoInfoAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var apiKey = _configuration["Bunny:ApiKey"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogError("Cấu hình Bunny.net bị thiếu");
                    return null;
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await _httpClient.GetAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos/{bunnyVideoId}", 
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Không thể lấy thông tin video cho {VideoId}: {StatusCode}", bunnyVideoId, response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var videoDetails = JsonSerializer.Deserialize<BunnyVideoDetails>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (videoDetails == null)
                {
                    _logger.LogWarning("Không thể phân tích chi tiết video cho {VideoId}", bunnyVideoId);
                    return null;
                }

                var cdnUrl = _configuration["Bunny:CdnUrl"] ?? $"https://{libraryId}.b-cdn.net";
                var embedUrl = _configuration["Bunny:EmbedUrl"] ?? $"https://iframe.mediadelivery.net/embed/{libraryId}";

                return new BunnyVideoInfo
                {
                    VideoId = bunnyVideoId,
                    Title = videoDetails.Title,
                    Description = string.Empty, // Bunny.net API doesn't return description in details
                    PlayerUrl = $"{cdnUrl}/{bunnyVideoId}/play.mp4",
                    EmbedUrl = $"{embedUrl}/{bunnyVideoId}",
                    ThumbnailUrl = $"{cdnUrl}/{bunnyVideoId}/thumbnail.jpg",
                    SizeBytes = long.Parse(videoDetails.Size),
                    DurationSeconds = int.Parse(videoDetails.length),
                    Width = int.Parse(videoDetails.Width),
                    Height = int.Parse(videoDetails.Height),
                    ContentType = "video/mp4", // Default content type
                    CreatedAt = DateTime.Parse(videoDetails.DateCreated),
                    Status = JsonUtils.IsBunnyVideoFinished(videoDetails.Status) 
                        ? Mst_Video.VideoStatus.Ready 
                        : Mst_Video.VideoStatus.Processing
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin video từ Bunny.net cho video {VideoId}", bunnyVideoId);
                return null;
            }
        }

        /// <summary>
        /// Generates a token for BunnyCDN Token Authentication
        /// Algorithm: Base64Encode(SHA256_RAW(token_security_key + signed_url + expiration + (optional)remote_ip + (optional)encoded_query_parameters))
        /// Official documentation: https://docs.bunny.net/docs/cdn-token-authentication
        /// 
        /// Example hashable base: security-key/my-directory/12345192.168.1.1token_countries=SI,GB&width=500&token_path=/my-directory/
        /// </summary>
        /// <param name="signaturePath">Signature path used for hashing (e.g., "/video123/" or "/video123/playlist.m3u8")</param>
        /// <param name="securityKey">Security token found in your pull zone</param>
        /// <param name="expires">Expiration timestamp (UNIX timestamp)</param>
        /// <param name="options">Optional signing options (IP, token_path, countries, limit)</param>
        /// <returns>Token string</returns>
        private string GenerateToken(
            string signaturePath,
            string securityKey,
            long expires,
            TokenSigningOptions? options = null)
        {
            // Build hashable base: token_security_key + signed_url + expiration
            // Note: signed_url is the signature path (which may be token_path or urlPath)
            var hashableBase = $"{securityKey}{signaturePath}{expires}";

            // Add optional remote IP
            if (!string.IsNullOrEmpty(options?.UserIp))
            {
                hashableBase += options.UserIp;
            }

            // Build query parameters (excluding token and expires)
            // Note: token_path is ALWAYS included in query parameters if provided, even if used as signature path
            // Example: security-key/my-directory/12345...token_path=/my-directory/
            var queryParams = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(options?.TokenPath))
            {
                queryParams["token_path"] = options.TokenPath;
            }

            if (options?.TokenCountries != null && options.TokenCountries.Length > 0)
            {
                queryParams["token_countries"] = string.Join(",", options.TokenCountries.Select(c => c.ToUpperInvariant()));
            }

            if (options?.TokenCountriesBlocked != null && options.TokenCountriesBlocked.Length > 0)
            {
                queryParams["token_countries_blocked"] = string.Join(",", options.TokenCountriesBlocked.Select(c => c.ToUpperInvariant()));
            }

            if (options?.Limit.HasValue == true)
            {
                queryParams["limit"] = options.Limit.Value.ToString();
            }

            // Add query parameters to hashable base (sorted alphabetically, form-encoded format, NOT URL encoded)
            if (queryParams.Count > 0)
            {
                var sortedParams = queryParams
                    .OrderBy(kvp => kvp.Key)
                    .Select(kvp => $"{kvp.Key}={kvp.Value}")
                    .ToList();

                var queryString = string.Join("&", sortedParams);
                hashableBase += queryString;
            }

            // Generate SHA256 hash (raw bytes)
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(hashableBase));

            // Base64 encode
            var base64Hash = Convert.ToBase64String(hashBytes);

            // Format token: replace '\n' with '', '+' with '-', '/' with '_' and '=' with ''
            var token = base64Hash.Replace("\n", "")
                                  .Replace("+", "-")
                                  .Replace("/", "_")
                                  .Replace("=", "");

            return token;
        }

        /// <summary>
        /// Signs a URL with token authentication using query parameter format
        /// Format: https://domain.com/path?token=...&expires=...&token_path=...
        /// Official documentation: https://docs.bunny.net/docs/cdn-token-authentication
        /// 
        /// By default (no token_path): Full path is used for signing, only that specific path is allowed.
        /// Example: /my-partial/url/playlist.m3u8 - only this file can be accessed
        /// 
        /// With token_path: token_path is used as signature path, allows access to any file within that path.
        /// Example: token_path=/my-partial/url/ - all files in that directory can be accessed
        /// </summary>
        /// <param name="baseUrl">Base URL (e.g., "https://yourzone.b-cdn.net")</param>
        /// <param name="urlPath">URL path to sign (e.g., "/video123/playlist.m3u8")</param>
        /// <param name="securityKey">Security token found in your pull zone</param>
        /// <param name="expiresAt">Expiration date/time</param>
        /// <param name="options">Optional signing options</param>
        /// <returns>Signed URL with token</returns>
        private string SignUrlWithQueryParameters(
            string baseUrl,
            string urlPath,
            string securityKey,
            DateTimeOffset expiresAt,
            TokenSigningOptions? options = null)
        {
            var expires = expiresAt.ToUnixTimeSeconds();
            
            // Determine signature path:
            // - If token_path is provided, use it as signature path (allows access to any file in that directory)
            // - Otherwise, use urlPath as signature path (only that specific file can be accessed)
            var signaturePath = !string.IsNullOrEmpty(options?.TokenPath) 
                ? options.TokenPath 
                : urlPath;
            
            // Generate token: token_path is always included in query parameters if provided
            var token = GenerateToken(signaturePath, securityKey, expires, options);

            // Build query parameters (URL encoded for the actual URL)
            var queryParts = new List<string>
            {
                $"token={Uri.EscapeDataString(token)}",
                $"expires={expires}"
            };

            if (!string.IsNullOrEmpty(options?.TokenPath))
            {
                queryParts.Add($"token_path={Uri.EscapeDataString(options.TokenPath)}");
            }

            if (options?.TokenCountries != null && options.TokenCountries.Length > 0)
            {
                queryParts.Add($"token_countries={Uri.EscapeDataString(string.Join(",", options.TokenCountries))}");
            }

            if (options?.TokenCountriesBlocked != null && options.TokenCountriesBlocked.Length > 0)
            {
                queryParts.Add($"token_countries_blocked={Uri.EscapeDataString(string.Join(",", options.TokenCountriesBlocked))}");
            }

            if (options?.Limit.HasValue == true)
            {
                queryParts.Add($"limit={options.Limit.Value}");
            }

            var queryString = string.Join("&", queryParts);
            var signedUrl = $"{baseUrl.TrimEnd('/')}{urlPath}?{queryString}";

            return signedUrl;
        }

        /// <summary>
        /// Signs a URL with token authentication using URL path format
        /// Format: https://domain.com/bcdn_token=...&expires=...&token_path=.../path
        /// Useful for video delivery because any sub-request to the same directory will have the token included
        /// Official documentation: https://docs.bunny.net/docs/cdn-token-authentication
        /// 
        /// By default (no token_path): Full path is used for signing, only that specific path is allowed.
        /// Example: /my-partial/url/playlist.m3u8 - only this file can be accessed
        /// 
        /// With token_path: token_path is used as signature path, allows access to any file within that path.
        /// Example: token_path=/my-partial/url/ - all files in that directory can be accessed
        /// </summary>
        /// <param name="baseUrl">Base URL (e.g., "https://yourzone.b-cdn.net")</param>
        /// <param name="urlPath">URL path to sign (e.g., "/video123/playlist.m3u8")</param>
        /// <param name="securityKey">Security token found in your pull zone</param>
        /// <param name="expiresAt">Expiration date/time</param>
        /// <param name="options">Optional signing options</param>
        /// <returns>Signed URL with token in path format</returns>
        private string SignUrlWithPath(
            string baseUrl,
            string urlPath,
            string securityKey,
            DateTimeOffset expiresAt,
            TokenSigningOptions? options = null)
        {
            var expires = expiresAt.ToUnixTimeSeconds();
            
            // Determine signature path:
            // - If token_path is provided, use it as signature path (allows access to any file in that directory)
            // - Otherwise, use urlPath as signature path (only that specific file can be accessed)
            // According to docs: "When generating the token, the token_path parameter does not need to include the signature path"
            var signaturePath = !string.IsNullOrEmpty(options?.TokenPath) 
                ? options.TokenPath 
                : urlPath;
            
            // Generate token: token_path is always included in query parameters if provided
            var token = GenerateToken(signaturePath, securityKey, expires, options);

            // Build path parameters (URL encoded)
            var pathParts = new List<string>
            {
                $"bcdn_token={Uri.EscapeDataString(token)}",
                $"expires={expires}"
            };

            if (!string.IsNullOrEmpty(options?.TokenPath))
            {
                pathParts.Add($"token_path={Uri.EscapeDataString(options.TokenPath)}");
            }

            if (options?.TokenCountries != null && options.TokenCountries.Length > 0)
            {
                pathParts.Add($"token_countries={Uri.EscapeDataString(string.Join(",", options.TokenCountries))}");
            }

            if (options?.TokenCountriesBlocked != null && options.TokenCountriesBlocked.Length > 0)
            {
                pathParts.Add($"token_countries_blocked={Uri.EscapeDataString(string.Join(",", options.TokenCountriesBlocked))}");
            }

            if (options?.Limit.HasValue == true)
            {
                pathParts.Add($"limit={options.Limit.Value}");
            }

            var pathParams = string.Join("&", pathParts);
            var signedUrl = $"{baseUrl.TrimEnd('/')}/{pathParams}{urlPath}";

            return signedUrl;
        }

        public string GenerateSignedUrl(string bunnyVideoId, int expirationMinutes = 60)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var tokenSecurityKey = _configuration["Bunny:TokenSecurityKey"];
                var embedUrl = _configuration["Bunny:EmbedUrl"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(tokenSecurityKey))
                {
                    throw new InvalidOperationException("Cấu hình token Bunny.net bị thiếu");
                }

                var baseUrl = embedUrl ?? $"https://iframe.mediadelivery.net/embed/{libraryId}";
                var urlPath = $"/{bunnyVideoId}";
                var expiration = DateTimeOffset.UtcNow.AddMinutes(expirationMinutes);

                return SignUrlWithQueryParameters(baseUrl, urlPath, tokenSecurityKey, expiration);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo signed URL cho video {VideoId}", bunnyVideoId);
                throw;
            }
        }

        public string GenerateSignedPlayerUrl(string bunnyVideoId, int expirationMinutes = 60)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var tokenSecurityKey = _configuration["Bunny:TokenSecurityKey"];
                var cdnUrl = _configuration["Bunny:CdnUrl"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(tokenSecurityKey))
                {
                    throw new InvalidOperationException("Cấu hình token Bunny.net bị thiếu");
                }

                var baseUrl = cdnUrl ?? $"https://{libraryId}.b-cdn.net";
                var urlPath = $"/{bunnyVideoId}/playlist.m3u8";
                var expiration = DateTimeOffset.UtcNow.AddMinutes(expirationMinutes);

                // Use path-based signing for player URLs (useful for video delivery with sub-requests)
                var options = new TokenSigningOptions
                {
                    TokenPath = $"/{bunnyVideoId}/"
                };

                return SignUrlWithPath(baseUrl, urlPath, tokenSecurityKey, expiration, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo signed player URL cho video {VideoId}", bunnyVideoId);
                throw;
            }
        }

        public bool ValidateToken(string token, string bunnyVideoId, long expires, string? urlPath = null, string? userIp = null, string? queryParameters = null)
        {
            try
            {
                var tokenSecurityKey = _configuration["Bunny:TokenSecurityKey"];

                if (string.IsNullOrEmpty(tokenSecurityKey))
                {
                    return false;
                }

                // Check if token is expired
                var currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (currentTime > expires)
                {
                    return false;
                }

                // Use provided urlPath or default to video path
                if (string.IsNullOrEmpty(urlPath))
                {
                    urlPath = $"/{bunnyVideoId}";
                }

                // Parse query parameters if provided
                TokenSigningOptions? options = null;
                string? tokenPath = null;
                
                if (!string.IsNullOrEmpty(userIp) || !string.IsNullOrEmpty(queryParameters))
                {
                    options = new TokenSigningOptions
                    {
                        UserIp = userIp
                    };

                    // Parse query parameters string into options
                    if (!string.IsNullOrEmpty(queryParameters))
                    {
                        var paramsDict = new Dictionary<string, string>();
                        var pairs = queryParameters.Split('&');
                        foreach (var pair in pairs)
                        {
                            var parts = pair.Split('=', 2);
                            if (parts.Length == 2)
                            {
                                var key = Uri.UnescapeDataString(parts[0]);
                                var value = Uri.UnescapeDataString(parts[1]);
                                paramsDict[key] = value;
                            }
                        }

                        if (paramsDict.ContainsKey("token_path"))
                        {
                            tokenPath = paramsDict["token_path"];
                            options.TokenPath = tokenPath;
                        }

                        if (paramsDict.ContainsKey("token_countries"))
                        {
                            options.TokenCountries = paramsDict["token_countries"].Split(',');
                        }

                        if (paramsDict.ContainsKey("token_countries_blocked"))
                        {
                            options.TokenCountriesBlocked = paramsDict["token_countries_blocked"].Split(',');
                        }

                        if (paramsDict.ContainsKey("limit") && int.TryParse(paramsDict["limit"], out var limit))
                        {
                            options.Limit = limit;
                        }
                    }
                }

                // Try to validate token - need to check both scenarios:
                // 1. Query parameter format: urlPath is signature path, token_path is in query params
                // 2. Path-based format: token_path is signature path (if provided)
                
                // Scenario 1: Query parameter format (urlPath used as signature path)
                var expectedToken1 = GenerateToken(urlPath, tokenSecurityKey, expires, options);
                if (string.Equals(token, expectedToken1, StringComparison.Ordinal))
                {
                    return true;
                }

                // Scenario 2: Path-based format (token_path used as signature path)
                if (!string.IsNullOrEmpty(tokenPath))
                {
                    var expectedToken2 = GenerateToken(tokenPath, tokenSecurityKey, expires, options);
                    if (string.Equals(token, expectedToken2, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xác thực token cho video {VideoId}", bunnyVideoId);
                return false;
            }
        }


        public async Task<BunnyVideoDetails?> GetVideoDetailsAsync(string bunnyVideoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var libraryId = _configuration["Bunny:LibraryId"];
                var apiKey = _configuration["Bunny:ApiKey"];

                if (string.IsNullOrEmpty(libraryId) || string.IsNullOrEmpty(apiKey))
                {
                    return null;
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("AccessKey", apiKey);
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await _httpClient.GetAsync(
                    $"https://video.bunnycdn.com/library/{libraryId}/videos/{bunnyVideoId}", 
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                
                // Parse JSON using JsonDocument to handle both string and number types
                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;
                
                var videoDetails = new BunnyVideoDetails
                {
                    Guid = JsonUtils.GetJsonValueAsString(root, "guid"),
                    Title = JsonUtils.GetJsonValueAsString(root, "title"),
                    Status = JsonUtils.GetJsonValueAsString(root, "status"),
                    length = JsonUtils.GetJsonValueAsString(root, "length"),
                    Width = JsonUtils.GetJsonValueAsString(root, "width"),
                    Height = JsonUtils.GetJsonValueAsString(root, "height"),
                    Size = JsonUtils.GetJsonValueAsString(root, "size"),
                    DateCreated = JsonUtils.GetJsonValueAsString(root, "dateCreated"),
                    DateUpdated = JsonUtils.GetJsonValueAsString(root, "dateUpdated")
                };
                
                return videoDetails;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy chi tiết video từ Bunny.net cho video {VideoId}", bunnyVideoId);
                return null;
            }
        }
    }
}


