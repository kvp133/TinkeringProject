using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Role
{
    /// <summary>
    /// UT-MapRolePermissions: RoleService.MapRolePermissionsAsync comprehensive tests
    /// </summary>
    public class RoleServiceMapRolePermissionsAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Replace permissions with valid codes → responseWithData(200, dto)")]
        public async Task MapRolePermissionsAsync_UTCID01_Succeeds()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Admin", FlagActive = true });

            var permissions = new Dictionary<string, Sys_Permission>
            {
                ["COURSE_VIEW"] = new() { PermissionCode = "COURSE_VIEW", PermissionName = "View course", FlagActive = true },
                ["COURSE_EDIT"] = new() { PermissionCode = "COURSE_EDIT", PermissionName = "Edit course", FlagActive = true }
            };

            mocks.PermissionRepo.Setup(r => r.GetByIdAsync(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((object id, CancellationToken _) =>
                {
                    var code = id.ToString() ?? string.Empty;
                    return permissions.ContainsKey(code) ? permissions[code] : null;
                });

            mocks.PermissionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Sys_Permission, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(permissions.Values.ToList());

            mocks.RolePermissionRepo.Setup(r => r.ReplaceRolePermissionsAsync("role-1", It.IsAny<List<string>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var request = new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW", "COURSE_EDIT", "COURSE_VIEW" }
            };

            var response = await mocks.Service.MapRolePermissionsAsync(request);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Role missing → notFound(res,404)")]
        public async Task MapRolePermissionsAsync_UTCID02_ReturnsNotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("missing"))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "missing",
                PermissionCodes = new List<string> { "COURSE_VIEW" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Không tìm thấy Role");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Role inactive → error(res,400)")]
        public async Task MapRolePermissionsAsync_UTCID03_ReturnsBadRequestWhenRoleInactive()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Disabled", FlagActive = false });

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("vô hiệu hóa");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Permission not found → error(res,404)")]
        public async Task MapRolePermissionsAsync_UTCID04_ReturnsNotFoundWhenPermissionMissing()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Admin", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.GetByIdAsync("COURSE_VIEW", It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sys_Permission?)null);

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Không tìm thấy Permission");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Permission inactive → error(res,400)")]
        public async Task MapRolePermissionsAsync_UTCID05_ReturnsBadRequestWhenPermissionInactive()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Admin", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.GetByIdAsync("COURSE_VIEW", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Sys_Permission { PermissionCode = "COURSE_VIEW", FlagActive = false });

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("đã bị vô hiệu hóa");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Repository throws → error(res,500)")]
        public async Task MapRolePermissionsAsync_UTCID06_ReturnsServerErrorWhenReplaceFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Admin", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.GetByIdAsync(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Sys_Permission { PermissionCode = "COURSE_VIEW", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Sys_Permission, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Sys_Permission> { new() { PermissionCode = "COURSE_VIEW", PermissionName = "View", FlagActive = true } });

            mocks.RolePermissionRepo.Setup(r => r.ReplaceRolePermissionsAsync(It.IsAny<string>(), It.IsAny<List<string>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("txn failed"));

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi gán permissions cho role");
            response.Message.Should().Contain("txn failed");
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Empty PermissionCodes → success with empty permissions")]
        public async Task MapRolePermissionsAsync_UTCID07_EmptyPermissionCodes()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Admin", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Sys_Permission, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Sys_Permission>());

            mocks.RolePermissionRepo.Setup(r => r.ReplaceRolePermissionsAsync("role-1", It.IsAny<List<string>>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string>()
            });

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data!.Permissions.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID08 - Abnormal: Multiple permissions with one invalid → error(res,404)")]
        public async Task MapRolePermissionsAsync_UTCID08_MultiplePermissionsOneInvalid()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ReturnsAsync(new ApplicationRole { Id = "role-1", Name = "Admin", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.GetByIdAsync("COURSE_VIEW", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Sys_Permission { PermissionCode = "COURSE_VIEW", FlagActive = true });

            mocks.PermissionRepo.Setup(r => r.GetByIdAsync("INVALID", It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sys_Permission?)null);

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW", "INVALID" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("INVALID");
        }

        [Fact(DisplayName = "UTCID09 - Exception: FindByIdAsync throws → error(res,500)")]
        public async Task MapRolePermissionsAsync_UTCID09_FindByIdThrows()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-1"))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.MapRolePermissionsAsync(new MapRolePermissionRequest
            {
                RoleId = "role-1",
                PermissionCodes = new List<string> { "COURSE_VIEW" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi gán permissions cho role");
            response.Message.Should().Contain("Database connection failed");
        }
    }
}
