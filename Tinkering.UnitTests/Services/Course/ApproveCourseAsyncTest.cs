using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-ApproveCourse: Matrix-based tests for MstCourseService.ApproveCourseAsync.
    /// </summary>
    public class ApproveCourseAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string ModeratorUserId = "moderator-1";

        [Fact(DisplayName = "UTCID01 - Normal - Pending course → approved successfully")]
        public async Task ApproveCourse_UTCID01_PendingToApproved()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) => c);
            currentUser.Setup(c => c.GetUserId()).Returns(ModeratorUserId);

            // ACT
            var result = await svc.ApproveCourseAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("thành công");
            course.Status.Should().Be(Mst_Course.CourseStatus.Approved);
            course.ApproveBy.Should().Be(ModeratorUserId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Course not found → error(404)")]
        public async Task ApproveCourse_UTCID02_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.ApproveCourseAsync(NonExistentCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Draft course → error(400)")]
        public async Task ApproveCourse_UTCID03_DraftCourse()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            // ACT
            var result = await svc.ApproveCourseAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Pending");
            repo.Verify(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Published course → error(400)")]
        public async Task ApproveCourse_UTCID04_PublishedCourse()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            // ACT
            var result = await svc.ApproveCourseAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Pending");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Approved course → error(400)")]
        public async Task ApproveCourse_UTCID05_AlreadyApproved()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Approved
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            // ACT
            var result = await svc.ApproveCourseAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Pending");
        }

        [Fact(DisplayName = "UTCID06 - Boundary - CourseId = 0 → course not found")]
        public async Task ApproveCourse_UTCID06_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.ApproveCourseAsync(0, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Boundary - CourseId = negative → course not found")]
        public async Task ApproveCourse_UTCID07_NegativeCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.ApproveCourseAsync(-1, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID08 - Exception - Database failure → error(500)")]
        public async Task ApproveCourse_UTCID08_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var result = await svc.ApproveCourseAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi duyệt Approved");
        }

        [Fact(DisplayName = "UTCID09 - Exception - UpdateAsync fails → error(500)")]
        public async Task ApproveCourse_UTCID09_UpdateFails()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Update failed"));
            currentUser.Setup(c => c.GetUserId()).Returns(ModeratorUserId);

            // ACT
            var result = await svc.ApproveCourseAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi duyệt Approved");
        }
    }
}

