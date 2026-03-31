using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Tinkering.Constants;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetRegistrationTrend: ReportService.GetRegistrationTrendAsync tests (full matrix per doc).
    /// </summary>
    public class ReportServiceGetRegistrationTrendAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Success - Valid months with learners")]
        public async Task GetRegistrationTrend_UTCID01_SuccessWithLearners()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out var learnerRoleId);

            var now = DateTime.UtcNow;
            var user1 = new ApplicationUser { Id = "learner-1", UserName = "l1", FlagActive = true, CreateDTime = now.AddMonths(-1) };
            var user2 = new ApplicationUser { Id = "learner-2", UserName = "l2", FlagActive = true, CreateDTime = now.AddMonths(-2) };
            mocks.DbContext.Users.AddRange(user1, user2);
            mocks.DbContext.UserRoles.AddRange(
                new IdentityUserRole<string> { UserId = user1.Id, RoleId = learnerRoleId },
                new IdentityUserRole<string> { UserId = user2.Id, RoleId = learnerRoleId }
            );
            await mocks.DbContext.SaveChangesAsync();

            var response = await mocks.Service.GetRegistrationTrendAsync(3, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Points.Count.Should().Be(3);
            response.Data.Points.Sum(p => p.NewLearners).Should().Be(2);
        }

        [Fact(DisplayName = "UTCID02")]
        public async Task GetRegistrationTrend_UTCID02_NoLearners()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);

            var response = await mocks.Service.GetRegistrationTrendAsync(2, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID03 - Boundary - months = 0 → 400")]
        public async Task GetRegistrationTrend_UTCID03_MonthsZero()
        {
            var mocks = ReportServiceTestHelper.Create();
            var response = await mocks.Service.GetRegistrationTrendAsync(0, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("lớn hơn 0");
        }

        [Fact(DisplayName = "UTCID04 - Boundary - months negative → 400")]
        public async Task GetRegistrationTrend_UTCID04_MonthsNegative()
        {
            var mocks = ReportServiceTestHelper.Create();
            var response = await mocks.Service.GetRegistrationTrendAsync(-1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID05 - Boundary - months exceeds max → 400")]
        public async Task GetRegistrationTrend_UTCID05_MonthsExceedsMax()
        {
            var mocks = ReportServiceTestHelper.Create();
            var response = await mocks.Service.GetRegistrationTrendAsync(ReportConstants.MaxRegistrationTrendMonths + 1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("tối đa");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - Learner role not found → 400")]
        public async Task GetRegistrationTrend_UTCID06_LearnerRoleMissing()
        {
            var mocks = ReportServiceTestHelper.Create();
            // Do not seed learner role

            var response = await mocks.Service.GetRegistrationTrendAsync(3, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Learner");
        }

        [Fact(DisplayName = "UTCID07 - Exception - DbContext.Users throws → 500")]
        public async Task GetRegistrationTrend_UTCID07_DbException()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);

            // Dispose DbContext to trigger ObjectDisposedException
            mocks.DbContext.Dispose();

            var response = await mocks.Service.GetRegistrationTrendAsync(3, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("biểu đồ học viên mới");
        }

        private static void SeedLearnerRole(ReportServiceTestHelper mocks, out string roleId)
        {
            var learnerRole = new ApplicationRole { Id = "role-learner", Name = "Learner", NormalizedName = "LEARNER", FlagActive = true };
            mocks.DbContext.Roles.Add(learnerRole);
            roleId = learnerRole.Id;
        }
    }
}

