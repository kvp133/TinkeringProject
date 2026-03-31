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
    /// UT-Create: RoleService.CreateAsync comprehensive tests
    /// </summary>
    public class RoleServiceCreateAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Creates role successfully")]
        public async Task Create_UTCID01_Success()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = "New role description"
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description
                });

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Name.Should().Be(request.Name);
            response.Message.Should().Be("Tạo role thành công");
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Role name already exists → 409")]
        public async Task Create_UTCID02_RoleNameExists()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "ExistingRole",
                Description = "Description"
            };

            var existingRole = new ApplicationRole { Name = request.Name };
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync(existingRole);

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(409);
            response.Message.Should().Contain("đã tồn tại");
            mocks.RoleManager.Verify(m => m.CreateAsync(It.IsAny<ApplicationRole>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty name → validation error")]
        public async Task Create_UTCID03_BoundaryEmptyName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "",
                Description = "Description"
            };

            mocks.RoleManager.Setup(m => m.FindByNameAsync(""))
                .ReturnsAsync((ApplicationRole?)null);
            var errors = new List<IdentityError>
            {
                new() { Code = "InvalidRoleName", Description = "Role name cannot be empty" }
            };
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("empty");
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → 500")]
        public async Task Create_UTCID04_ExceptionDatabaseFailure()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = "Description"
            };

            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ThrowsAsync(new Exception("Database error"));

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi tạo role");
            response.Message.Should().Contain("Database error");
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Null name → validation error")]
        public async Task Create_UTCID05_NullName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = null!,
                Description = "Description"
            };

            mocks.RoleManager.Setup(m => m.FindByNameAsync(null!))
                .ReturnsAsync((ApplicationRole?)null);
            var errors = new List<IdentityError>
            {
                new() { Code = "InvalidRoleName", Description = "Role name is required" }
            };
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very long name (256 chars) → success")]
        public async Task Create_UTCID06_VeryLongName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var longName = new string('a', 256);
            var request = new CreateRoleRequest
            {
                Name = longName,
                Description = "Description"
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByNameAsync(longName))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name });

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Very long description → success")]
        public async Task Create_UTCID07_VeryLongDescription()
        {
            var mocks = RoleServiceTestHelper.Create();
            var longDesc = new string('b', 1000);
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = longDesc
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name, Description = r.Description });

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data!.Description.Should().Be(longDesc);
        }

        [Fact(DisplayName = "UTCID08 - Boundary: Null description → success")]
        public async Task Create_UTCID08_NullDescription()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = null
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name });

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID09 - Boundary: Empty description → success")]
        public async Task Create_UTCID09_EmptyDescription()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = ""
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name });

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID10 - Abnormal: CreateAsync fails with multiple errors → 400")]
        public async Task Create_UTCID10_CreateAsyncMultipleErrors()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = "Description"
            };

            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            var errors = new List<IdentityError>
            {
                new() { Code = "Error1", Description = "Invalid name format" },
                new() { Code = "Error2", Description = "Name contains invalid characters" }
            };
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi tạo role");
            response.Message.Should().Contain("Invalid name format");
        }

        [Fact(DisplayName = "UTCID11 - Boundary: Special characters in name → success")]
        public async Task Create_UTCID11_SpecialCharactersInName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "Role-123_Test",
                Description = "Description"
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns("admin");
            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns((ApplicationRole r) => new RoleDto { Name = r.Name });

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data!.Name.Should().Be("Role-123_Test");
        }

        [Fact(DisplayName = "UTCID12 - Exception: FindByNameAsync throws → 500")]
        public async Task Create_UTCID12_FindByNameThrows()
        {
            var mocks = RoleServiceTestHelper.Create();
            var request = new CreateRoleRequest
            {
                Name = "NewRole",
                Description = "Description"
            };

            mocks.RoleManager.Setup(m => m.FindByNameAsync(request.Name))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.CreateAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi tạo role");
            response.Message.Should().Contain("Database connection failed");
        }
    }
}
