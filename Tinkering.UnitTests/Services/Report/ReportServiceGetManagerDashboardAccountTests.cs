using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetManagerDashboard: ReportService.GetManagerDashboardSummaryAsync tests
    /// </summary>
    public class ReportServiceGetManagerDashboardAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Success with all metrics → returns dashboard")]
        public async Task GetManagerDashboard_UTCID01_Success()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // In-memory database - add data directly to DbSet instead of mocking
            // Users and UserRoles are already available in DbContext

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Normal: Zero enrollments → returns dashboard")]
        public async Task GetManagerDashboard_UTCID02_ZeroEnrollments()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // In-memory database - add data directly to DbSet instead of mocking
            // Users and UserRoles are already available in DbContext

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.CourseRegistrationsLast30Days.CurrentValue.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID03 - Normal: Zero revenue → returns dashboard")]
        public async Task GetManagerDashboard_UTCID03_ZeroRevenue()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // In-memory database - add data directly to DbSet instead of mocking
            // Users and UserRoles are already available in DbContext

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.MonthlyRevenue.CurrentValue.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID04 - Normal: Zero learners → returns dashboard")]
        public async Task GetManagerDashboard_UTCID04_ZeroLearners()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // In-memory database - add data directly to DbSet instead of mocking
            // Users and UserRoles are already available in DbContext

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.NewLearners.CurrentValue.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID05 - Normal: Zero inactive users → returns dashboard")]
        public async Task GetManagerDashboard_UTCID05_ZeroInactiveUsers()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // In-memory database - add data directly to DbSet instead of mocking
            // Users and UserRoles are already available in DbContext

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.InactiveUsers.CurrentValue.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID06 - Normal: All metrics zero → returns dashboard")]
        public async Task GetManagerDashboard_UTCID06_AllMetricsZero()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // In-memory database - add data directly to DbSet instead of mocking
            // Users and UserRoles are already available in DbContext

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.CourseRegistrationsLast30Days.CurrentValue.Should().Be(0);
            response.Data.MonthlyRevenue.CurrentValue.Should().Be(0);
            response.Data.NewLearners.CurrentValue.Should().Be(0);
            response.Data.InactiveUsers.CurrentValue.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID07 - Exception: Enrollment repository failure → 500")]
        public async Task GetManagerDashboard_UTCID07_ExceptionEnrollmentRepo()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection timeout"));

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }

        [Fact(DisplayName = "UTCID08 - Exception: PayOrder repository failure → 500")]
        public async Task GetManagerDashboard_UTCID08_ExceptionPayOrderRepo()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Throws(new Exception("PayOrder repository error"));

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("PayOrder repository error");
        }

        // UTCID09 - Exception: DbContext failure → 500
        // NOTE: This test is removed because ApplicationContextDB is a concrete class and cannot be mocked.
        // In-memory databases are reliable and don't throw exceptions like real databases.
        // DbContext exceptions are better tested through integration tests with real database scenarios.

        [Fact(DisplayName = "UTCID10 - Exception: Null reference in calculation → 500")]
        public async Task GetManagerDashboard_UTCID10_ExceptionNullReference()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()).AsQueryable());
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Throws(new NullReferenceException("Null object reference"));

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID11 - Exception: Task cancelled → 500")]
        public async Task GetManagerDashboard_UTCID11_ExceptionTaskCancelled()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var cts = new CancellationTokenSource();
            cts.Cancel();

            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Throws(new TaskCanceledException("Operation cancelled"));

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(cts.Token);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID12 - Exception: Database timeout → 500")]
        public async Task GetManagerDashboard_UTCID12_ExceptionDatabaseTimeout()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Throws(new TimeoutException("Database connection timeout"));

            // Act
            var response = await mocks.Service.GetManagerDashboardSummaryAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }

        private static Mock<DbSet<T>> CreateDbSetMock<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => data.GetEnumerator());
            return mockSet;
        }
    }
}

