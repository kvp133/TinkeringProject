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
    /// UT-GetModulesLessons: Matrix-based tests for MstCourseService.GetModulesLessonsAsync.
    /// </summary>
    public class GetModulesLessonsAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string InstructorUserId = "instructor-1";
        private const long ModuleId = 10L;
        private const long LessonId = 20L;

        [Fact(DisplayName = "UTCID01 - Normal - Published course with guest → success(200)")]
        public async Task GetModulesLessons_UTCID01_PublishedCourseGuest()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published
            };

            var modules = new List<Mst_CourseModule>
            {
                new() { CourseModuleID = ModuleId, CourseID = ValidCourseId, CourseModuleTitle = "Module 1", OrderIdx = 1 }
            };

            var lessons = new List<Mst_Lesson>
            {
                new() { LessonID = LessonId, ModuleID = ModuleId, LessonTitle = "Lesson 1", OrderIdx = 1 }
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(modules);
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lessons);
            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await svc.GetModulesLessonsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.CourseId.Should().Be(ValidCourseId);
        }

        [Fact(DisplayName = "UTCID02 - Normal - Draft course by instructor → success(200)")]
        public async Task GetModulesLessons_UTCID02_DraftCourseByInstructor()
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
                Status = Mst_Course.CourseStatus.Draft,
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
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            // ACT
            var result = await svc.GetModulesLessonsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Course not found → error(404)")]
        public async Task GetModulesLessons_UTCID03_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.GetModulesLessonsAsync(NonExistentCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Draft course by guest → error(403)")]
        public async Task GetModulesLessons_UTCID04_DraftCourseGuest()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await svc.GetModulesLessonsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(403);
            result.Message.Should().Contain("không có quyền");
        }

        [Fact(DisplayName = "UTCID05 - Boundary - CourseId = 0 → course not found")]
        public async Task GetModulesLessons_UTCID05_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.GetModulesLessonsAsync(0, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Exception - Database failure → error(500)")]
        public async Task GetModulesLessons_UTCID06_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var act = () => svc.GetModulesLessonsAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Database connection lost*");
        }
    }
}

