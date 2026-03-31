using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.LessonPart
{
    /// <summary>
    /// UT-MarkTheoryCompletion: Matrix-based tests for CorLessonPartService.MarkTheoryCompletionAsync.
    /// </summary>
    public class CorLessonPartServiceMarkTheoryCompletionAccountTests
    {
        private const long ValidTheoryId = 100L;
        private const long ValidLessonPartId = 200L;
        private const long ValidLessonId = 300L;
        private const long ValidModuleId = 400L;
        private const long ValidCourseId = 500L;
        private const string ValidUserId = "user-1";

        [Fact(DisplayName = "UTCID01 - Normal - Mark theory completion → success(200)")]
        public async Task MarkTheoryCompletion_UTCID01_Success()
        {
            // ARRANGE
            var mocks = LessonPartServiceTestHelper.Create();
            var svc = mocks.Service;
            var theoryRepo = mocks.TheoryRepo;
            var lessonPartRepo = mocks.LessonPartRepo;
            var lessonRepo = mocks.LessonRepo;
            var moduleRepo = mocks.ModuleRepo;
            var enrollmentService = mocks.EnrollmentService;
            var currentUser = mocks.CurrentUser;
            var mapper = mocks.Mapper;

            var theory = new Cor_LessonPartTheory
            {
                LessonPartTheoryId = ValidTheoryId,
                LessonPartId = ValidLessonPartId
            };

            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId
            };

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

            var theoryCompletion = new Stu_TheoryCompletion
            {
                TheoryCompletionId = 1,
                LessonPartTheoryId = ValidTheoryId,
                UserId = ValidUserId,
                IsCompleted = true
            };

            var theoryCompletionDto = new StuTheoryCompletionDto
            {
                TheoryCompletionId = 1,
                LessonPartTheoryId = ValidTheoryId,
                UserId = ValidUserId,
                IsCompleted = true
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            theoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory> { theory });
            lessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart> { lessonPart });
            lessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            moduleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            enrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            
            // Mock để trả về empty list (chưa có completion)
            var repoStuTheoryCompletion = new Mock<IBaseRepository<Stu_TheoryCompletion>>();
            repoStuTheoryCompletion.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_TheoryCompletion, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_TheoryCompletion>());
            repoStuTheoryCompletion.Setup(r => r.AddAsync(It.IsAny<Stu_TheoryCompletion>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_TheoryCompletion c, CancellationToken _) => c);

            // Update helper để include repoStuTheoryCompletion
            var helperMocks = CreateFullMocks();
            helperMocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            helperMocks.TheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory> { theory });
            helperMocks.LessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart> { lessonPart });
            helperMocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            helperMocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            helperMocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            helperMocks.TheoryCompletionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_TheoryCompletion, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_TheoryCompletion>());
            helperMocks.TheoryCompletionRepo.Setup(r => r.AddAsync(It.IsAny<Stu_TheoryCompletion>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_TheoryCompletion c, CancellationToken _) => c);
            helperMocks.Mapper.Setup(m => m.Map<Stu_TheoryCompletion>(It.IsAny<StuTheoryCompletionRequest>())).Returns(theoryCompletion);
            helperMocks.Mapper.Setup(m => m.Map<StuTheoryCompletionDto>(It.IsAny<Stu_TheoryCompletion>())).Returns(theoryCompletionDto);

            var request = new StuTheoryCompletionRequest { LessonPartTheoryId = ValidTheoryId };

            // ACT
            var result = await helperMocks.Service.MarkTheoryCompletionAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.IsCompleted.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Theory not found → error(404)")]
        public async Task MarkTheoryCompletion_UTCID02_TheoryNotFound()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.TheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory>());

            var request = new StuTheoryCompletionRequest { LessonPartTheoryId = ValidTheoryId };

            // ACT
            var result = await mocks.Service.MarkTheoryCompletionAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - User not enrolled → error(403)")]
        public async Task MarkTheoryCompletion_UTCID03_UserNotEnrolled()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var theory = new Cor_LessonPartTheory
            {
                LessonPartTheoryId = ValidTheoryId,
                LessonPartId = ValidLessonPartId
            };
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId
            };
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

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.TheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory> { theory });
            mocks.LessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart> { lessonPart });
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var request = new StuTheoryCompletionRequest { LessonPartTheoryId = ValidTheoryId };

            // ACT
            var result = await mocks.Service.MarkTheoryCompletionAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(403);
            result.Message.Should().Contain("đăng ký");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Already completed → error(400)")]
        public async Task MarkTheoryCompletion_UTCID04_AlreadyCompleted()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var theory = new Cor_LessonPartTheory
            {
                LessonPartTheoryId = ValidTheoryId,
                LessonPartId = ValidLessonPartId
            };
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId
            };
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
            var existingCompletion = new Stu_TheoryCompletion
            {
                TheoryCompletionId = 1,
                LessonPartTheoryId = ValidTheoryId,
                UserId = ValidUserId,
                IsCompleted = true
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.TheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory> { theory });
            mocks.LessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart> { lessonPart });
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.TheoryCompletionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_TheoryCompletion, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_TheoryCompletion> { existingCompletion });

            var request = new StuTheoryCompletionRequest { LessonPartTheoryId = ValidTheoryId };

            // ACT
            var result = await mocks.Service.MarkTheoryCompletionAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("đã hoàn thành");
        }

        [Fact(DisplayName = "UTCID05 - Boundary - TheoryId = 0 → theory not found")]
        public async Task MarkTheoryCompletion_UTCID05_ZeroTheoryId()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.TheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory>());

            var request = new StuTheoryCompletionRequest { LessonPartTheoryId = 0 };

            // ACT
            var result = await mocks.Service.MarkTheoryCompletionAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Exception - Database failure → error(500)")]
        public async Task MarkTheoryCompletion_UTCID06_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.TheoryRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var request = new StuTheoryCompletionRequest { LessonPartTheoryId = ValidTheoryId };

            // ACT
            var result = await mocks.Service.MarkTheoryCompletionAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        private static FullLessonPartServiceMocks CreateFullMocks()
        {
            var repoStuCodeSubmission = new Mock<IBaseRepository<Stu_CodeSubmission>>();
            var repoStuQuizResult = new Mock<IBaseRepository<Stu_QuizResult>>();
            var repoStuTheoryCompletion = new Mock<IBaseRepository<Stu_TheoryCompletion>>();
            var repoStuVideoProgress = new Mock<IBaseRepository<Stu_VideoProgress>>();
            var repoLessonPart = new Mock<IBaseRepository<Cor_LessonPart>>();
            var repoLessonPartTheory = new Mock<IBaseRepository<Cor_LessonPartTheory>>();
            var repoLessonPartVideo = new Mock<IBaseRepository<Cor_LessonPartVideo>>();
            var repoLesson = new Mock<IBaseRepository<Mst_Lesson>>();
            var repoCourseModule = new Mock<IBaseRepository<Mst_CourseModule>>();
            var repoLessonPartQuiz = new Mock<IBaseRepository<Cor_LessonPartQuiz>>();
            var repoLessonPartQuizOption = new Mock<IBaseRepository<Cor_LessonPartQuizOption>>();
            var repoStuQuizResultOption = new Mock<IBaseRepository<Stu_QuizResultOption>>();
            var repoLessonPartCode = new Mock<IBaseRepository<Cor_LessonPartCode>>();
            var repoLessonPartCodeTestCase = new Mock<IBaseRepository<Cor_LessonPartCodeTestCase>>();
            var repoLanguage = new Mock<IBaseRepository<Mst_Language>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();
            var enrollmentService = new Mock<IStuCourseEnrollmentService>();
            var judge0Service = new Mock<IJudge0Service>();
            var fileService = new Mock<IFileService>();

            var svc = new CorLessonPartService(
                repoStuCodeSubmission.Object,
                repoStuQuizResult.Object,
                repoStuTheoryCompletion.Object,
                repoStuVideoProgress.Object,
                repoLessonPart.Object,
                repoLessonPartTheory.Object,
                repoLessonPartVideo.Object,
                repoLesson.Object,
                repoCourseModule.Object,
                repoLessonPartQuiz.Object,
                repoLessonPartQuizOption.Object,
                repoStuQuizResultOption.Object,
                repoLessonPartCode.Object,
                repoLessonPartCodeTestCase.Object,
                repoLanguage.Object,
                mapper.Object,
                currentUser.Object,
                enrollmentService.Object,
                judge0Service.Object,
                fileService.Object);

            return new FullLessonPartServiceMocks(
                svc,
                repoLessonPart,
                repoLesson,
                repoCourseModule,
                repoLessonPartTheory,
                repoStuTheoryCompletion,
                enrollmentService,
                currentUser,
                mapper);
        }
    }

    internal record FullLessonPartServiceMocks(
        CorLessonPartService Service,
        Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo,
        Mock<IBaseRepository<Mst_Lesson>> LessonRepo,
        Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo,
        Mock<IBaseRepository<Cor_LessonPartTheory>> TheoryRepo,
        Mock<IBaseRepository<Stu_TheoryCompletion>> TheoryCompletionRepo,
        Mock<IStuCourseEnrollmentService> EnrollmentService,
        Mock<ICurrentUserService> CurrentUser,
        Mock<IMapper> Mapper);
}

