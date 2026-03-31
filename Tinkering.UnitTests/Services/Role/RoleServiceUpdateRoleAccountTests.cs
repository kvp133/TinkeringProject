using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Role
{
    /// <summary>
    /// Matrix-aligned unit tests for RoleService.UpdateAsync.
    /// </summary>
    public class RoleServiceUpdateRoleAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal - Update keeps same name → responseWithData(200)")]
        public async Task UpdateAsync_UTCID01_Succeeds()
        {
            var mocks = RoleServiceTestHelper.Create();
            var existing = new ApplicationRole { Id = "role-1", Name = "Reviewer", Description = "old", FlagActive = true };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(existing);
            mocks.RoleManager.Setup(r => r.UpdateAsync(existing)).ReturnsAsync(IdentityResult.Success);

            var request = new UpdateRoleRequest { Id = "role-1", Name = "Reviewer", Description = "updated", FlagActive = false };

            var response = await mocks.Service.UpdateAsync(request);

            response.IsSuccess.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Role missing → notFound(res,404)")]
        public async Task UpdateAsync_UTCID02_ReturnsNotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("missing")).ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.UpdateAsync(new UpdateRoleRequest { Id = "missing", Name = "Any" });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Rename to existing role → error(res,409)")]
        public async Task UpdateAsync_UTCID03_ReturnsConflictWhenNameTaken()
        {
            var mocks = RoleServiceTestHelper.Create();
            var current = new ApplicationRole { Id = "role-1", Name = "Reviewer" };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(current);
            mocks.RoleManager.Setup(r => r.FindByNameAsync("Admin"))
                .ReturnsAsync(new ApplicationRole { Id = "role-2", Name = "Admin" });

            var response = await mocks.Service.UpdateAsync(new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "Admin",
                Description = "desc"
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(409);
            response.Message.Should().Contain("đã tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Identity update fail → error(res,400)")]
        public async Task UpdateAsync_UTCID04_ReturnsBadRequestOnManagerFailure()
        {
            var mocks = RoleServiceTestHelper.Create();
            var role = new ApplicationRole { Id = "role-1", Name = "Reviewer" };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(role);
            mocks.RoleManager.Setup(r => r.UpdateAsync(role))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Validation" }));

            var response = await mocks.Service.UpdateAsync(new UpdateRoleRequest { Id = "role-1", Name = "Reviewer" });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi cập nhật role");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Unexpected exception → error(res,500)")]
        public async Task UpdateAsync_UTCID05_ReturnsServerErrorOnException()
        {
            var mocks = RoleServiceTestHelper.Create();
            var role = new ApplicationRole { Id = "role-1", Name = "Reviewer" };
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1")).ReturnsAsync(role);
            mocks.RoleManager.Setup(r => r.UpdateAsync(role))
                .ThrowsAsync(new InvalidOperationException("db unavailable"));

            var response = await mocks.Service.UpdateAsync(new UpdateRoleRequest { Id = "role-1", Name = "Reviewer" });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi cập nhật role");
        }
    }
}

