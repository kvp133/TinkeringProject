using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.SysUser
{
    /// <summary>
    /// UT-ChangePassword: SysUserService.ChangePasswordAsync tests
    /// </summary>
    public class SysUserServiceChangePasswordAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Changes password successfully")]
        public async Task ChangePassword_UTCID01_Success()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var userId = "user-1";
            var user = new ApplicationUser { Id = userId };
            var request = new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPassword123!",
                NewPassword = "NewPassword123!"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync(userId))
                .ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            await mocks.Service.ChangePasswordAsync(userId, request, CancellationToken.None);

            // Assert
            mocks.UserManager.Verify(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: User not found → throws")]
        public async Task ChangePassword_UTCID02_UserNotFound()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var request = new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPassword123!",
                NewPassword = "NewPassword123!"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync("non-existent"))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            await Assert.ThrowsAsync<System.Collections.Generic.KeyNotFoundException>(async () =>
                await mocks.Service.ChangePasswordAsync("non-existent", request, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Wrong current password → throws")]
        public async Task ChangePassword_UTCID03_WrongCurrentPassword()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var userId = "user-1";
            var user = new ApplicationUser { Id = userId };
            var request = new SysUserChangePasswordRequest
            {
                CurrentPassword = "WrongPassword",
                NewPassword = "NewPassword123!"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync(userId))
                .ReturnsAsync(user);
            var errors = new List<IdentityError>
            {
                new() { Code = "PasswordMismatch", Description = "Incorrect password" }
            };
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            // Act & Assert
            await Assert.ThrowsAsync<System.InvalidOperationException>(async () =>
                await mocks.Service.ChangePasswordAsync(userId, request, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Empty new password → validation error")]
        public async Task ChangePassword_UTCID04_BoundaryEmptyNewPassword()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var userId = "user-1";
            var user = new ApplicationUser { Id = userId };
            var request = new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPassword123!",
                NewPassword = ""
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync(userId))
                .ReturnsAsync(user);
            var errors = new List<IdentityError>
            {
                new() { Code = "PasswordTooShort", Description = "Password cannot be empty" }
            };
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            // Act & Assert
            await Assert.ThrowsAsync<System.InvalidOperationException>(async () =>
                await mocks.Service.ChangePasswordAsync(userId, request, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID05 - Exception: Database failure → throws")]
        public async Task ChangePassword_UTCID05_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var userId = "user-1";
            var user = new ApplicationUser { Id = userId };
            var request = new SysUserChangePasswordRequest
            {
                CurrentPassword = "OldPassword123!",
                NewPassword = "NewPassword123!"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync(userId))
                .ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword))
                .ThrowsAsync(new System.Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(async () =>
                await mocks.Service.ChangePasswordAsync(userId, request, CancellationToken.None));
        }
    }
}

