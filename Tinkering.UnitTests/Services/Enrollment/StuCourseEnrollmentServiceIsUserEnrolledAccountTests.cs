using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Xunit;

namespace Tinkering.UnitTests.Services.Enrollment
{
    /// <summary>
    /// UT-IsUserEnrolled: StuCourseEnrollmentService.IsUserEnrolledInCourseAsync.
    /// </summary>
    public class StuCourseEnrollmentServiceIsUserEnrolledAccountTests
    {
        private static StuCourseEnrollmentService CreateService(Mock<IBaseRepository<Stu_CourseEnrollment>> repo)
        {
            var mapper = new Mock<AutoMapper.IMapper>().Object;
            var currentUser = new Mock<ICurrentUserService>().Object;
            return new StuCourseEnrollmentService(repo.Object, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Not enrolled → returns false")]
        public async Task IsUserEnrolled_UTCID01_False()
        {
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);

            var result = await service.IsUserEnrolledInCourseAsync("user-1", 100, CancellationToken.None);

            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Enrolled → returns true")]
        public async Task IsUserEnrolled_UTCID02_True()
        {
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var service = CreateService(repo);

            var result = await service.IsUserEnrolledInCourseAsync("user-1", 100, CancellationToken.None);

            result.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty userId → returns false")]
        public async Task IsUserEnrolled_UTCID03_BoundaryEmptyUserId()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);

            // Act
            var result = await service.IsUserEnrolledInCourseAsync("", 100, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Null userId → returns false")]
        public async Task IsUserEnrolled_UTCID04_BoundaryNullUserId()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);

            // Act
            var result = await service.IsUserEnrolledInCourseAsync(null!, 100, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: CourseID = 0 → returns false")]
        public async Task IsUserEnrolled_UTCID05_BoundaryCourseIdZero()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);

            // Act
            var result = await service.IsUserEnrolledInCourseAsync("user-1", 0, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Negative CourseID → returns false")]
        public async Task IsUserEnrolled_UTCID06_BoundaryNegativeCourseId()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);

            // Act
            var result = await service.IsUserEnrolledInCourseAsync("user-1", -1, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Very long userId → handled")]
        public async Task IsUserEnrolled_UTCID07_BoundaryVeryLongUserId()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);
            var veryLongUserId = new string('a', 1000);

            // Act
            var result = await service.IsUserEnrolledInCourseAsync(veryLongUserId, 100, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID08 - Exception: Database timeout → throws")]
        public async Task IsUserEnrolled_UTCID08_ExceptionDatabaseTimeout()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Database connection timeout"));

            var service = CreateService(repo);

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(async () =>
                await service.IsUserEnrolledInCourseAsync("user-1", 100, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID09 - Exception: Task cancelled → throws")]
        public async Task IsUserEnrolled_UTCID09_ExceptionTaskCancelled()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TaskCanceledException("Operation was cancelled"));

            var service = CreateService(repo);

            // Act & Assert
            await Assert.ThrowsAsync<TaskCanceledException>(async () =>
                await service.IsUserEnrolledInCourseAsync("user-1", 100, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID10 - Combination: Empty userId + Zero courseId → false")]
        public async Task IsUserEnrolled_UTCID10_CombinationEmptyUserIdAndZeroCourseId()
        {
            // Arrange
            var repo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            repo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repo);

            // Act
            var result = await service.IsUserEnrolledInCourseAsync("", 0, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }
    }
}

