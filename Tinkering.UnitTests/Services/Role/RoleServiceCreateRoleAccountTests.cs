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
    /// Matrix-aligned unit tests for RoleService.CreateAsync.
    /// </summary>
    public class RoleServiceCreateRoleAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal - Unique role name → responseWithData(200, created dto)")]
        public async Task CreateAsync_UTCID01_CreatesRoleSuccessfully()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByNameAsync("Admin")).ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(r => r.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            
            // Setup mapper to map ApplicationRole to RoleDto
            mocks.Mapper.Setup(m => m.Map<RoleDto>(It.IsAny<ApplicationRole>()))
                .Returns<ApplicationRole>(role => new RoleDto
                {
                    Id = role.Id ?? string.Empty,
                    Name = role.Name ?? string.Empty,
                    Description = role.Description,
                    CreateBy = role.CreateBy ?? string.Empty,
                    CreateDTime = role.CreateDTime,
                    FlagActive = role.FlagActive
                });
            
            // Setup CurrentUser for CreateBy
            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("test-user");

            var request = new CreateRoleRequest { Name = "Admin", Description = "Full control" };

            var response = await mocks.Service.CreateAsync(request);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data!.Name.Should().Be("Admin");
            mocks.RoleManager.Verify(r => r.CreateAsync(It.IsAny<ApplicationRole>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Duplicate role name → error(res,409)")]
        public async Task CreateAsync_UTCID02_ReturnsConflictIfNameExists()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByNameAsync("Admin"))
                .ReturnsAsync(new ApplicationRole { Id = "existing", Name = "Admin" });

            var response = await mocks.Service.CreateAsync(new CreateRoleRequest { Name = "Admin" });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(409);
            response.Message.Should().Contain("đã tồn tại");
            mocks.RoleManager.Verify(r => r.CreateAsync(It.IsAny<ApplicationRole>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Identity create fails → error(res,400)")]
        public async Task CreateAsync_UTCID03_ReturnsBadRequestWhenManagerFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByNameAsync("Reviewer")).ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(r => r.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Invalid data" }));

            var response = await mocks.Service.CreateAsync(new CreateRoleRequest { Name = "Reviewer" });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi tạo role");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Unexpected exception → error(res,500)")]
        public async Task CreateAsync_UTCID04_ReturnsServerErrorOnException()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByNameAsync("Auditor")).ReturnsAsync((ApplicationRole?)null);
            mocks.RoleManager.Setup(r => r.CreateAsync(It.IsAny<ApplicationRole>()))
                .ThrowsAsync(new InvalidOperationException("db unavailable"));

            var response = await mocks.Service.CreateAsync(new CreateRoleRequest { Name = "Auditor" });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi tạo role");
        }
    }
}

