using System;
using System.Collections.Generic;
using System.Linq;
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
    /// UT-GetYearlyRegistrationTrend: ReportService.GetYearlyRegistrationTrendAsync tests (full matrix).
    /// </summary>
    public class ReportServiceGetYearlyRegistrationTrendAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Success - Default 5-year range with learners")]
        public async Task GetYearlyRegTrend_UTCID01_SuccessDefaultRange()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out var learnerRoleId);

            var now = DateTime.UtcNow;
            var y1 = now.Year;
            var y2 = now.Year - 1;
            mocks.DbContext.Users.AddRange(
                new ApplicationUser { Id = "l1", UserName = "l1", FlagActive = true, CreateDTime = new DateTime(y1, 1, 1) },
                new ApplicationUser { Id = "l2", UserName = "l2", FlagActive = true, CreateDTime = new DateTime(y2, 1, 1) }
            );
            mocks.DbContext.UserRoles.AddRange(
                new IdentityUserRole<string> { UserId = "l1", RoleId = learnerRoleId },
                new IdentityUserRole<string> { UserId = "l2", RoleId = learnerRoleId }
            );
            await mocks.DbContext.SaveChangesAsync();

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Points.Should().HaveCount(5);
            response.Data.Points.Sum(p => p.NewLearners).Should().Be(2);
        }

        [Fact(DisplayName = "UTCID02")]
        public async Task GetYearlyRegTrend_UTCID02_NoLearners()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID03 - Normal - Custom valid range")]
        public async Task GetYearlyRegTrend_UTCID03_CustomRange()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out var learnerRoleId);

            mocks.DbContext.Users.Add(new ApplicationUser { Id = "l1", UserName = "l1", FlagActive = true, CreateDTime = new DateTime(2020, 5, 1) });
            mocks.DbContext.UserRoles.Add(new IdentityUserRole<string> { UserId = "l1", RoleId = learnerRoleId });
            await mocks.DbContext.SaveChangesAsync();

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(2019, 2021, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.FromYear.Should().Be(2019);
            response.Data.ToYear.Should().Be(2021);
            response.Data.Points.Count.Should().Be(3);
        }

        [Fact(DisplayName = "UTCID04")]
        public async Task GetYearlyRegTrend_UTCID04_SwappedYears()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(2022, 2020, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID05 - Boundary - Range exceeds 20 years → 400")]
        public async Task GetYearlyRegTrend_UTCID05_ExceedsRange()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(1990, 2020, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID06")]
        public async Task GetYearlyRegTrend_UTCID06_FromYearTooLow()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(1995, 2001, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID07 - Abnormal - Learner role not found → 400")]
        public async Task GetYearlyRegTrend_UTCID07_RoleMissing()
        {
            var mocks = ReportServiceTestHelper.Create();
            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Learner");
        }

        [Fact(DisplayName = "UTCID08 - Exception - DbContext.Users throws → 500")]
        public async Task GetYearlyRegTrend_UTCID08_DbException()
        {
            var mocks = ReportServiceTestHelper.Create();
            SeedLearnerRole(mocks, out _);
            mocks.DbContext.Dispose();

            var response = await mocks.Service.GetYearlyRegistrationTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("biểu đồ học viên mới theo năm");
        }

        private static void SeedLearnerRole(ReportServiceTestHelper mocks, out string roleId)
        {
            var learnerRole = new ApplicationRole { Id = "role-learner", Name = "Learner", NormalizedName = "LEARNER", FlagActive = true };
            mocks.DbContext.Roles.Add(learnerRole);
            roleId = learnerRole.Id;
        }
    }
}

