using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-GetUserById: SysUserService.GetByIdAsync comprehensive scenarios.
    /// </summary>
    public class SysUserServiceGetByIdAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Existing user → maps to response with roles")]
        public async Task GetById_UTCID01_Found()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            var user = new ApplicationUser
            {
                Id = "user-1",
                Email = "mai@example.com",
                UserName = "mai",
                FirstName = "Mai",
                LastName = "Nguyen",
                WardId = "100",
                ProvinceId = "01",
                FlagActive = true
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });

            var result = await mocks.Service.GetByIdAsync("user-1");

            result.Should().NotBeNull();
            result!.UserName.Should().Be("mai");
            result.Roles.Should().ContainSingle().Which.Should().Be("Learner");
        }

        [Fact(DisplayName = "UTCID02 - Missing user → null")]
        public async Task GetById_UTCID02_NotFound()
        {
            var mocks = UserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.FindByIdAsync("ghost")).ReturnsAsync((ApplicationUser?)null);

            var result = await mocks.Service.GetByIdAsync("ghost");

            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID03 - User with no roles → empty roles list")]
        public async Task GetById_UTCID03_NoRoles()
        {
            var mocks = UserServiceTestHelper.Create();
            var user = new ApplicationUser
            {
                Id = "user-1",
                Email = "norole@example.com",
                UserName = "norole"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string>()); // No roles

            var result = await mocks.Service.GetByIdAsync("user-1");

            result.Should().NotBeNull();
            result!.Roles.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID04 - Empty/null ID → returns null")]
        public async Task GetById_UTCID04_EmptyId()
        {
            var mocks = UserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.FindByIdAsync("")).ReturnsAsync((ApplicationUser?)null);

            var result = await mocks.Service.GetByIdAsync("");

            result.Should().BeNull();
        }
    }
}
