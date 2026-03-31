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
    /// UT-RejectCourse: Matrix-based tests for MstCourseService.RejectCourseAsync.
    /// </summary>
    public class RejectCourseAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string ValidRemark = "Course needs improvement";
        private const string ModeratorUserId = "moderator-1";

        [Fact(DisplayName = "UTCID01 - Normal - Pending course with valid remark → rejected to Draft")]
        public async Task RejectCourse_UTCID01_PendingWithValidRemark()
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
            var result = await svc.RejectCourseAsync(ValidCourseId, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("thành công");
            course.Status.Should().Be(Mst_Course.CourseStatus.Rejected);
            course.Remark.Should().Be(ValidRemark);
            course.RejectBy.Should().Be(ModeratorUserId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Course not found → error(404)")]
        public async Task RejectCourse_UTCID02_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.RejectCourseAsync(NonExistentCourseId, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Empty remark → error(400)")]
        public async Task RejectCourse_UTCID03_EmptyRemark()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            // ACT
            var result = await svc.RejectCourseAsync(ValidCourseId, "", CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("không được để trống");
            repo.Verify(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Null remark → error(400)")]
        public async Task RejectCourse_UTCID04_NullRemark()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            // ACT
            var result = await svc.RejectCourseAsync(ValidCourseId, null!, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("không được để trống");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Whitespace remark → error(400)")]
        public async Task RejectCourse_UTCID05_WhitespaceRemark()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            // ACT
            var result = await svc.RejectCourseAsync(ValidCourseId, "   ", CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("không được để trống");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - Published course → error(400)")]
        public async Task RejectCourse_UTCID06_PublishedCourse()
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
            var result = await svc.RejectCourseAsync(ValidCourseId, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Pending");
        }

        [Fact(DisplayName = "UTCID07 - Normal - Approved course with valid remark → rejected to Rejected")]
        public async Task RejectCourse_UTCID07_ApprovedWithValidRemark()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Approved
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) => c);
            currentUser.Setup(c => c.GetUserId()).Returns(ModeratorUserId);

            // ACT
            var result = await svc.RejectCourseAsync(ValidCourseId, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            course.Status.Should().Be(Mst_Course.CourseStatus.Rejected);
            course.Remark.Should().Be(ValidRemark);
        }

        [Fact(DisplayName = "UTCID08 - Boundary - Very long remark (1000 chars) → success")]
        public async Task RejectCourse_UTCID08_VeryLongRemark()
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

            var longRemark = new string('a', 1000);
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) => c);
            currentUser.Setup(c => c.GetUserId()).Returns(ModeratorUserId);

            // ACT
            var result = await svc.RejectCourseAsync(ValidCourseId, longRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            course.Status.Should().Be(Mst_Course.CourseStatus.Rejected);
            course.Remark.Should().Be(longRemark);
        }

        [Fact(DisplayName = "UTCID09 - Boundary - CourseId = 0 → course not found")]
        public async Task RejectCourse_UTCID09_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.RejectCourseAsync(0, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID10 - Exception - Database failure → error(500)")]
        public async Task RejectCourse_UTCID10_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var result = await svc.RejectCourseAsync(ValidCourseId, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi từ chối");
        }

        [Fact(DisplayName = "UTCID11 - Exception - UpdateAsync fails → error(500)")]
        public async Task RejectCourse_UTCID11_UpdateFails()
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
            var result = await svc.RejectCourseAsync(ValidCourseId, ValidRemark, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi từ chối");
        }
    }
}

