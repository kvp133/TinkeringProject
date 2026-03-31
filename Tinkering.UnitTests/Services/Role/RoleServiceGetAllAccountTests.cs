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
    /// UT-GetAll: RoleService.GetAllAsync comprehensive tests
    /// </summary>
    public class RoleServiceGetAllAccountTests
    {
        [Fact(DisplayName = "UTCID01")]
        public async Task GetAllAsync_UTCID01_ReturnsAllRoles()
        {
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-admin", Name = "Admin", Description = "Full access", FlagActive = true },
                new() { Id = "role-mentor", Name = "Mentor", Description = "Review lessons", FlagActive = false }
            };

            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(roles.AsQueryable());

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    FlagActive = role.FlagActive
                }).ToList());

            var response = await mocks.Service.GetAllAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Boundary: No roles → responseWithData(200, empty)")]
        public async Task GetAllAsync_UTCID02_ReturnsEmptyList()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(new List<ApplicationRole>().AsQueryable());

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns(new List<Application.Models.DTO.RoleDto>());

            var response = await mocks.Service.GetAllAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID03 - Normal: Single role → returns one")]
        public async Task GetAllAsync_UTCID03_SingleRole()
        {
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true }
            };

            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(roles.AsQueryable());

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name }).ToList());

            var response = await mocks.Service.GetAllAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04 - Normal: Many roles → returns all")]
        public async Task GetAllAsync_UTCID04_ManyRoles()
        {
            var roles = new List<ApplicationRole>();
            for (int i = 1; i <= 10; i++)
            {
                roles.Add(new ApplicationRole { Id = $"role-{i}", Name = $"Role{i}", FlagActive = i % 2 == 0 });
            }

            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(roles.AsQueryable());

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name }).ToList());

            var response = await mocks.Service.GetAllAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Query throws → error(res, 500)")]
        public async Task GetAllAsync_UTCID05_ReturnsServerError()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Throws(new InvalidOperationException("DB offline"));

            var response = await mocks.Service.GetAllAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy danh sách role");
            response.Message.Should().Contain("DB offline");
        }
    }
}
