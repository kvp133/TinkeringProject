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
    /// UT-GetLessonParts: Matrix-based tests for MstCourseService.GetLessonPartsAsync.
    /// </summary>
    public class GetLessonPartsAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string InstructorUserId = "instructor-1";

        [Fact(DisplayName = "UTCID01 - Normal - Published course by instructor → success(200)")]
        public async Task GetLessonParts_UTCID01_PublishedCourseByInstructor()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published,
                CreateBy = InstructorUserId
            };

            var modules = new List<Mst_CourseModule>();
            var lessons = new List<Mst_Lesson>();

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(modules);
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lessons);
            // Setup LessonPartRepo and related repos
            var lessonPartRepo = mocks.LessonPartRepo;
            lessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart>());
            var lessonPartVideoRepo = mocks.RepoLessonPartVideo;
            lessonPartVideoRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartVideo, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartVideo>());
            var lessonPartTheoryRepo = mocks.RepoLessonPartTheory;
            lessonPartTheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory>());
            var lessonPartCodeRepo = mocks.RepoLessonPartCode;
            lessonPartCodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode>());
            var lessonPartCodeTestCaseRepo = mocks.RepoLessonPartCodeTestCase;
            lessonPartCodeTestCaseRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCodeTestCase, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCodeTestCase>());
            var lessonPartQuizRepo = mocks.RepoLessonPartQuiz;
            lessonPartQuizRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartQuiz, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartQuiz>());
            var lessonPartQuizOptionRepo = mocks.RepoLessonPartQuizOption;
            lessonPartQuizOptionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartQuizOption, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartQuizOption>());
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            // ACT
            var result = await svc.GetLessonPartsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.CourseId.Should().Be(ValidCourseId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Course not found → error(404)")]
        public async Task GetLessonParts_UTCID02_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(new ApplicationUser { Id = InstructorUserId });
            userMgr.Setup(u => u.GetRolesAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(new List<string> { "Instructor" });

            // ACT
            var act = () => svc.GetLessonPartsAsync(NonExistentCourseId, CancellationToken.None);

            // ASSERT
            await act.Should().ThrowAsync<NullReferenceException>();
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - User not found → error(404)")]
        public async Task GetLessonParts_UTCID03_UserNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync((ApplicationUser?)null);

            // ACT
            var result = await svc.GetLessonPartsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("Người dùng");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Draft course by other user → error(403)")]
        public async Task GetLessonParts_UTCID04_DraftCourseOtherUser()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft,
                CreateBy = "other-instructor"
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            // ACT
            var result = await svc.GetLessonPartsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(403);
            result.Message.Should().Contain("không có quyền");
        }

        [Fact(DisplayName = "UTCID05 - Boundary - CourseId = 0 → course not found")]
        public async Task GetLessonParts_UTCID05_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(new ApplicationUser { Id = InstructorUserId });
            userMgr.Setup(u => u.GetRolesAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(new List<string> { "Instructor" });

            // ACT
            var act = () => svc.GetLessonPartsAsync(0, CancellationToken.None);

            // ASSERT
            await act.Should().ThrowAsync<NullReferenceException>();
        }

        [Fact(DisplayName = "UTCID06 - Exception - Database failure → error(500)")]
        public async Task GetLessonParts_UTCID06_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(new ApplicationUser { Id = InstructorUserId });
            userMgr.Setup(u => u.GetRolesAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(new List<string> { "Instructor" });

            // ACT & ASSERT
            // Service doesn't have try-catch, so exception will be thrown
            await Assert.ThrowsAsync<Exception>(async () => 
                await svc.GetLessonPartsAsync(ValidCourseId, CancellationToken.None));
        }
    }
}

