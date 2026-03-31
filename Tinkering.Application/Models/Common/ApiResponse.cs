using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.Common
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public int StatusCode { get; set; } = 200;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public static ApiResponse<T> Success(T data, string message = "Thành công", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> Success(string message = "Thành công", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message,
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> Error(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> Error(List<string> errors, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = "Xác thực thất bại",
                Errors = errors,
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> NotFound(string message = "Không tìm thấy tài nguyên")
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 404
            };
        }

        public static ApiResponse<T> Unauthorized(string message = "Truy cập không được phép")
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 401
            };
        }

        public static ApiResponse<T> Forbidden(string message = "Truy cập bị cấm")
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 403
            };
        }

        public static ApiResponse<T> BadRequest(string message = "Yêu cầu không hợp lệ", List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = 400
            };
        }

        public static ApiResponse<T> InternalServerError(string message = "Lỗi máy chủ nội bộ")
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 500
            };
        }
    }

    // Non-generic version for responses without data
    public class ApiResponse : ApiResponse<object>
    {
        public static new ApiResponse Success(string message = "Thành công", int statusCode = 200)
        {
            return new ApiResponse
            {
                IsSuccess = true,
                Message = message,
                StatusCode = statusCode
            };
        }

        public static new ApiResponse Error(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = statusCode
            };
        }

        public static new ApiResponse Error(List<string> errors, int statusCode = 400)
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = "Xác thực thất bại",
                Errors = errors,
                StatusCode = statusCode
            };
        }

        public static new ApiResponse NotFound(string message = "Không tìm thấy tài nguyên")
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 404
            };
        }

        public static new ApiResponse Unauthorized(string message = "Truy cập không được phép")
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 401
            };
        }

        public static new ApiResponse Forbidden(string message = "Truy cập bị cấm")
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 403
            };
        }

        public static new ApiResponse BadRequest(string message = "Yêu cầu không hợp lệ", List<string>? errors = null)
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = 400
            };
        }

        public static new ApiResponse InternalServerError(string message = "Lỗi máy chủ nội bộ")
        {
            return new ApiResponse
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 500
            };
        }
    }
}
