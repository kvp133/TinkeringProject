using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Role
{
    /// <summary>
    /// UT-GetById: RoleService.GetByIdAsync comprehensive tests
    /// </summary>
    public class RoleServiceGetByIdAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns role by ID")]
        public async Task GetById_UTCID01_Success()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole
            {
                Id = roleId,
                Name = "Admin",
                Description = "Administrator role"
            };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.Mapper.Setup(m => m.Map<Application.Models.DTO.RoleDto>(role))
                .Returns(new Application.Models.DTO.RoleDto
                {
                    Id = roleId,
                    Name = "Admin"
                });

            var response = await mocks.Service.GetByIdAsync(roleId, false, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Id.Should().Be(roleId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Role not found → 404")]
        public async Task GetById_UTCID02_NotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync("non-existent"))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.GetByIdAsync("non-existent", false, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Không tìm thấy Role");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty ID → 404")]
        public async Task GetById_UTCID03_BoundaryEmptyId()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync(""))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.GetByIdAsync("", false, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → 500")]
        public async Task GetById_UTCID04_ExceptionDatabaseFailure()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync("role-1"))
                .ThrowsAsync(new Exception("Lỗi cơ sở dữ liệu"));

            var response = await mocks.Service.GetByIdAsync("role-1", false, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID05 - Normal: Include permissions → success")]
        public async Task GetById_UTCID05_IncludePermissions()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole
            {
                Id = roleId,
                Name = "Admin"
            };

            var rolePermissions = new List<Domain.Models.Sys_RolePermission>
            {
                new() { RoleId = roleId, PermissionCode = "PERM001" },
                new() { RoleId = roleId, PermissionCode = "PERM002" }
            };

            var permissions = new List<Domain.Models.Sys_Permission>
            {
                new() { PermissionCode = "PERM001", PermissionName = "Permission 1", FlagActive = true },
                new() { PermissionCode = "PERM002", PermissionName = "Permission 2", FlagActive = true }
            };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.RolePermissionRepo.Setup(r => r.GetByRoleIdAsync(roleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(rolePermissions);
            mocks.PermissionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Domain.Models.Sys_Permission, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(permissions);
            mocks.Mapper.Setup(m => m.Map<Application.Models.DTO.RoleDto>(role))
                .Returns(new Application.Models.DTO.RoleDto { Id = roleId, Name = "Admin" });
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.PermissionDto>>(permissions))
                .Returns(permissions.Select(p => new Application.Models.DTO.PermissionDto { PermissionCode = p.PermissionCode }).ToList());

            var response = await mocks.Service.GetByIdAsync(roleId, true, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            mocks.RolePermissionRepo.Verify(r => r.GetByRoleIdAsync(roleId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Null ID → 404")]
        public async Task GetById_UTCID06_NullId()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.FindByIdAsync(null!))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.GetByIdAsync(null!, false, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Normal: Include permissions but no permissions → empty list")]
        public async Task GetById_UTCID07_IncludePermissionsEmpty()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole
            {
                Id = roleId,
                Name = "Admin"
            };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.RolePermissionRepo.Setup(r => r.GetByRoleIdAsync(roleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Domain.Models.Sys_RolePermission>());
            mocks.Mapper.Setup(m => m.Map<Application.Models.DTO.RoleDto>(role))
                .Returns(new Application.Models.DTO.RoleDto { Id = roleId, Name = "Admin" });

            var response = await mocks.Service.GetByIdAsync(roleId, true, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            // Permissions should be empty or null
        }

        [Fact(DisplayName = "UTCID08 - Exception: RolePermissionRepo throws → 500")]
        public async Task GetById_UTCID08_RolePermissionRepoThrows()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roleId = "role-1";
            var role = new ApplicationRole
            {
                Id = roleId,
                Name = "Admin"
            };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(roleId))
                .ReturnsAsync(role);
            mocks.RolePermissionRepo.Setup(r => r.GetByRoleIdAsync(roleId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Lỗi repo quyền"));
            mocks.Mapper.Setup(m => m.Map<Application.Models.DTO.RoleDto>(role))
                .Returns(new Application.Models.DTO.RoleDto { Id = roleId });

            var response = await mocks.Service.GetByIdAsync(roleId, true, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy chi tiết role: Lỗi repo quyền");
        }
    }
}
