using System;

namespace Tinkering.Constants
{
    public static class AuthConstants
    {
        public static class Roles
        {
            public const string Learner = "Learner";
        }

        public static class Urls
        {
            public const string EmailVerificationFormat = "https://tinkering.vn/auth/verify-email?email={0}&token={1}";
            public const string PasswordResetFormat = "https://tinkering.vn/auth/reset-password?email={0}&token={1}";
        }

        public static class Subjects
        {
            public const string EmailVerification = "Xin chào {0} Vui lòng xác nhận email"; // keep original text
            public const string PasswordReset = "Khôi phục mật khẩu";
        }

        public static class Messages
        {
            // Login
            public const string InvalidCredentials = "Email hoặc mật khẩu không đúng";
            public const string AccountDisabled = "Tài khoản đã bị vô hiệu hóa";
            public const string AccountLockedOut = "Tài khoản tạm thời bị khóa, vui lòng thử lại sau ít phút";
            public const string LoginSuccess = "Đăng nhập thành công";
            public const string LoginErrorFormat = "Lỗi đăng nhập: {0}";

            // Register
            public const string EmailInUse = "Email đã được sử dụng";
            public const string UserNameInUse = "Tên người dùng đã được sử dụng";
            public const string RegisterError = "Lỗi đăng ký";
            public const string RegisterErrorFormat = "Lỗi đăng ký: {0}";
            public const string RegisterSuccessVerifyEmail = "Đăng ký thành công vui lòng xác minh email";

            // Google Login
            public const string GoogleTokenInvalid = "Token Google không hợp lệ";
            public const string GoogleCreateFailed = "Không thể tạo tài khoản Google";
            public const string GoogleLoginSuccess = "Đăng nhập Google thành công";
            public const string GoogleLoginErrorFormat = "Lỗi đăng nhập Google: {0}";

            // Refresh Token
            public const string RefreshTokenInvalid = "Refresh token không hợp lệ";
            public const string RefreshTokenInvalidOrExpired = "Refresh token không hợp lệ hoặc đã hết hạn";
            public const string RefreshTokenSuccess = "Token đã được làm mới thành công";
            public const string RefreshTokenErrorFormat = "Lỗi làm mới token: {0}";

            // Logout
            public const string LogoutSuccess = "Đăng xuất thành công";
            public const string LogoutErrorFormat = "Lỗi đăng xuất: {0}";

            // Verification
            public const string EmailNotFound = "Email không tồn tại trong hệ thống";
            public const string EmailAlreadyVerified = "Email đã được xác thực";
            public const string VerificationTokenInvalidOrExpired = "Token xác thực không hợp lệ hoặc đã hết hạn";
            public const string VerificationTokenMismatch = "Token xác thực không đúng";
            public const string EmailVerifyFailed = "Xác thực email thất bại";
            public const string EmailVerifySuccess = "Email đã được xác thực thành công";
            public const string VerifyEmailErrorFormat = "Lỗi xác thực email: {0}";
            public const string SendVerificationSuccess = "Email xác thực đã được gửi thành công";
            public const string SendVerificationErrorFormat = "Lỗi gửi email xác thực: {0}";

            // Forgot/Reset Password
            public const string MustVerifyEmailFirst = "Vui lòng xác thực email trước khi đặt lại mật khẩu";
            public const string ResetRequestNeutral = "Yêu cầu của bạn đã được xử lý";
            public const string ResetRequestErrorFormat = "Lỗi xử lý yêu cầu đặt lại mật khẩu: {0}";
            public const string ResetTokenInvalidOrExpired = "Token đặt lại mật khẩu không hợp lệ hoặc đã hết hạn";
            public const string ResetTokenMismatch = "Token đặt lại mật khẩu không đúng";
            public const string ResetFailed = "Đặt lại mật khẩu thất bại";
            public const string ResetSuccess = "Mật khẩu đã được đặt lại thành công";
            public const string ResetErrorFormat = "Lỗi đặt lại mật khẩu: {0}";
        }

        public static class ConfigKeys
        {
            public const string GoogleClientIdEnv = "GoogleClientId";
            public const string GoogleClientIdConfig = "Google:ClientId";
        }

        public static class SystemValues
        {
            public const string System = "System";
            public const string Google = "Google";
        }

        public static class ErrorMessages
        {
            public const string ResetRequestErrorFormat = "Lỗi xử lý yêu cầu đặt lại mật khẩu: {0}";
            public const string ResetErrorFormat = "Lỗi đặt lại mật khẩu: {0}";
        }
    }
}


