using Microsoft.Extensions.Configuration;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Net.payOS;
using Net.payOS.Types;
using System.Text;
using System.Security.Cryptography;
using System.Text.Json;

namespace Tinkering.Application.Services
{
    public class PayOSService : IPayOSService
    {
        private readonly PayOS _payOSClient;
        private readonly string _checksumKey;
        private static readonly Random _random = new Random();
        private const int MAX_DESCRIPTION_LENGTH = 25;

        public PayOSService(IConfiguration configuration)
        {
            var clientId = configuration["PayOS:ClientId"];
            var apiKey = configuration["PayOS:ApiKey"];
            _checksumKey = configuration["PayOS:ChecksumKey"] ?? string.Empty;

            if (string.IsNullOrWhiteSpace(clientId) || 
                string.IsNullOrWhiteSpace(apiKey) || 
                string.IsNullOrWhiteSpace(_checksumKey))
            {
                throw new InvalidOperationException("Cấu hình PayOS bị thiếu. Vui lòng kiểm tra appsettings.json");
            }

            _payOSClient = new PayOS(clientId, apiKey, _checksumKey);
        }

        private string TruncateDescription(string description)
        {
            if (string.IsNullOrEmpty(description))
                return "Thanh toán cho đăng ký";

            return description.Length <= MAX_DESCRIPTION_LENGTH 
                ? description 
                : description.Substring(0, MAX_DESCRIPTION_LENGTH);
        }

        public async Task<ApiResponse<PayOSPaymentResponse>> CreatePaymentAsync(
            PayOSPaymentRequest request, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var orderId = request.OrderId;
                var truncatedDescription = TruncateDescription(request.Description);
                
                var items = new List<ItemData>
                {
                    new ItemData(truncatedDescription, 1, (int)request.Amount)
                };

                var paymentData = new PaymentData(
                    orderId,
                    (int)request.Amount,
                    truncatedDescription,
                    items,
                    request.CancelUrl,
                    request.ReturnUrl,
                    DateTimeOffset.FromUnixTimeSeconds(request.ExpiredAt).DateTime.ToString("yyyy-MM-dd HH:mm:ss")
                );

                var result = await _payOSClient.createPaymentLink(paymentData);
                var response = new PayOSPaymentResponse
                {
                    Code = "00",
                    Message = "Thành công",
                    Data = new PayOSPaymentData
                    {
                        PaymentId = result.orderCode.ToString(),
                        CheckoutUrl = result.checkoutUrl,
                        QrCode = result.qrCode,
                        Status = result.status,
                        AccountNumber = result.accountNumber,
                        Bin = result.bin,
                        Currency = result.currency,

                    }
                };

                return ApiResponse<PayOSPaymentResponse>.Success(response, "Tạo link thanh toán thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PayOSPaymentResponse>.Error(
                    $"Lỗi khi tạo thanh toán: {ex.Message}",
                    500);
            }
        }

