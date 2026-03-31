using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-GetPagedUsers: validates SysUserService.GetPagedAsync per QA scenarios.
    /// </summary>
    public class SysUserServiceGetPagedAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Basic paging without filters → returns active users")]
        public async Task GetPaged_UTCID01_Success()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            db.Users.AddRange(new[]
            {
                new ApplicationUser { Id = "u1", Email = "alice@example.com", UserName = "alice", FirstName = "Alice", FlagActive = true },
                new ApplicationUser { Id = "u2", Email = "bob@example.com", UserName = "bob", FirstName = "Bob", FlagActive = true }
            });
            await db.SaveChangesAsync();

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Learner" });

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            });

            response.Data.Should().HaveCount(2);
            response.TotalCount.Should().Be(2);
            response.Data.Select(u => u.UserName).Should().Contain(new[] { "alice", "bob" });
        }

        [Fact(DisplayName = "UTCID02 - Filter by existing role → returns only matching users")]
        public async Task GetPaged_UTCID02_FilterByRole()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            var instructorRole = new ApplicationRole { Id = "role-instructor", Name = "Instructor", NormalizedName = "INSTRUCTOR" };
            db.Roles.Add(instructorRole);

            var instructor = new ApplicationUser { Id = "teacher", Email = "teach@example.com", UserName = "teacher", FirstName = "Mai", FlagActive = true };
            var learner = new ApplicationUser { Id = "learner", Email = "learn@example.com", UserName = "learner", FirstName = "Lan", FlagActive = true };
            db.Users.AddRange(instructor, learner);
            db.UserRoles.Add(new IdentityUserRole<string> { RoleId = instructorRole.Id, UserId = instructor.Id });
            await db.SaveChangesAsync();

            mocks.RoleManager.Setup(r => r.FindByNameAsync("Instructor")).ReturnsAsync(instructorRole);
            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync((ApplicationUser user) =>
                    user.Id == instructor.Id
                        ? new List<string> { "Instructor" }
                        : new List<string> { "Learner" });

            var response = await mocks.Service.GetPagedAsync(
                new PagedRequest
                {
                    PageNumber = 1,
                    PageSize = 10
                },
                new UserFilterRequest { RoleName = "Instructor" });

            response.Data.Should().HaveCount(1);
            response.TotalCount.Should().Be(1);
            response.Data.First().UserName.Should().Be("teacher");
            response.Data.First().Roles.Should().Contain("Instructor");
        }

        [Fact(DisplayName = "UTCID03 - Empty result (no users) → returns empty list")]
        public async Task GetPaged_UTCID03_EmptyResult()
        {
            var mocks = UserServiceTestHelper.Create();
            // No users in DB

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            });

            response.Data.Should().BeEmpty();
            response.TotalCount.Should().Be(0);
            response.PageNumber.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID04 - Page 2 pagination → returns correct page")]
        public async Task GetPaged_UTCID04_Page2()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            // Add 5 users
            for (int i = 1; i <= 5; i++)
            {
                db.Users.Add(new ApplicationUser
                {
                    Id = $"u{i}",
                    Email = $"user{i}@example.com",
                    UserName = $"user{i}",
                    FirstName = $"User{i}",
                    FlagActive = true
                });
            }
            await db.SaveChangesAsync();

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Learner" });

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 2,
                PageSize = 2 // 2 per page
            });

            response.Data.Should().HaveCount(2);
            response.TotalCount.Should().Be(5);
            response.PageNumber.Should().Be(2);
            response.TotalPages.Should().Be(3); // Ceiling(5/2)
        }

        [Fact(DisplayName = "UTCID05 - Search term filter → returns matching users")]
        public async Task GetPaged_UTCID05_SearchTerm()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            db.Users.AddRange(new[]
            {
                new ApplicationUser { Id = "u1", Email = "alice@example.com", UserName = "alice", FirstName = "Alice", FlagActive = true },
                new ApplicationUser { Id = "u2", Email = "bob@example.com", UserName = "bob", FirstName = "Bob", FlagActive = true },
                new ApplicationUser { Id = "u3", Email = "charlie@example.com", UserName = "charlie", FirstName = "Charlie", FlagActive = true }
            });
            await db.SaveChangesAsync();

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Learner" });

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "ali" // Should match "alice"
            });

            response.Data.Should().HaveCount(1);
            response.Data.First().UserName.Should().Be("alice");
        }

        [Fact(DisplayName = "UTCID06 - Filter by FlagActive=false → returns inactive only")]
        public async Task GetPaged_UTCID06_FilterInactive()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            db.Users.AddRange(new[]
            {
                new ApplicationUser { Id = "u1", Email = "active@example.com", UserName = "active", FlagActive = true },
                new ApplicationUser { Id = "u2", Email = "inactive@example.com", UserName = "inactive", FlagActive = false }
            });
            await db.SaveChangesAsync();

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Learner" });

            var response = await mocks.Service.GetPagedAsync(
                new PagedRequest { PageNumber = 1, PageSize = 10 },
                new UserFilterRequest { FlagActive = false });

            response.Data.Should().HaveCount(1);
            response.Data.First().UserName.Should().Be("inactive");
        }

        [Fact(DisplayName = "UTCID07 - Filter by EmailConfirmed → returns verified only")]
        public async Task GetPaged_UTCID07_FilterEmailConfirmed()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            db.Users.AddRange(new[]
            {
                new ApplicationUser { Id = "u1", Email = "verified@example.com", UserName = "verified", EmailConfirmed = true, FlagActive = true },
                new ApplicationUser { Id = "u2", Email = "unverified@example.com", UserName = "unverified", EmailConfirmed = false, FlagActive = true }
            });
            await db.SaveChangesAsync();

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Learner" });

            var response = await mocks.Service.GetPagedAsync(
                new PagedRequest { PageNumber = 1, PageSize = 10 },
                new UserFilterRequest { EmailConfirmed = true });

            response.Data.Should().HaveCount(1);
            response.Data.First().UserName.Should().Be("verified");
        }

        [Fact(DisplayName = "UTCID08 - Role not found filter → returns empty")]
        public async Task GetPaged_UTCID08_RoleNotFound()
        {
            var mocks = UserServiceTestHelper.Create();
            var db = mocks.Db;

            db.Users.Add(new ApplicationUser { Id = "u1", Email = "user@example.com", UserName = "user", FlagActive = true });
            await db.SaveChangesAsync();

            mocks.RoleManager.Setup(r => r.FindByNameAsync("NonExistentRole")).ReturnsAsync((ApplicationRole?)null);

            var response = await mocks.Service.GetPagedAsync(
                new PagedRequest
                {
                    PageNumber = 1,
                    PageSize = 10
                },
                new UserFilterRequest { RoleName = "NonExistentRole" });

            response.Data.Should().BeEmpty();
            response.TotalCount.Should().Be(0);
        }
    }
}
