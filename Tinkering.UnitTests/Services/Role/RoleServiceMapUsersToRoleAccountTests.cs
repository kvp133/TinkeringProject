using System;
using System.Collections.Generic;
using System.Linq;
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
    /// UT-MapUsersToRole: RoleService.MapUsersToRoleAsync comprehensive tests
    /// </summary>
    public class RoleServiceMapUsersToRoleAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: All users valid → success(res,200, count message)")]
        public async Task MapUsersToRoleAsync_UTCID01_AssignsRoleSuccessfully()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            var users = new List<ApplicationUser>
            {
                new() { Id = "u1", Email = "u1@qa.io", FlagActive = true },
                new() { Id = "u2", Email = "u2@qa.io", FlagActive = true }
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((string id) => users.SingleOrDefault(u => u.Id == id));

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "OldRole" });

            mocks.UserManager.Setup(m => m.RemoveFromRolesAsync(It.IsAny<ApplicationUser>(), It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync(IdentityResult.Success);

            mocks.UserManager.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Mentor"))
                .ReturnsAsync(IdentityResult.Success);

            var request = new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1", "u2" }
            };

            var response = await mocks.Service.MapUsersToRoleAsync(request);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Message.Should().Contain("2 user(s)");
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Role missing → notFound(res,404)")]
        public async Task MapUsersToRoleAsync_UTCID02_ReturnsRoleNotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-missing"))
                .ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-missing",
                UserIds = new List<string> { "u1" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Role inactive → error(res,400)")]
        public async Task MapUsersToRoleAsync_UTCID03_ReturnsBadRequestWhenRoleInactive()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = false });

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("vô hiệu hóa");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Missing user id → error(res,404,list ids)")]
        public async Task MapUsersToRoleAsync_UTCID04_ReturnsMissingUsers()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            mocks.UserManager.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "ghost" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("ghost");
        }

        [Fact(DisplayName = "UTCID05 - Boundary: All provided users inactive → error(res,400,no valid user)")]
        public async Task MapUsersToRoleAsync_UTCID05_ReturnsErrorWhenNoActiveUsers()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            mocks.UserManager.Setup(m => m.FindByIdAsync("u1"))
                .ReturnsAsync(new ApplicationUser { Id = "u1", Email = "u1@qa.io", FlagActive = false });

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Không có user nào hợp lệ");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Remove old roles fails → error(res,400)")]
        public async Task MapUsersToRoleAsync_UTCID06_ReturnsErrorWhenRemoveFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            var user = new ApplicationUser { Id = "u1", Email = "u1@qa.io", FlagActive = true };
            mocks.UserManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "OldRole" });
            mocks.UserManager.Setup(m => m.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "remove fail" }));

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi bỏ role cũ");
        }

        [Fact(DisplayName = "UTCID07 - Abnormal: Add new role fails → error(res,400)")]
        public async Task MapUsersToRoleAsync_UTCID07_ReturnsErrorWhenAddRoleFails()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            var user = new ApplicationUser { Id = "u1", Email = "u1@qa.io", FlagActive = true };
            mocks.UserManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string>());
            mocks.UserManager.Setup(m => m.AddToRoleAsync(user, "Mentor"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "add fail" }));

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Lỗi gán role");
        }

        [Fact(DisplayName = "UTCID08 - Boundary: Empty UserIds list → error(res,400)")]
        public async Task MapUsersToRoleAsync_UTCID08_EmptyUserIds()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string>()
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Không có user nào hợp lệ");
        }

        [Fact(DisplayName = "UTCID09 - Boundary: Duplicate UserIds → distinct")]
        public async Task MapUsersToRoleAsync_UTCID09_DuplicateUserIds()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ReturnsAsync(new ApplicationRole { Id = "role-mentor", Name = "Mentor", FlagActive = true });

            var user = new ApplicationUser { Id = "u1", Email = "u1@qa.io", FlagActive = true };
            mocks.UserManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string>());
            mocks.UserManager.Setup(m => m.AddToRoleAsync(user, "Mentor"))
                .ReturnsAsync(IdentityResult.Success);

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1", "u1", "u1" } // Duplicates
            });

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Message.Should().Contain("1 user(s)"); // Should be distinct
        }

        [Fact(DisplayName = "UTCID10 - Exception: FindByIdAsync throws → error(res,500)")]
        public async Task MapUsersToRoleAsync_UTCID10_FindByIdThrows()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(r => r.FindByIdAsync("role-mentor"))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.MapUsersToRoleAsync(new MapUsersToRoleRequest
            {
                RoleId = "role-mentor",
                UserIds = new List<string> { "u1" }
            });

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi gán users cho role");
            response.Message.Should().Contain("Database connection failed");
        }
    }
}
