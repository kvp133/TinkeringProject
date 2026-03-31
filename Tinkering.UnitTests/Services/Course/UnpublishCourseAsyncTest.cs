using System;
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
    /// UT-UnpublishCourse: Matrix-based tests for MstCourseService.UnpublishCourseAsync.
    /// </summary>
    public class UnpublishCourseAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string ManagerUserId = "manager-1";

        [Fact(DisplayName = "UTCID01 - Normal: Published course → unpublished successfully")]
        public async Task UnpublishCourse_UTCID01_PublishedToUnpublished()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Published
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) => c);
            currentUser.Setup(c => c.GetUserId()).Returns(ManagerUserId);

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("thành công");
            course.Status.Should().Be(Mst_Course.CourseStatus.Unpublished);
            course.UnpublishBy.Should().Be(ManagerUserId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Course not found → error(404)")]
        public async Task UnpublishCourse_UTCID02_CourseNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var result = await svc.UnpublishCourseAsync(NonExistentCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Draft course → error(400)")]
        public async Task UnpublishCourse_UTCID03_DraftCourse()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Published");
            repo.Verify(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Pending course → error(400)")]
        public async Task UnpublishCourse_UTCID04_PendingCourse()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Published");
        }

        [Fact(DisplayName = "UTCID05 - Boundary: CourseId = 0 → course not found")]
        public async Task UnpublishCourse_UTCID05_ZeroCourseId()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var result = await svc.UnpublishCourseAsync(0, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Exception: Database failure → error(500)")]
        public async Task UnpublishCourse_UTCID06_DatabaseFailure()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi unpublish");
        }

        [Fact(DisplayName = "UTCID07 - Exception: UpdateAsync fails → error(500)")]
        public async Task UnpublishCourse_UTCID07_UpdateFails()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Update failed"));
            currentUser.Setup(c => c.GetUserId()).Returns(ManagerUserId);

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi unpublish");
        }

        [Fact(DisplayName = "UTCID08 - Abnormal: Status = Approved → error(400)")]
        public async Task UnpublishCourse_UTCID08_StatusApproved()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Approved
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Published");
        }

        [Fact(DisplayName = "UTCID09 - Abnormal: Status = Unpublished → error(400)")]
        public async Task UnpublishCourse_UTCID09_AlreadyUnpublished()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Unpublished
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.UnpublishCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Published");
        }

        [Fact(DisplayName = "UTCID10 - Boundary: CourseId = negative → course not found")]
        public async Task UnpublishCourse_UTCID10_NegativeCourseId()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var result = await svc.UnpublishCourseAsync(-1, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }
    }
}
