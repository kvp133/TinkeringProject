using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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
    /// UT-Delete: RoleService.DeleteAsync comprehensive tests
    /// </summary>
    public class RoleServiceDeleteAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Soft deletes role successfully")]
        public async Task Delete_UTCID01_Success()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole
            {
                Id = roleId,
                Name = "TestRole",
                FlagActive = true
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);

            var response = await mocks.Service.DeleteAsync(roleId, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            role.FlagActive.Should().BeFalse();
            mocks.RoleManager.Verify(m => m.UpdateAsync(It.IsAny<ApplicationRole>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Role not found → 404")]
        public async Task Delete_UTCID02_NotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync("non-existent"))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.DeleteAsync("non-existent", CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Không tìm thấy Role");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty ID → 404")]
        public async Task Delete_UTCID03_BoundaryEmptyId()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync(""))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.DeleteAsync("", CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: UpdateAsync fails → 400")]
        public async Task Delete_UTCID04_ExceptionUpdateFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole { Id = roleId, FlagActive = true };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            var errors = new List<IdentityError>
            {
                new() { Code = "UpdateFailed", Description = "Update operation failed" }
            };
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            var response = await mocks.Service.DeleteAsync(roleId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("failed");
        }

        [Fact(DisplayName = "UTCID05 - Exception: Database failure → 500")]
        public async Task Delete_UTCID05_ExceptionDatabaseFailure()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole { Id = roleId };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ThrowsAsync(new Exception("Database error"));

            var response = await mocks.Service.DeleteAsync(roleId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi xóa role");
            response.Message.Should().Contain("Database error");
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Null ID → 404")]
        public async Task Delete_UTCID06_NullId()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync(null!))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.DeleteAsync(null!, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Normal: Already deleted role → success")]
        public async Task Delete_UTCID07_AlreadyDeleted()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole
            {
                Id = roleId,
                Name = "TestRole",
                FlagActive = false // Already deleted
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);

            var response = await mocks.Service.DeleteAsync(roleId, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            role.FlagActive.Should().BeFalse(); // Still false
        }

        [Fact(DisplayName = "UTCID08 - Exception: FindByIdAsync throws → 500")]
        public async Task Delete_UTCID08_FindByIdThrows()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.DeleteAsync(roleId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi xóa role");
            response.Message.Should().Contain("Database connection failed");
        }
    }
}
