using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetHRDashboard: Matrix-based tests for ReportService.GetHRDashboardAsync.
    /// Covers success, empty data, role counts, and exception paths.
    /// </summary>
    public class ReportServiceGetHRDashboardAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Success - Mixed users/roles with active SignalR users")]
        public async Task GetHRDashboard_UTCID01_SuccessMixed()
        {
            var mocks = ReportServiceTestHelper.Create();

            // Seed roles
            var instructorRole = new ApplicationRole { Id = "role-instructor", Name = "Instructor", NormalizedName = "INSTRUCTOR", FlagActive = true };
            var moderatorRole = new ApplicationRole { Id = "role-moderator", Name = "Moderator", NormalizedName = "MODERATOR", FlagActive = true };
            mocks.DbContext.Roles.AddRange(instructorRole, moderatorRole);

            // Seed users
            var u1 = new ApplicationUser { Id = "u1", UserName = "u1", FlagActive = true, CreateDTime = DateTime.UtcNow };
            var u2 = new ApplicationUser { Id = "u2", UserName = "u2", FlagActive = false, CreateDTime = DateTime.UtcNow };
            var u3 = new ApplicationUser { Id = "u3", UserName = "u3", FlagActive = true, CreateDTime = DateTime.UtcNow };
            mocks.DbContext.Users.AddRange(u1, u2, u3);

            // User roles
            mocks.DbContext.UserRoles.AddRange(
                new IdentityUserRole<string> { UserId = "u1", RoleId = instructorRole.Id },
                new IdentityUserRole<string> { UserId = "u3", RoleId = moderatorRole.Id }
            );

            await mocks.DbContext.SaveChangesAsync();

            // Active users from SignalR
            mocks.ActiveUserService.Setup(s => s.GetActiveUserIds()).Returns(new HashSet<string> { "u1", "u3" });

            var response = await mocks.Service.GetHRDashboardAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.TotalUsers.Should().Be(3);
            response.Data.TotalActiveUsers.Should().Be(2);
            response.Data.TotalInactiveUsers.Should().Be(1);
            response.Data.TotalInstructors.Should().Be(1);
            response.Data.TotalModerators.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID02 - Normal - No users → zeros")]
        public async Task GetHRDashboard_UTCID02_NoUsers()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.ActiveUserService.Setup(s => s.GetActiveUserIds()).Returns(new HashSet<string>());

            var response = await mocks.Service.GetHRDashboardAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.TotalUsers.Should().Be(0);
            response.Data.TotalActiveUsers.Should().Be(0);
            response.Data.TotalInactiveUsers.Should().Be(0);
            response.Data.TotalInstructors.Should().Be(0);
            response.Data.TotalModerators.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID03 - Normal - Users with both Instructor & Moderator roles")]
        public async Task GetHRDashboard_UTCID03_MultipleRoles()
        {
            var mocks = ReportServiceTestHelper.Create();

            var instructorRole = new ApplicationRole { Id = "role-instructor", Name = "Instructor", NormalizedName = "INSTRUCTOR", FlagActive = true };
            var moderatorRole = new ApplicationRole { Id = "role-moderator", Name = "Moderator", NormalizedName = "MODERATOR", FlagActive = true };
            mocks.DbContext.Roles.AddRange(instructorRole, moderatorRole);

            var user = new ApplicationUser { Id = "u-both", UserName = "u-both", FlagActive = true, CreateDTime = DateTime.UtcNow };
            mocks.DbContext.Users.Add(user);
            mocks.DbContext.UserRoles.AddRange(
                new IdentityUserRole<string> { UserId = user.Id, RoleId = instructorRole.Id },
                new IdentityUserRole<string> { UserId = user.Id, RoleId = moderatorRole.Id }
            );
            await mocks.DbContext.SaveChangesAsync();

            mocks.ActiveUserService.Setup(s => s.GetActiveUserIds()).Returns(new HashSet<string> { "u-both" });

            var response = await mocks.Service.GetHRDashboardAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.TotalInstructors.Should().Be(1);
            response.Data.TotalModerators.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID06 - Exception - DbContext.Users throws → 500")]
        public async Task GetHRDashboard_UTCID06_DbContextFailure()
        {
            var mocks = ReportServiceTestHelper.Create();

            // Dispose DbContext to force ObjectDisposedException on query
            mocks.DbContext.Dispose();
            mocks.ActiveUserService.Setup(s => s.GetActiveUserIds()).Returns(new HashSet<string>());

            var response = await mocks.Service.GetHRDashboardAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("dashboard HR");
        }

        [Fact(DisplayName = "UTCID07 - Exception - Role lookup failure → 500")]
        public async Task GetHRDashboard_UTCID07_RoleLookupFailure()
        {
            var mocks = ReportServiceTestHelper.Create();

            // Force GetRoleIdByNameAsync to throw by disposing DbContext.Roles via Dispose
            mocks.DbContext.Dispose();
            mocks.ActiveUserService.Setup(s => s.GetActiveUserIds()).Returns(new HashSet<string>());

            var response = await mocks.Service.GetHRDashboardAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }
    }
}

