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
    /// UT-GetActive: RoleService.GetActiveAsync comprehensive tests
    /// </summary>
    public class RoleServiceGetActiveAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Filter actives only → responseWithData(200, active roles)")]
        public async Task GetActiveAsync_UTCID01_ReturnsActiveRoles()
        {
            var allRoles = new List<ApplicationRole>
            {
                new() { Id = "r1", Name = "Admin", FlagActive = true },
                new() { Id = "r2", Name = "Mentor", FlagActive = false },
                new() { Id = "r3", Name = "Learner", FlagActive = true }
            };
            var activeRoles = allRoles.Where(r => r.FlagActive).ToList();

            var mocks = RoleServiceTestHelper.Create();
            var testAsyncEnumerable = new TestAsyncEnumerable<ApplicationRole>(allRoles);
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(testAsyncEnumerable);

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name, FlagActive = role.FlagActive }).ToList());

            var response = await mocks.Service.GetActiveAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue(because: $"Actual error: '{response.Message}' (StatusCode: {response.StatusCode})");
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Should().HaveCount(2);
            response.Data.All(d => d.FlagActive == true).Should().BeTrue();
            response.Message.Should().Be("Lấy danh sách role active thành công");
        }

        [Fact(DisplayName = "UTCID02 - Boundary: No active role → responseWithData(200, empty)")]
        public async Task GetActiveAsync_UTCID02_ReturnsEmptyListWhenNoneActive()
        {
            var roles = new List<ApplicationRole>
            {
                new() { Id = "r1", Name = "Disabled", FlagActive = false }
            };

            var mocks = RoleServiceTestHelper.Create();
            var testAsyncEnumerable = new TestAsyncEnumerable<ApplicationRole>(roles);
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(testAsyncEnumerable);

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Where(role => role.FlagActive).Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name, FlagActive = role.FlagActive }).ToList());

            var response = await mocks.Service.GetActiveAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue(because: $"Actual error: '{response.Message}' (StatusCode: {response.StatusCode})");
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: No roles at all → empty")]
        public async Task GetActiveAsync_UTCID03_NoRolesAtAll()
        {
            var mocks = RoleServiceTestHelper.Create();
            var emptyList = new List<ApplicationRole>();
            var testAsyncEnumerable = new TestAsyncEnumerable<ApplicationRole>(emptyList);
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(testAsyncEnumerable);

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name, FlagActive = role.FlagActive }).ToList());

            var response = await mocks.Service.GetActiveAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue(because: $"Actual error: '{response.Message}' (StatusCode: {response.StatusCode})");
            response.Data.Should().NotBeNull();
            response.Data!.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID04 - Normal: All roles active → returns all")]
        public async Task GetActiveAsync_UTCID04_AllRolesActive()
        {
            var roles = new List<ApplicationRole>
            {
                new() { Id = "r1", Name = "Admin", FlagActive = true },
                new() { Id = "r2", Name = "Moderator", FlagActive = true },
                new() { Id = "r3", Name = "Learner", FlagActive = true }
            };

            var mocks = RoleServiceTestHelper.Create();
            var testAsyncEnumerable = new TestAsyncEnumerable<ApplicationRole>(roles);
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Returns(testAsyncEnumerable);

            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name, FlagActive = role.FlagActive }).ToList());

            var response = await mocks.Service.GetActiveAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue(because: $"Actual error: '{response.Message}' (StatusCode: {response.StatusCode})");
            response.Data.Should().HaveCount(3);
            response.Data!.All(d => d.FlagActive == true).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Query throws → error(res,500)")]
        public async Task GetActiveAsync_UTCID05_ReturnsServerError()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.SetupGet(r => r.Roles)
                .Throws(new InvalidOperationException("timeout"));

            var response = await mocks.Service.GetActiveAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy danh sách role active");
            response.Message.Should().Contain("timeout");
        }
    }
}