        public async Task<ApiResponse<PayOSPaymentStatus>> GetPaymentStatusAsync(
            string orderCode, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderCode) || !int.TryParse(orderCode, out var orderCodeInt))
                {
                    return ApiResponse<PayOSPaymentStatus>.Error(
                        "OrderCode không hợp lệ",
                        400);
                }

                var info = await _payOSClient.getPaymentLinkInformation(orderCodeInt);
                
                var response = new PayOSPaymentStatus
                {
                    Code = "00",
                    Message = "Thành công",
                    Data = new PayOSPaymentStatusData
                    {
                        PaymentId = info.orderCode.ToString(),
                        OrderCode = info.orderCode.ToString(),
                        Amount = info.amount,
                        Status = info.status,
                        PaymentMethod = "PayOS",
                        CreatedAt = DateTime.Parse(info.createdAt),
                        PaidAt = null
                    }
                };

                return ApiResponse<PayOSPaymentStatus>.Success(response, "Lấy thông tin thanh toán thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PayOSPaymentStatus>.Error(
                    $"Lỗi khi lấy thông tin thanh toán: {ex.Message}",
                    500);
            }
        }

        public async Task<ApiResponse<bool>> VerifyPaymentAsync(
            string paymentId, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentId) || !int.TryParse(paymentId, out var paymentIdInt))
                {
                    return ApiResponse<bool>.Error(
                        "PaymentId không hợp lệ",
                        400);
                }

                var info = await _payOSClient.getPaymentLinkInformation(paymentIdInt);
                var isPaid = info.status == "PAID";

                return ApiResponse<bool>.Success(
                    isPaid, 
                    isPaid ? "Thanh toán đã được xác nhận" : "Thanh toán chưa được xác nhận");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error(
                    $"Lỗi khi xác minh thanh toán: {ex.Message}",
                    500);
            }
        }

        public async Task<ApiResponse<bool>> ConfirmWebhookAsync(
            string webhookUrl,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(webhookUrl))
                {
                    return ApiResponse<bool>.Error(
                        "WebhookUrl không được để trống",
                        400);
                }

                await _payOSClient.confirmWebhook(webhookUrl);

                return ApiResponse<bool>.Success(true, "Xác nhận webhook thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error(
                    $"Lỗi khi xác nhận webhook: {ex.Message}",
                    500);
            }
        }
        public ApiResponse<bool> VerifyPaymentWebhook(WebhookType webhookBody)
        {
            try
            {
                if (webhookBody == null)
                {
                    return ApiResponse<bool>.Error("Webhook không hợp lệ", 200);
                }

                var webhookData = _payOSClient.verifyPaymentWebhookData(webhookBody);
                return ApiResponse<bool>.Success(true, "Xác thực webhook thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error($"Lỗi khi xác thực webhook: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Convert PayOSWebhookRequest to WebhookType for PayOS SDK
        /// </summary>
        public WebhookType ConvertToWebhookType(PayOSWebhookRequest webhookRequest)
        {
            // Serialize PayOSWebhookRequest to JSON
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var json = JsonSerializer.Serialize(webhookRequest, jsonOptions);
            
            // Deserialize to WebhookType
            return JsonSerializer.Deserialize<WebhookType>(json, jsonOptions) 
                ?? throw new InvalidOperationException("Không thể chuyển đổi PayOSWebhookRequest sang WebhookType");
        }

        public async Task<ApiResponse<bool>> VerifyWebhookSignature(
            string signature, 
            PayOSWebhookRequest webhookData, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(signature))
                {
                    return ApiResponse<bool>.Error(
                        "Signature không được để trống",
                        400);
                }

                // Build data string for signature
                var dataString = BuildSignatureDataString(webhookData);

                // Calculate HMAC-SHA256
                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_checksumKey));
                var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataString));
                var calculatedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

                // Compare signatures
                var isValid = calculatedSignature.Equals(signature, StringComparison.OrdinalIgnoreCase);
                
                return ApiResponse<bool>.Success(
                    isValid, 
                    isValid ? "Chữ ký hợp lệ" : "Chữ ký không hợp lệ");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error(
                    $"Lỗi khi xác minh chữ ký webhook: {ex.Message}",
                    500);
            }
        }

        /// <summary>
        /// Build signature data string according to PayOS spec:
        /// - Format: key1=value1&key2=value2... với value được encodeURI
        /// - Null/undefined = ""
        /// - Sắp xếp theo key alphabet
        /// </summary>
        public string BuildSignatureDataString(PayOSWebhookRequest webhookData)
        {
            var properties = new Dictionary<string, string>();

            // Add root level properties (except signature)
            properties["code"] = webhookData.code ?? string.Empty;
            properties["desc"] = webhookData.desc ?? string.Empty;
            properties["success"] = webhookData.success.ToString().ToLower();

            // Add data properties (flatten nested object)
            if (webhookData.data != null)
            {
                var dataType = webhookData.data.GetType();
                foreach (var prop in dataType.GetProperties())
                {
                    var value = prop.GetValue(webhookData.data);
                    var stringValue = value switch
                    {
                        null => string.Empty,
                        string s => s,
                        bool b => b.ToString().ToLower(),
                        int i => i.ToString(),
                        _ => value.ToString() ?? string.Empty
                    };
                    properties[prop.Name] = stringValue;
                }
            }

            // Sort properties by key alphabetically
            var sortedProperties = properties.OrderBy(x => x.Key);

            // Create the data string in format key1=encodeURI(value1)&key2=encodeURI(value2)...
            var dataString = string.Join("&", sortedProperties.Select(x => 
                $"{x.Key}={Uri.EscapeDataString(x.Value)}"));

            return dataString;
        }
    }
}
