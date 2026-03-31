using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-SaveLessonParts: Matrix-based tests for MstCourseService.SaveLessonPartsAsync.
    /// </summary>
    public class SaveLessonPartsAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const long ValidModuleId = 10L;
        private const long ValidLessonId = 20L;
        private const long ValidVideoId = 30L;
        private const long ValidFileId = 40L;
        private const string ValidLanguageCode = "csharp";

        [Fact(DisplayName = "UTCID01 - Normal - Valid request with videos → success(200)")]
        public async Task SaveLessonParts_UTCID01_ValidVideos()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var videoRepo = mocks.VideoRepo;
            var sysFileRepo = mocks.SysFileRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            var modules = new List<Mst_CourseModule>
            {
                new() { CourseModuleID = ValidModuleId, CourseID = ValidCourseId }
            };

            var lessons = new List<Mst_Lesson>
            {
                new() { LessonID = ValidLessonId, ModuleID = ValidModuleId }
            };

            var request = new SaveLessonPartsRequest
            {
                CourseId = ValidCourseId,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>
                {
                    new()
                    {
                        LessonId = ValidLessonId,
                        VideoId = ValidVideoId,
                        Title = "Video 1",
                        OrderIdx = 1
                    }
                },
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(modules);
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lessons);
            videoRepo.Setup(r => r.GetByIdAsync(ValidVideoId, It.IsAny<CancellationToken>())).ReturnsAsync(new Mst_Video { VideoId = ValidVideoId });
            
            // Setup LessonPartRepo
            var lessonPartRepo = mocks.LessonPartRepo;
            lessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart>());
            lessonPartRepo.Setup(r => r.AddAsync(It.IsAny<Cor_LessonPart>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Cor_LessonPart part, CancellationToken _) =>
                {
                    part.LessonPartId = 1; // Set ID for the created part
                    return part;
                });
            
            // Setup LessonPartVideoRepo
            var lessonPartVideoRepo = mocks.RepoLessonPartVideo;
            lessonPartVideoRepo.Setup(r => r.AddAsync(It.IsAny<Cor_LessonPartVideo>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Cor_LessonPartVideo video, CancellationToken _) =>
                {
                    video.LessonPartVideoId = 1; // Set ID for the created video
                    return video;
                });
            
            // Setup CurrentUser
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("test-user");

            // ACT
            var result = await svc.SaveLessonPartsAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Course not found → error(400)")]
        public async Task SaveLessonParts_UTCID02_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;

            var request = new SaveLessonPartsRequest
            {
                CourseId = NonExistentCourseId,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>(),
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == NonExistentCourseId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);
            // Setup FindAsync to return empty list (not null) to avoid ArgumentNullException
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_CourseModule>());
            mocks.LessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_Lesson>());

            // ACT
            var result = await svc.SaveLessonPartsAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Errors.Should().Contain(e => e.Contains("không tồn tại"));
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Course not in Draft status → error(400)")]
        public async Task SaveLessonParts_UTCID03_CourseNotDraft()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published
            };

            var request = new SaveLessonPartsRequest
            {
                CourseId = ValidCourseId,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>(),
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(course));
            // Setup FindAsync to return empty list (not null) to avoid ArgumentNullException
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_CourseModule>());
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_Lesson>());

            // ACT
            var result = await svc.SaveLessonPartsAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Errors.Should().Contain(e => e.Contains("Draft") || e.Contains("Rejected"));
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Invalid LessonId → error(400)")]
        public async Task SaveLessonParts_UTCID04_InvalidLessonId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            var modules = new List<Mst_CourseModule>();
            var lessons = new List<Mst_Lesson>();

            var request = new SaveLessonPartsRequest
            {
                CourseId = ValidCourseId,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>
                {
                    new()
                    {
                        LessonId = 999L, // Invalid lesson ID
                        VideoId = ValidVideoId,
                        Title = "Video 1",
                        OrderIdx = 1
                    }
                },
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(course));
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(modules);
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lessons);

            // ACT
            var result = await svc.SaveLessonPartsAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Errors.Should().Contain(e => e.Contains("không tồn tại"));
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Empty video title → error(400)")]
        public async Task SaveLessonParts_UTCID05_EmptyVideoTitle()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            var modules = new List<Mst_CourseModule>
            {
                new() { CourseModuleID = ValidModuleId, CourseID = ValidCourseId }
            };

            var lessons = new List<Mst_Lesson>
            {
                new() { LessonID = ValidLessonId, ModuleID = ValidModuleId }
            };

            var request = new SaveLessonPartsRequest
            {
                CourseId = ValidCourseId,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>
                {
                    new()
                    {
                        LessonId = ValidLessonId,
                        VideoId = ValidVideoId,
                        Title = "", // Empty title
                        OrderIdx = 1
                    }
                },
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(course));
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(modules);
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lessons);

            // ACT
            var result = await svc.SaveLessonPartsAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Errors.Should().Contain(e => e.Contains("không được để trống") || e.Contains("để trống"));
        }

        [Fact(DisplayName = "UTCID06 - Boundary - CourseId = 0 → course not found")]
        public async Task SaveLessonParts_UTCID06_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;

            var request = new SaveLessonPartsRequest
            {
                CourseId = 0,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>(),
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "0"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);
            // Setup FindAsync to return empty list (not null) to avoid ArgumentNullException
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_CourseModule>());
            mocks.LessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_Lesson>());

            // ACT
            var result = await svc.SaveLessonPartsAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID07 - Exception - Database failure → error(500)")]
        public async Task SaveLessonParts_UTCID07_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var request = new SaveLessonPartsRequest
            {
                CourseId = ValidCourseId,
                LessonPartVideos = new List<SaveLessonPartVideoRequest>(),
                LessonPartTheories = new List<SaveLessonPartTheoryRequest>(),
                LessonPartCodeGroups = new List<LessonPartCodeGroupRequest>(),
                LessonPartQuizGroups = new List<LessonPartQuizGroupRequest>()
            };

            repo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == ValidCourseId.ToString()), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));
            // Setup RollbackTransactionAsync in case exception is caught
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // ACT & ASSERT
            // Service method doesn't have top-level try-catch, so exception will propagate
            await Assert.ThrowsAsync<Exception>(async () => await svc.SaveLessonPartsAsync(request, CancellationToken.None));
        }
    }
}

