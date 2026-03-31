using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-GetCurrentUser: SysUserService.GetCurrentAsync comprehensive scenarios.
    /// </summary>
    public class SysUserServiceGetCurrentAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Current user found → returns response")]
        public async Task GetCurrent_UTCID01_Success()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser 
            { 
                Id = "user-1", 
                UserName = "mai",
                Email = "mai@example.com",
                FirstName = "Mai",
                LastName = "Nguyen",
                FlagActive = true
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.GetCurrentAsync(principal);

            result.UserName.Should().Be("mai");
            result.Email.Should().Be("mai@example.com");
            result.Roles.Should().ContainSingle("Learner");
        }

        [Fact(DisplayName = "UTCID02 - No user in claims → throws KeyNotFoundException")]
        public async Task GetCurrent_UTCID02_NotFound()
        {
            var mocks = UserServiceTestHelper.Create();
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync((ApplicationUser?)null);

            var act = () => mocks.Service.GetCurrentAsync(principal);

            await act.Should().ThrowAsync<System.Collections.Generic.KeyNotFoundException>()
                .WithMessage("*User không tồn tại*");
        }

        [Fact(DisplayName = "UTCID03 - User with multiple roles → returns all roles")]
        public async Task GetCurrent_UTCID03_MultipleRoles()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser 
            { 
                Id = "admin-1", 
                UserName = "admin",
                Email = "admin@example.com"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Admin", "Instructor", "Learner" });

            var result = await mocks.Service.GetCurrentAsync(principal);

            result.UserName.Should().Be("admin");
            result.Roles.Should().HaveCount(3);
            result.Roles.Should().Contain(new[] { "Admin", "Instructor", "Learner" });
        }

        [Fact(DisplayName = "UTCID04 - User with no roles → returns empty roles list")]
        public async Task GetCurrent_UTCID04_NoRoles()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser 
            { 
                Id = "norole-1", 
                UserName = "norole",
                Email = "norole@example.com"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string>()); // Empty roles

            var result = await mocks.Service.GetCurrentAsync(principal);

            result.UserName.Should().Be("norole");
            result.Roles.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID05 - User with location data → resolves ward and province")]
        public async Task GetCurrent_UTCID05_WithLocationData()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser 
            { 
                Id = "user-1", 
                UserName = "mai",
                Email = "mai@example.com",
                WardId = "100",
                ProvinceId = "01"
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.GetCurrentAsync(principal);

            result.UserName.Should().Be("mai");
            result.WardId.Should().Be("100");
            result.ProvinceId.Should().Be("01");
            // Note: Ward/Province names would be resolved by ResolveLocationNamesAsync
            // but not mocked in this test (would be null)
        }

        [Fact(DisplayName = "UTCID06 - Inactive user → still returns data")]
        public async Task GetCurrent_UTCID06_InactiveUser()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser 
            { 
                Id = "user-1", 
                UserName = "banned",
                Email = "banned@example.com",
                FlagActive = false // Inactive/banned user
            };
            var principal = new ClaimsPrincipal();

            mocks.UserManager.Setup(m => m.GetUserAsync(principal)).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.GetCurrentAsync(principal);

            result.UserName.Should().Be("banned");
            result.FlagActive.Should().BeFalse();
            // Method doesn't filter by FlagActive - returns user data regardless
        }
    }
}
