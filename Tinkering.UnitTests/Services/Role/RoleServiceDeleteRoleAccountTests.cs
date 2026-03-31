using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Role
{
    /// <summary>
    /// Matrix-aligned unit tests for RoleService.DeleteAsync.
    /// </summary>
    public class RoleServiceDeleteRoleAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal - Soft delete existing role → success(res,200)")]
        public async Task DeleteAsync_UTCID01_SoftDeletesRole()
        {
            var mocks = RoleServiceTestHelper.Create();
            var role = new ApplicationRole { Id = "role-1", Name = "Mentor", FlagActive = true };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(role);
            mocks.RoleManager.Setup(r => r.UpdateAsync(role)).ReturnsAsync(IdentityResult.Success);

            var response = await mocks.Service.DeleteAsync("role-1");

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            role.FlagActive.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Role missing → notFound(res,404)")]
        public async Task DeleteAsync_UTCID02_ReturnsNotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("not-found")).ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.DeleteAsync("not-found");

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Identity update failure → error(res,400)")]
        public async Task DeleteAsync_UTCID03_ReturnsBadRequestWhenUpdateFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            var role = new ApplicationRole { Id = "role-1", Name = "Mentor", FlagActive = true };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(role);
            mocks.RoleManager.Setup(r => r.UpdateAsync(role))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "DB" }));

            var response = await mocks.Service.DeleteAsync("role-1");

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi xóa role");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Unexpected exception → error(res,500)")]
        public async Task DeleteAsync_UTCID04_ReturnsServerErrorOnException()
        {
            var mocks = RoleServiceTestHelper.Create();
            var role = new ApplicationRole { Id = "role-1", Name = "Mentor" };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(role);
            mocks.RoleManager.Setup(r => r.UpdateAsync(role))
                .ThrowsAsync(new InvalidOperationException("db offline"));

            var response = await mocks.Service.DeleteAsync("role-1");

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi xóa role");
        }
    }
}

