using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.UnitTests.TestUtilities;
using Xunit;
using IMapper = AutoMapper.IMapper;

namespace Tinkering.UnitTests.Services.LessonPart
{
    /// <summary>
    /// UT-GetCodeSubmissionHistory: Matrix-based tests for CorLessonPartService.GetCodeSubmissionHistoryAsync.
    /// </summary>
    public class CorLessonPartServiceGetCodeSubmissionHistoryAccountTests
    {
        private const long ValidLessonPartCodeId = 100L;
        private const long ValidLessonPartId = 200L;
        private const long ValidLessonId = 300L;
        private const long ValidModuleId = 400L;
        private const long ValidCourseId = 500L;
        private const string ValidUserId = "user-1";

        private static FullCodeHistoryMocks CreateFullMocks()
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

            return new FullCodeHistoryMocks(
                svc,
                repoLessonPart,
                repoLesson,
                repoCourseModule,
                repoLessonPartCode,
                repoLessonPartCodeTestCase,
                repoStuCodeSubmission,
                enrollmentService,
                currentUser,
                mapper);
        }

        [Fact(DisplayName = "UTCID01 - Normal - Success with submissions → returns history")]
        public async Task GetCodeSubmissionHistory_UTCID01_SuccessWithSubmissions()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = "python"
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
            var submissions = new List<Stu_CodeSubmission>
            {
                new()
                {
                    CodeSubmissionId = 1,
                    LessonPartCodeId = ValidLessonPartCodeId,
                    UserId = ValidUserId,
                    Language = "python",
                    SourceCode = "print('hello')",
                    IsSuccess = true,
                    CreateDTime = DateTime.UtcNow
                }
            };
            var submissionDto = new StuCodeSubmissionDto
            {
                CodeSubmissionId = 1,
                LessonPartCodeId = ValidLessonPartCodeId,
                UserId = ValidUserId,
                Language = "python",
                SourceCode = "print('hello')",
                IsSuccess = true
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode> { lessonPartCode });
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.TestCaseRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCodeTestCase>(new List<Cor_LessonPartCodeTestCase>()));
            mocks.SubmissionRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(submissions));
            mocks.Mapper.Setup(m => m.Map<StuCodeSubmissionDto>(It.IsAny<Stu_CodeSubmission>())).Returns(submissionDto);

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(ValidLessonPartCodeId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCount(1);
        }

        [Fact(DisplayName = "UTCID02 - Normal - Success with empty submissions → returns empty list")]
        public async Task GetCodeSubmissionHistory_UTCID02_EmptySubmissions()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = "python"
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
            mocks.CodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode> { lessonPartCode });
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.TestCaseRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCodeTestCase>(new List<Cor_LessonPartCodeTestCase>()));
            mocks.SubmissionRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(ValidLessonPartCodeId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - User not logged in → error(401)")]
        public async Task GetCodeSubmissionHistory_UTCID03_UserNotLoggedIn()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(ValidLessonPartCodeId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Lesson part code not found → error(404)")]
        public async Task GetCodeSubmissionHistory_UTCID04_CodeNotFound()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode>());

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(ValidLessonPartCodeId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - User not enrolled → error(403)")]
        public async Task GetCodeSubmissionHistory_UTCID05_UserNotEnrolled()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = "python"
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
            mocks.CodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode> { lessonPartCode });
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(ValidLessonPartCodeId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(403);
            result.Message.Should().Contain("đăng ký");
        }

        [Fact(DisplayName = "UTCID06 - Boundary - lessonPartCodeId = 0 → code not found")]
        public async Task GetCodeSubmissionHistory_UTCID06_ZeroCodeId()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode>());

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(0, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Exception - Database failure → error(500)")]
        public async Task GetCodeSubmissionHistory_UTCID07_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var result = await mocks.Service.GetCodeSubmissionHistoryAsync(ValidLessonPartCodeId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }
    }

    internal record FullCodeHistoryMocks(
        CorLessonPartService Service,
        Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo,
        Mock<IBaseRepository<Mst_Lesson>> LessonRepo,
        Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo,
        Mock<IBaseRepository<Cor_LessonPartCode>> CodeRepo,
        Mock<IBaseRepository<Cor_LessonPartCodeTestCase>> TestCaseRepo,
        Mock<IBaseRepository<Stu_CodeSubmission>> SubmissionRepo,
        Mock<IStuCourseEnrollmentService> EnrollmentService,
        Mock<ICurrentUserService> CurrentUser,
        Mock<IMapper> Mapper);
}

