using Tinkering.Application.Models.Auth;
using Tinkering.Application.Models.Common;

namespace Tinkering.Application.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> RefreshTokenAsync(string refreshToken);
        Task<ApiResponse> LogoutAsync(string userId);
        Task<AuthResponse> GoogleLoginAsync(GoogleLoginRequest request);
        
        // Email verification methods
        Task<ApiResponse> SendEmailVerificationAsync(EmailVerificationRequest request);
        Task<ApiResponse> VerifyEmailAsync(VerifyEmailRequest request);
        
        // Password reset methods
        Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<ApiResponse> ResetPasswordAsync(ResetPasswordRequest request);
        
        // Check availability methods
        Task<ApiResponse<bool>> CheckEmailExistsAsync(string email);
        Task<ApiResponse<bool>> CheckUserNameExistsAsync(string userName);
    }
}
