using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-GetCourseReferences: Matrix-based tests for MstCourseService.GetCourseReferencesAsync.
    /// </summary>
    public class GetCourseReferencesAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string InstructorUserId = "instructor-1";
        private const string LearnerUserId = "learner-1";

        [Fact(DisplayName = "UTCID01 - Normal - Enrolled learner → success(200)")]
        public async Task GetCourseReferences_UTCID01_EnrolledLearner()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var mapper = mocks.Mapper;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                CreateBy = InstructorUserId
            };

            var user = new ApplicationUser { Id = LearnerUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);
            userMgr.Setup(u => u.FindByIdAsync(LearnerUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });
            enrollmentRepo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            var courseRefRepo = mocks.CourseReferenceRepo;
            courseRefRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_CourseReference>(Array.Empty<Cor_CourseReference>()));
            mapper.Setup(m => m.Map<List<CourseReferenceResponse>>(It.IsAny<IEnumerable<Cor_CourseReference>>()))
                .Returns(new List<CourseReferenceResponse>());

            // ACT
            var result = await svc.GetCourseReferencesAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Normal - Course instructor → success(200)")]
        public async Task GetCourseReferences_UTCID02_CourseInstructor()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var mapper = mocks.Mapper;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });
            var courseRefRepo = mocks.CourseReferenceRepo;
            courseRefRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_CourseReference>(Array.Empty<Cor_CourseReference>()));
            mapper.Setup(m => m.Map<List<CourseReferenceResponse>>(It.IsAny<IEnumerable<Cor_CourseReference>>()))
                .Returns(new List<CourseReferenceResponse>());

            // ACT
            var result = await svc.GetCourseReferencesAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Course not found → error(404)")]
        public async Task GetCourseReferences_UTCID03_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.GetCourseReferencesAsync(NonExistentCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Guest user → error(401)")]
        public async Task GetCourseReferences_UTCID04_GuestUser()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await svc.GetCourseReferencesAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Learner not enrolled → error(403)")]
        public async Task GetCourseReferences_UTCID05_LearnerNotEnrolled()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId
            };

            var user = new ApplicationUser { Id = LearnerUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);
            userMgr.Setup(u => u.FindByIdAsync(LearnerUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });
            enrollmentRepo.Setup(r => r.AnyAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // ACT
            var result = await svc.GetCourseReferencesAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(403);
            result.Message.Should().Contain("đăng ký");
        }

        [Fact(DisplayName = "UTCID06 - Boundary - CourseId = 0 → course not found")]
        public async Task GetCourseReferences_UTCID06_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.GetCourseReferencesAsync(0, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Exception - Database failure → error(500)")]
        public async Task GetCourseReferences_UTCID07_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var result = await svc.GetCourseReferencesAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi");
        }
    }
}

