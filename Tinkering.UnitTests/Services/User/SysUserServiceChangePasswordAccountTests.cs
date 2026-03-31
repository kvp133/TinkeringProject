using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-ChangePassword: SysUserService.ChangePasswordAsync comprehensive scenarios.
    /// </summary>
    public class SysUserServiceChangePasswordAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Change password success")]
        public async Task ChangePassword_UTCID01_Success()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "OldPass123!", "NewPass456!"))
                .ReturnsAsync(IdentityResult.Success);

            await mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPass123!",
                NewPassword = "NewPass456!"
            });

            mocks.UserManager.Verify(m => m.ChangePasswordAsync(user, "OldPass123!", "NewPass456!"), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Current password wrong → throws InvalidOperationException")]
        public async Task ChangePassword_UTCID02_WrongCurrentPassword()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "WrongPass", "NewPass456!"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Incorrect password" }));

            var act = () => mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "WrongPass",
                NewPassword = "NewPass456!"
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Đổi mật khẩu thất bại*Incorrect password*");
        }

        [Fact(DisplayName = "UTCID03 - User not found → throws KeyNotFoundException")]
        public async Task ChangePassword_UTCID03_UserNotFound()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.FindByIdAsync("ghost-user")).ReturnsAsync((ApplicationUser?)null);

            var act = () => mocks.Service.ChangePasswordAsync("ghost-user", new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPass123!",
                NewPassword = "NewPass456!"
            });

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("*Không tìm thấy người dùng ghost-user*");
        }

        [Fact(DisplayName = "UTCID04 - Weak new password → throws InvalidOperationException")]
        public async Task ChangePassword_UTCID04_WeakPassword()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "OldPass123!", "weak"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password too weak" }));

            var act = () => mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPass123!",
                NewPassword = "weak"
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Đổi mật khẩu thất bại*Password too weak*");
        }

        [Fact(DisplayName = "UTCID05 - Empty current password → ChangePasswordAsync validates")]
        public async Task ChangePassword_UTCID05_EmptyCurrentPassword()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "", "NewPass456!"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password required" }));

            var act = () => mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "",
                NewPassword = "NewPass456!"
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Đổi mật khẩu thất bại*Password required*");
        }

        [Fact(DisplayName = "UTCID06 - Empty new password → ChangePasswordAsync validates")]
        public async Task ChangePassword_UTCID06_EmptyNewPassword()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "OldPass123!", ""))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password required" }));

            var act = () => mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPass123!",
                NewPassword = ""
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Đổi mật khẩu thất bại*Password required*");
        }

        [Fact(DisplayName = "UTCID07 - Same password (new = old) → Identity validates")]
        public async Task ChangePassword_UTCID07_SamePassword()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "SamePass123!", "SamePass123!"))
                .ReturnsAsync(IdentityResult.Success); // Identity may allow this

            await mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "SamePass123!",
                NewPassword = "SamePass123!"
            });

            // Should succeed - Identity doesn't prevent same password
            mocks.UserManager.Verify(m => m.ChangePasswordAsync(user, "SamePass123!", "SamePass123!"), Times.Once);
        }

        [Fact(DisplayName = "UTCID08 - Very long passwords (boundary test) → success")]
        public async Task ChangePassword_UTCID08_VeryLongPasswords()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };
            var longPassword = new string('a', 100) + "1!A"; // 103 chars

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, longPassword, longPassword + "new"))
                .ReturnsAsync(IdentityResult.Success);

            await mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = longPassword,
                NewPassword = longPassword + "new"
            });

            mocks.UserManager.Verify(m => m.ChangePasswordAsync(
                user, 
                longPassword, 
                longPassword + "new"), Times.Once);
        }

        [Fact(DisplayName = "UTCID09 - Special characters in password → success")]
        public async Task ChangePassword_UTCID09_SpecialChars()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };
            var specialPass = "P@$$w0rd!#$%^&*()";

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, "OldPass123!", specialPass))
                .ReturnsAsync(IdentityResult.Success);

            await mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPass123!",
                NewPassword = specialPass
            });

            mocks.UserManager.Verify(m => m.ChangePasswordAsync(user, "OldPass123!", specialPass), Times.Once);
        }

        [Fact(DisplayName = "UTCID10 - Null password values → ChangePasswordAsync handles")]
        public async Task ChangePassword_UTCID10_NullPasswords()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, null!, null!))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password cannot be null" }));

            var act = () => mocks.Service.ChangePasswordAsync("user-1", new SysUserChangePasswordRequest
            {
                CurrentPassword = null!,
                NewPassword = null!
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Đổi mật khẩu thất bại*Password cannot be null*");
        }
    }
}
