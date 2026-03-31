using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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
    /// UT-Update: RoleService.UpdateAsync comprehensive tests
    /// </summary>
    public class RoleServiceUpdateAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Updates role successfully")]
        public async Task Update_UTCID01_Success()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole",
                Description = "Updated description",
                FlagActive = true
            };

            var role = new ApplicationRole
            {
                Id = request.Id,
                Name = "OldName",
                Description = "Old description"
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    FlagActive = r.FlagActive
                });

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Name.Should().Be("UpdatedRole");
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Role not found → 404")]
        public async Task Update_UTCID02_NotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "non-existent",
                Name = "UpdatedRole"
            };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Không tìm thấy Role");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: New name already exists → 409")]
        public async Task Update_UTCID03_NameAlreadyExists()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "ExistingRole"
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            var existingRole = new ApplicationRole { Id = "role-2", Name = request.Name };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync(existingRole);

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(409);
            response.Message.Should().Contain("đã tồn tại");
            mocks.RoleManager.Verify(m => m.UpdateAsync(It.IsAny<ApplicationRole>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → 500")]
        public async Task Update_UTCID04_ExceptionDatabaseFailure()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole"
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ThrowsAsync(new Exception("Database error"));

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi cập nhật role");
        }

        [Fact(DisplayName = "UTCID05 - Normal: Name unchanged (same name) → success")]
        public async Task Update_UTCID05_NameUnchanged()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "SameName",
                Description = "New description",
                FlagActive = false
            };

            var role = new ApplicationRole { Id = request.Id, Name = "SameName" };
            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Id = r.Id, Name = r.Name });

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            // FindByNameAsync should not be called when name unchanged
            mocks.RoleManager.Verify(m => m.FindByNameAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Empty name → validation error")]
        public async Task Update_UTCID06_EmptyName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "",
                Description = "Description"
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(""))
                .ReturnsAsync((ApplicationRole?)null);
            var errors = new List<IdentityError>
            {
                new() { Code = "InvalidRoleName", Description = "Role name cannot be empty" }
            };
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi cập nhật role");
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Very long name (256 chars) → success")]
        public async Task Update_UTCID07_VeryLongName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var longName = new string('a', 256);
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = longName,
                Description = "Description"
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(longName))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name });

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data!.Name.Should().Be(longName);
        }

        [Fact(DisplayName = "UTCID08 - Boundary: Very long description → success")]
        public async Task Update_UTCID08_VeryLongDescription()
        {
            var mocks = RoleServiceTestHelper.Create();
            var longDesc = new string('b', 1000);
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole",
                Description = longDesc
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Description = r.Description });

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data!.Description.Should().Be(longDesc);
        }

        [Fact(DisplayName = "UTCID09 - Normal: FlagActive change → success")]
        public async Task Update_UTCID09_FlagActiveChange()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole",
                FlagActive = false
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName", FlagActive = true };
            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { FlagActive = r.FlagActive });

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data!.FlagActive.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID10 - Abnormal: UpdateAsync fails → 400")]
        public async Task Update_UTCID10_UpdateAsyncFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole"
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            var errors = new List<IdentityError>
            {
                new() { Code = "Error1", Description = "Invalid role name format" }
            };
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi cập nhật role");
        }

        [Fact(DisplayName = "UTCID11 - Boundary: Null description → success")]
        public async Task Update_UTCID11_NullDescription()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole",
                Description = null
            };

            var role = new ApplicationRole { Id = request.Id, Name = "OldName" };
            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ReturnsAsync(role);
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.UpdateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name });

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID12 - Exception: FindByIdAsync throws → 500")]
        public async Task Update_UTCID12_FindByIdThrows()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new UpdateRoleRequest
            {
                Id = "role-1",
                Name = "UpdatedRole"
            };

            mocks.RoleManager.Setup(m => m.FindByIdAsync(request.Id))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi cập nhật role");
        }
    }
}
