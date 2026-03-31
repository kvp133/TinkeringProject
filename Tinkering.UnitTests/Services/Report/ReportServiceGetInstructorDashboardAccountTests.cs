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
    /// UT-GetInstructorDashboard: ReportService.GetInstructorDashboardAsync tests
    /// </summary>
    public class ReportServiceGetInstructorDashboardAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Success: Returns instructor dashboard with courses")]
        public async Task GetInstructorDashboard_UTCID01_Success()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Published },
                new() { CourseID = 2, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Pending }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.UserId.Should().Be(userId);
            response.Data.TotalCoursesCreated.Should().Be(2);
            response.Data.TotalCoursesPublished.Should().Be(1);
            response.Data.TotalCoursesPending.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID02 - Success: No courses → returns zero counts")]
        public async Task GetInstructorDashboard_UTCID02_NoCourses()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(new List<Mst_Course>()).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.TotalCoursesCreated.Should().Be(0);
            response.Data.TotalCoursesPublished.Should().Be(0);
            response.Data.TotalCoursesPending.Should().Be(0);
            response.Data.TotalCoursesRejected.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID03 - Success: All courses published → returns counts")]
        public async Task GetInstructorDashboard_UTCID03_AllPublished()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Published },
                new() { CourseID = 2, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Published }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.TotalCoursesCreated.Should().Be(2);
            response.Data.TotalCoursesPublished.Should().Be(2);
            response.Data.TotalCoursesPending.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID04 - Success: All courses pending → returns counts")]
        public async Task GetInstructorDashboard_UTCID04_AllPending()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Pending },
                new() { CourseID = 2, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Pending }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.TotalCoursesCreated.Should().Be(2);
            response.Data.TotalCoursesPending.Should().Be(2);
            response.Data.TotalCoursesPublished.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID05 - Success: Courses with rejected → returns counts")]
        public async Task GetInstructorDashboard_UTCID05_WithRejected()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Published, RejectBy = "admin-1" },
                new() { CourseID = 2, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Pending }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.TotalCoursesRejected.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Unauthorized user → 401")]
        public async Task GetInstructorDashboard_UTCID06_Unauthorized()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
            response.Message.Should().Contain("Không xác định");
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Empty userId → 401")]
        public async Task GetInstructorDashboard_UTCID07_EmptyUserId()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("");

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
        }

        [Fact(DisplayName = "UTCID08 - Normal: Inactive courses excluded → returns only active")]
        public async Task GetInstructorDashboard_UTCID08_InactiveExcluded()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CreateBy = userId, FlagActive = true, Status = Mst_Course.CourseStatus.Published },
                new() { CourseID = 2, CreateBy = userId, FlagActive = false, Status = Mst_Course.CourseStatus.Published }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.TotalCoursesCreated.Should().Be(2);
        }

        [Fact(DisplayName = "UTCID09 - Normal: Large number of courses → returns counts")]
        public async Task GetInstructorDashboard_UTCID09_LargeNumberOfCourses()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var courses = Enumerable.Range(1, 100).Select(i => new Mst_Course
            {
                CourseID = i,
                CreateBy = userId,
                FlagActive = true,
                Status = i % 2 == 0 ? Mst_Course.CourseStatus.Published : Mst_Course.CourseStatus.Pending
            }).ToList();

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses).AsQueryable());

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data!.TotalCoursesCreated.Should().Be(100);
            response.Data.TotalCoursesPublished.Should().Be(50);
            response.Data.TotalCoursesPending.Should().Be(50);
        }

        [Fact(DisplayName = "UTCID10 - Exception: Course repository failure → 500")]
        public async Task GetInstructorDashboard_UTCID10_ExceptionCourseRepo()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            mocks.CourseRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection timeout"));

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }

        [Fact(DisplayName = "UTCID11 - Exception: Task cancelled → 500")]
        public async Task GetInstructorDashboard_UTCID11_ExceptionTaskCancelled()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            var cts = new CancellationTokenSource();
            cts.Cancel();

            mocks.CourseRepo.Setup(r => r.Query())
                .Throws(new TaskCanceledException("Operation cancelled"));

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(cts.Token);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID12 - Exception: Database timeout → 500")]
        public async Task GetInstructorDashboard_UTCID12_ExceptionDatabaseTimeout()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            var userId = "instructor-1";
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(userId);

            mocks.CourseRepo.Setup(r => r.Query())
                .Throws(new TimeoutException("Database connection timeout"));

            // Act
            var response = await mocks.Service.GetInstructorDashboardAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }
    }
}

