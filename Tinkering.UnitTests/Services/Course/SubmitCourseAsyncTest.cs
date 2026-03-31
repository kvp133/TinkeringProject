using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-SubmitCourse: MstCourseService.SubmitCourseAsync comprehensive tests
    /// </summary>
    public class SubmitCourseAsyncTest
    {
        [Fact(DisplayName = "UTCID01 - Abnormal: No current user → unauthorized")]
        public async Task SubmitCourse_UTCID01_UserMissing()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
            response.Message.Should().Contain("Không xác định được người dùng");
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Course not found → 404")]
        public async Task SubmitCourse_UTCID02_CourseNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Khóa học không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Not owner → forbidden")]
        public async Task SubmitCourse_UTCID03_NotOwner()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, CreateBy = "other", Status = Mst_Course.CourseStatus.Draft });

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(403);
            response.Message.Should().Contain("Chỉ giáo viên tạo khóa học");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Status not Draft → bad request")]
        public async Task SubmitCourse_UTCID04_NotDraft()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, CreateBy = "teacher-1", Status = Mst_Course.CourseStatus.Pending });

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Chỉ submit được khi khóa học ở trạng thái Draft");
        }

        [Fact(DisplayName = "UTCID05 - Normal: Happy path → course moved to Pending")]
        public async Task SubmitCourse_UTCID05_Success()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");

            var course = new Mst_Course
            {
                CourseID = 1,
                CreateBy = "teacher-1",
                Status = Mst_Course.CourseStatus.Draft
            };
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(course);

            mocks.CourseRepo.Setup(r => r.UpdateAsync(course, It.IsAny<CancellationToken>()))
                .ReturnsAsync(course);

            mocks.ElasticService.Setup(e => e.IndexCourseAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Message.Should().Contain("thành công");
            course.Status.Should().Be(Mst_Course.CourseStatus.Pending);
            course.PendingBy.Should().Be("teacher-1");
            course.PendingDTime.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID06 - Boundary: CourseId = 0 → not found")]
        public async Task SubmitCourse_UTCID06_CourseIdZero()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "0"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var response = await mocks.Service.SubmitCourseAsync(0, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Boundary: CourseId negative → not found")]
        public async Task SubmitCourse_UTCID07_CourseIdNegative()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "-1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var response = await mocks.Service.SubmitCourseAsync(-1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID08 - Abnormal: Status = Published → bad request")]
        public async Task SubmitCourse_UTCID08_StatusPublished()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, CreateBy = "teacher-1", Status = Mst_Course.CourseStatus.Published });

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Chỉ submit được khi khóa học ở trạng thái Draft");
        }

        [Fact(DisplayName = "UTCID09 - Abnormal: Status = Approved → bad request")]
        public async Task SubmitCourse_UTCID09_StatusApproved()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, CreateBy = "teacher-1", Status = Mst_Course.CourseStatus.Approved });

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Chỉ submit được khi khóa học ở trạng thái Draft");
        }

        [Fact(DisplayName = "UTCID10 - Exception: GetByIdAsync throws → 500")]
        public async Task SubmitCourse_UTCID10_GetByIdThrows()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi submit khóa học");
            response.Message.Should().Contain("Database connection failed");
        }

        [Fact(DisplayName = "UTCID11 - Exception: UpdateAsync throws → 500")]
        public async Task SubmitCourse_UTCID11_UpdateThrows()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");

            var course = new Mst_Course
            {
                CourseID = 1,
                CreateBy = "teacher-1",
                Status = Mst_Course.CourseStatus.Draft
            };
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(course);

            mocks.CourseRepo.Setup(r => r.UpdateAsync(course, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Update failed"));

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi submit khóa học");
            response.Message.Should().Contain("Update failed");
        }

        [Fact(DisplayName = "UTCID12 - Boundary: Empty userId string → unauthorized")]
        public async Task SubmitCourse_UTCID12_EmptyUserId()
        {
            var mocks = CourseServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("");

            var response = await mocks.Service.SubmitCourseAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
            response.Message.Should().Contain("Không xác định được người dùng");
        }
    }
}
