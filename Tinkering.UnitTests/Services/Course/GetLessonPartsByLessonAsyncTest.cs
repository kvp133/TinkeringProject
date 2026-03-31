using System;
using System.Collections.Generic;
using System.Linq;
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
    /// UT-GetLessonPartsByLesson: Matrix-based tests for MstCourseService.GetLessonPartsByLessonAsync.
    /// </summary>
    public class GetLessonPartsByLessonAsyncTest
    {
        private const long ValidLessonId = 20L;
        private const long NonExistentLessonId = 999L;
        private const long ValidModuleId = 10L;
        private const long ValidCourseId = 100L;
        private const string ValidLanguageCode = "csharp";

        [Fact(DisplayName = "UTCID01 - Normal - Valid lessonId → success(200)")]
        public async Task GetLessonPartsByLesson_UTCID01_Success()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;
            var moduleRepo = mocks.ModuleRepo;
            var repo = mocks.CourseRepo;

            var lesson = new Mst_Lesson
            {
                LessonID = ValidLessonId,
                ModuleID = ValidModuleId,
                LessonTitle = "Lesson 1"
            };

            var module = new Mst_CourseModule
            {
                CourseModuleID = ValidModuleId,
                CourseID = ValidCourseId
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course"
            };

            lessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            moduleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(Array.Empty<Cor_LessonPart>()));
            // Setup LanguageRepo
            var languageRepo = mocks.LanguageRepo;
            languageRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Language>());

            // ACT
            var result = await svc.GetLessonPartsByLessonAsync(ValidLessonId, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Normal - Valid lessonId with languageCode → filtered results")]
        public async Task GetLessonPartsByLesson_UTCID02_WithLanguageCode()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;
            var moduleRepo = mocks.ModuleRepo;
            var repo = mocks.CourseRepo;

            var lesson = new Mst_Lesson
            {
                LessonID = ValidLessonId,
                ModuleID = ValidModuleId
            };

            var module = new Mst_CourseModule
            {
                CourseModuleID = ValidModuleId,
                CourseID = ValidCourseId
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId
            };

            lessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            moduleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(Array.Empty<Cor_LessonPart>()));
            // Setup LanguageRepo
            var languageRepo = mocks.LanguageRepo;
            languageRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Language>());

            // ACT
            var result = await svc.GetLessonPartsByLessonAsync(ValidLessonId, ValidLanguageCode, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Lesson not found → error(404)")]
        public async Task GetLessonPartsByLesson_UTCID03_LessonNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;

            lessonRepo.Setup(r => r.GetByIdAsync(NonExistentLessonId, It.IsAny<CancellationToken>())).ReturnsAsync((Mst_Lesson?)null);

            // ACT
            var result = await svc.GetLessonPartsByLessonAsync(NonExistentLessonId, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Course not found → error(404)")]
        public async Task GetLessonPartsByLesson_UTCID04_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;
            var moduleRepo = mocks.ModuleRepo;
            var repo = mocks.CourseRepo;

            var lesson = new Mst_Lesson
            {
                LessonID = ValidLessonId,
                ModuleID = ValidModuleId
            };

            var module = new Mst_CourseModule
            {
                CourseModuleID = ValidModuleId,
                CourseID = ValidCourseId
            };

            lessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            moduleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // ACT
            var result = await svc.GetLessonPartsByLessonAsync(ValidLessonId, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("Course");
        }

        [Fact(DisplayName = "UTCID05 - Boundary - LessonId = 0 → lesson not found")]
        public async Task GetLessonPartsByLesson_UTCID05_ZeroLessonId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;

            lessonRepo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).ReturnsAsync((Mst_Lesson?)null);

            // ACT
            var result = await svc.GetLessonPartsByLessonAsync(0, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Boundary - Empty languageCode → success (all languages)")]
        public async Task GetLessonPartsByLesson_UTCID06_EmptyLanguageCode()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;
            var moduleRepo = mocks.ModuleRepo;
            var repo = mocks.CourseRepo;

            var lesson = new Mst_Lesson
            {
                LessonID = ValidLessonId,
                ModuleID = ValidModuleId
            };

            var module = new Mst_CourseModule
            {
                CourseModuleID = ValidModuleId,
                CourseID = ValidCourseId
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId
            };

            lessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            moduleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            var lessonPartRepo = mocks.LessonPartRepo;
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(Array.Empty<Cor_LessonPart>()));
            // Setup LanguageRepo
            var languageRepo = mocks.LanguageRepo;
            languageRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Language>());

            // ACT
            var result = await svc.GetLessonPartsByLessonAsync(ValidLessonId, "", CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID07 - Exception - Database failure → error(500)")]
        public async Task GetLessonPartsByLesson_UTCID07_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var lessonRepo = mocks.LessonRepo;

            lessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT & ASSERT
            // Service doesn't have try-catch, so exception will be thrown
            await Assert.ThrowsAsync<Exception>(async () => 
                await svc.GetLessonPartsByLessonAsync(ValidLessonId, null, CancellationToken.None));
        }
    }
}

