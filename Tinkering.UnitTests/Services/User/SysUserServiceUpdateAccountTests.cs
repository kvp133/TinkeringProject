using System;
using System.Collections.Generic;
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
    /// UT-UpdateUser: SysUserService.UpdateAsync comprehensive matrix tests.
    /// </summary>
    public class SysUserServiceUpdateAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Update profile + role change → success")]
        public async Task UpdateUser_UTCID01_SuccessWithRoleChange()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "old-name",
                Email = "old@example.com",
                EmailConfirmed = true,
                FlagActive = true
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.FindByNameAsync("new-name")).ReturnsAsync((ApplicationUser?)null);
            mocks.UserManager.Setup(m => m.FindByEmailAsync("old@example.com")).ReturnsAsync((ApplicationUser?)null);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.SetupSequence(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" })
                .ReturnsAsync(new List<string> { "Instructor" });
            mocks.UserManager.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.AddToRoleAsync(user, "Instructor"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.RoleManager.Setup(r => r.RoleExistsAsync("Instructor")).ReturnsAsync(true);

            var request = new SysUserUpdateRequest
            {
                UserName = "new-name",
                Email = "old@example.com",
                FirstName = "Mai",
                FlagActive = true,
                Role = "Instructor"
            };

            var result = await mocks.Service.UpdateAsync("user-1", request);

            result.UserName.Should().Be("new-name");
            result.Roles.Should().ContainSingle("Instructor");
            mocks.UserManager.Verify(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()), Times.Once);
            mocks.UserManager.Verify(m => m.AddToRoleAsync(user, "Instructor"), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Username already taken → throws InvalidOperationException")]
        public async Task UpdateUser_UTCID02_DuplicateUserName()
        {
            var mocks = UserServiceTestHelper.Create();
            var existing = new ApplicationUser { Id = "user-1", UserName = "current", Email = "current@example.com" };
            var conflict = new ApplicationUser { Id = "user-2", UserName = "dup" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(existing);
            mocks.UserManager.Setup(m => m.FindByNameAsync("dup")).ReturnsAsync(conflict);

            var request = new SysUserUpdateRequest
            {
                UserName = "dup",
                Email = "current@example.com"
            };

            var act = () => mocks.Service.UpdateAsync("user-1", request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Username 'dup' đã tồn tại*");
        }

        [Fact(DisplayName = "UTCID03 - Email already taken → throws InvalidOperationException")]
        public async Task UpdateUser_UTCID03_DuplicateEmail()
        {
            var mocks = UserServiceTestHelper.Create();
            var existing = new ApplicationUser { Id = "user-1", UserName = "current", Email = "current@example.com" };
            var conflict = new ApplicationUser { Id = "user-2", Email = "dup@example.com" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(existing);
            mocks.UserManager.Setup(m => m.FindByEmailAsync("dup@example.com")).ReturnsAsync(conflict);

            var request = new SysUserUpdateRequest
            {
                UserName = "current",
                Email = "dup@example.com"
            };

            var act = () => mocks.Service.UpdateAsync("user-1", request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Email 'dup@example.com' đã tồn tại*");
        }

        [Fact(DisplayName = "UTCID04 - User not found → throws KeyNotFoundException")]
        public async Task UpdateUser_UTCID04_UserNotFound()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.FindByIdAsync("ghost")).ReturnsAsync((ApplicationUser?)null);

            var act = () => mocks.Service.UpdateAsync("ghost", new SysUserUpdateRequest
            {
                UserName = "test",
                Email = "test@example.com"
            });

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Không tìm thấy người dùng ghost");
        }

        [Fact(DisplayName = "UTCID05 - UpdateAsync fails → throws InvalidOperationException")]
        public async Task UpdateUser_UTCID05_UpdateFails()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1", UserName = "mai", Email = "mai@example.com" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Cập nhật cơ sở dữ liệu thất bại" }));

            var act = () => mocks.Service.UpdateAsync("user-1", new SysUserUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Mai Updated"
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Cập nhật người dùng thất bại: Cập nhật cơ sở dữ liệu thất bại");
        }

        [Fact(DisplayName = "UTCID06 - Role change fails → throws InvalidOperationException")]
        public async Task UpdateUser_UTCID06_RoleChangeFails()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1", UserName = "mai", Email = "mai@example.com" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });
            mocks.UserManager.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.AddToRoleAsync(user, "Instructor"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Phân công vai trò thất bại" }));
            mocks.RoleManager.Setup(r => r.RoleExistsAsync("Instructor")).ReturnsAsync(true);

            var act = () => mocks.Service.UpdateAsync("user-1", new SysUserUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                Role = "Instructor"
            });

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Gán vai trò thất bại: Phân công vai trò thất bại");
        }

        [Fact(DisplayName = "UTCID07 - Update without role change → success")]
        public async Task UpdateUser_UTCID07_NoRoleChange()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Old"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });

            var request = new SysUserUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "New",
                Role = null // No role change
            };

            var result = await mocks.Service.UpdateAsync("user-1", request);

            result.FirstName.Should().Be("New");
            mocks.UserManager.Verify(m => m.RemoveFromRolesAsync(It.IsAny<ApplicationUser>(), It.IsAny<IEnumerable<string>>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID08 - Invalid DOB format → throws FormatException")]
        public async Task UpdateUser_UTCID08_InvalidDobFormat()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1", UserName = "mai", Email = "mai@example.com" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);

            var act = () => mocks.Service.UpdateAsync("user-1", new SysUserUpdateRequest
            {
                UserName = "mai",
                Email = "mai@example.com",
                Dob = "01-01-2000" // Invalid format
            });

            await act.Should().ThrowAsync<FormatException>();
        }
    }
}
