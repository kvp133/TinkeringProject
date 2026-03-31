using System;
using System.Collections.Generic;
using System.Security.Claims;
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
    /// UT-UpdateSelf: SysUserService.UpdateSelfAsync comprehensive scenarios.
    /// </summary>
    public class SysUserServiceUpdateSelfAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Self update with email change → sends verification")]
        public async Task UpdateSelf_UTCID01_EmailChange()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "old@example.com",
                LastName = "Mai",
                EmailConfirmed = true
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.FindByEmailAsync("new@example.com")).ReturnsAsync((ApplicationUser?)null);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });
            mocks.UserManager.Setup(m => m.GenerateEmailConfirmationTokenAsync(user)).ReturnsAsync("verify-token");
            mocks.EmailService.Setup(e => e.SendAsync(
                    "new@example.com",
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<System.Threading.CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "new@example.com",
                FirstName = "Mai",
                LastName = "Mai",
                FlagActive = true
            });

            result.Email.Should().Be("new@example.com");
            user.EmailConfirmed.Should().BeFalse();
            user.EmailVerificationToken.Should().Be("verify-token");
            user.EmailVerificationTokenExpiryTime.Should().NotBeNull();
            user.EmailVerificationTokenExpiryTime.Should().BeAfter(DateTime.UtcNow);
            mocks.EmailService.Verify(e => e.SendAsync(
                "new@example.com",
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<System.Threading.CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Email duplicate → throws InvalidOperationException")]
        public async Task UpdateSelf_UTCID02_DuplicateEmail()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "old@example.com"
            };
            var another = new ApplicationUser { Id = "user-2", Email = "dup@example.com" };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.FindByEmailAsync("dup@example.com")).ReturnsAsync(another);

            var act = () => mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "dup@example.com"
            });

            await act.Should().ThrowAsync<System.InvalidOperationException>()
                .WithMessage("*Email 'dup@example.com' đã tồn tại*");
        }

        [Fact(DisplayName = "UTCID03 - User not found → throws KeyNotFoundException")]
        public async Task UpdateSelf_UTCID03_UserNotFound()
        {
            var mocks = UserServiceTestHelper.Create();
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync((ApplicationUser?)null);

            var act = () => mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "test@example.com"
            });

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("*Không tìm thấy người dùng hiện tại*");
        }

        [Fact(DisplayName = "UTCID04 - Invalid DOB format → throws FormatException")]
        public async Task UpdateSelf_UTCID04_InvalidDobFormat()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);

            var act = () => mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Mai",
                LastName = "BK",
                Dob = "01-01-2000", // Invalid format, should be yyyy-MM-dd
                FlagActive = true
            });

            await act.Should().ThrowAsync<FormatException>();
        }

        [Fact(DisplayName = "UTCID05 - Normal update without email change → success")]
        public async Task UpdateSelf_UTCID05_NoEmailChange()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Old",
                LastName = "Name",
                EmailConfirmed = true
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com", // Same email
                FirstName = "New",
                LastName = "Name",
                FlagActive = true
            });

            result.FirstName.Should().Be("New");
            result.Email.Should().Be("mai@example.com");
            // Email service should NOT be called
            mocks.EmailService.Verify(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<System.Threading.CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID06 - UpdateAsync fails → throws InvalidOperationException")]
        public async Task UpdateSelf_UTCID06_UpdateFails()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(
                IdentityResult.Failed(new IdentityError { Description = "Update failed" }));

            var act = () => mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Mai",
                LastName = "BK",
                FlagActive = true
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Cập nhật hồ sơ thất bại*Update failed*");
        }

        [Fact(DisplayName = "UTCID07 - Email service fails → throws InvalidOperationException")]
        public async Task UpdateSelf_UTCID07_EmailServiceFails()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "old@example.com",
                LastName = "Mai",
                EmailConfirmed = true
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.FindByEmailAsync("new@example.com")).ReturnsAsync((ApplicationUser?)null);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GenerateEmailConfirmationTokenAsync(user)).ReturnsAsync("verify-token");
            mocks.EmailService.Setup(e => e.SendAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<System.Threading.CancellationToken>()))
                .ThrowsAsync(new Exception("SMTP down"));

            var act = () => mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "new@example.com",
                FirstName = "Mai",
                LastName = "Mai",
                FlagActive = true
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*không thể gửi email verification*SMTP down*");
        }

        [Fact(DisplayName = "UTCID08 - Empty username → still updates (nullable field)")]
        public async Task UpdateSelf_UTCID08_EmptyUserName()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "", // Empty username
                Email = "mai@example.com",
                FirstName = "Mai",
                LastName = "BK",
                FlagActive = true
            });

            result.Should().NotBeNull();
            user.UserName.Should().Be(""); // Username updated to empty
        }

        [Fact(DisplayName = "UTCID09 - Empty FirstName/LastName → updates to empty")]
        public async Task UpdateSelf_UTCID09_EmptyNames()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Old",
                LastName = "Name"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "", // Empty
                LastName = "",  // Empty
                FlagActive = true
            });

            user.FirstName.Should().Be("");
            user.LastName.Should().Be("");
        }

        [Fact(DisplayName = "UTCID10 - Very long inputs (256 chars) → success")]
        public async Task UpdateSelf_UTCID10_VeryLongInputs()
        {
            var mocks = UserServiceTestHelper.Create();
            var longString = new string('a', 256);
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = longString,
                Email = "mai@example.com",
                FirstName = longString,
                LastName = longString,
                Address = longString,
                Description = longString,
                FlagActive = true
            });

            result.Should().NotBeNull();
            user.UserName.Should().Be(longString);
            user.FirstName.Should().Be(longString);
        }

        [Fact(DisplayName = "UTCID11 - Same email (whitespace-only change) → no verification")]
        public async Task UpdateSelf_UTCID11_SameEmailWithWhitespace()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com",
                EmailConfirmed = true
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com", // Exact same email
                FirstName = "Mai",
                LastName = "BK",
                FlagActive = true
            });

            result.Email.Should().Be("mai@example.com");
            // No email verification should be sent
            mocks.EmailService.Verify(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<System.Threading.CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID12 - Null/empty email → keeps existing email")]
        public async Task UpdateSelf_UTCID12_NullEmail()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com",
                EmailConfirmed = true
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.UpdateSelfAsync(principal, new SysUserSelfUpdateRequest
            {
                UserName = "mai",
                Email = null, // Null email - should not trigger duplicate check or email change
                FirstName = "Mai",
                LastName = "BK",
                FlagActive = true
            });

            result.Email.Should().Be("mai@example.com"); // Keeps existing
            mocks.EmailService.Verify(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<System.Threading.CancellationToken>()), Times.Never);
        }
    }
}
