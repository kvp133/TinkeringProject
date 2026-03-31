using Tinkering.Application.Models.Common;

namespace Tinkering.Application.Models.Auth
{
    public class AuthResponse : ApiResponse<AuthData>
    {
        public static AuthResponse Success(AuthData data, string message = "Xác thực thành công")
        {
            return new AuthResponse
            {
                IsSuccess = true,
                Message = message,
                Data = data,
                StatusCode = 200
            };
        }

        public static new AuthResponse Error(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = statusCode
            };
        }

        public static new AuthResponse Unauthorized(string message = "Thông tin đăng nhập không hợp lệ")
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 401
            };
        }

        public static new AuthResponse BadRequest(string message = "Yêu cầu không hợp lệ", List<string>? errors = null)
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = 400
            };
        }

        public static new AuthResponse Forbidden(string message = "Không có quyền truy cập")
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 403
            };
        }
    }
}
