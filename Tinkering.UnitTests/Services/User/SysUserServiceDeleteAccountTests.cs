using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-DeleteUser: SysUserService.DeleteAsync comprehensive scenarios.
    /// </summary>
    public class SysUserServiceDeleteAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Delete succeeds")]
        public async Task DeleteUser_UTCID01_Success()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.DeleteAsync(user)).ReturnsAsync(IdentityResult.Success);

            await mocks.Service.DeleteAsync("user-1");

            mocks.UserManager.Verify(m => m.DeleteAsync(user), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - DeleteAsync fails → throws InvalidOperationException")]
        public async Task DeleteUser_UTCID02_DeleteFails()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.DeleteAsync(user))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "cơ sở dữ liệu bị lỗi" }));

            var act = () => mocks.Service.DeleteAsync("user-1");

            await act.Should().ThrowAsync<System.InvalidOperationException>()
                .WithMessage("Xóa người dùng thất bại: cơ sở dữ liệu bị lỗi");
        }

        [Fact(DisplayName = "UTCID03 - User not found → throws KeyNotFoundException")]
        public async Task DeleteUser_UTCID03_UserNotFound()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.FindByIdAsync("ghost")).ReturnsAsync((ApplicationUser?)null);

            var act = () => mocks.Service.DeleteAsync("ghost");

            await act.Should().ThrowAsync<KeyNotFoundException>()
                .WithMessage("Không tìm thấy người dùng ghost");
        }

        [Fact(DisplayName = "UTCID04 - Delete user with roles → success")]
        public async Task DeleteUser_UTCID04_WithRoles()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser { Id = "user-1" };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Instructor", "Admin" });
            mocks.UserManager.Setup(m => m.DeleteAsync(user)).ReturnsAsync(IdentityResult.Success);

            await mocks.Service.DeleteAsync("user-1");

            mocks.UserManager.Verify(m => m.DeleteAsync(user), Times.Once);
        }
    }
}
