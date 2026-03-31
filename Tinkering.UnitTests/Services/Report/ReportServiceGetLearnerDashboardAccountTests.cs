using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetLearnerDashboard: ReportService.GetLearnerDashboardAsync tests
    /// </summary>
    public class ReportServiceGetLearnerDashboardAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Abnormal: Unauthorized user → 401")]
        public async Task GetLearnerDashboard_UTCID01_Unauthorized()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // Act
            var response = await mocks.Service.GetLearnerDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
            response.Message.Should().Contain("Không xác định");
        }

        [Fact(DisplayName = "UTCID02 - Normal: No enrollments → returns empty dashboard")]
        public async Task GetLearnerDashboard_UTCID02_NoEnrollments()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));

            // Act
            var response = await mocks.Service.GetLearnerDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.UserId.Should().Be("user-1");
            response.Data.TotalEnrolledCourses.Should().Be(0);
            response.Message.Should().Contain("chưa đăng ký");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty userId → 401")]
        public async Task GetLearnerDashboard_UTCID03_BoundaryEmptyUserId()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("");

            // Act
            var response = await mocks.Service.GetLearnerDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → 500")]
        public async Task GetLearnerDashboard_UTCID04_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection lost"));

            // Act
            var response = await mocks.Service.GetLearnerDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("lost");
        }
    }
}

