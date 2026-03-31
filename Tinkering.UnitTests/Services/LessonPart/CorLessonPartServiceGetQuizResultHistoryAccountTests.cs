using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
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
    /// UT-GetQuizResultHistory: Matrix-based tests for CorLessonPartService.GetQuizResultHistoryAsync.
    /// </summary>
    public class CorLessonPartServiceGetQuizResultHistoryAccountTests
    {
        private const long ValidLessonPartId = 200L;
        private const long ValidLessonId = 300L;
        private const long ValidModuleId = 400L;
        private const long ValidCourseId = 500L;
        private const string ValidUserId = "user-1";
        private const long ValidQuizId = 100L;

        private static FullQuizHistoryMocks CreateFullMocks()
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

            return new FullQuizHistoryMocks(
                svc,
                repoLessonPart,
                repoLesson,
                repoCourseModule,
                repoLessonPartQuiz,
                repoStuQuizResult,
                enrollmentService,
                currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal - Success with quiz results → returns history")]
        public async Task GetQuizResultHistory_UTCID01_Success()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId,
                Type = Cor_LessonPart.LessonPartType.Quiz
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
            var question = new Cor_LessonPartQuiz
            {
                LessonPartQuizId = ValidQuizId,
                LessonPartId = ValidLessonPartId,
                QuestionText = "Test Question",
                AllowMultiple = false,
                Options = new List<Cor_LessonPartQuizOption>
                {
                    new()
                    {
                        OptionId = 1,
                        OptionText = "Option 1",
                        IsCorrect = true,
                        OrderIdx = 0
                    }
                }
            };
            var quizResult = new Stu_QuizResult
            {
                QuizResultId = 1,
                LessonPartQuizId = ValidQuizId,
                UserId = ValidUserId,
                IsCorrect = true,
                CreateDTime = DateTime.UtcNow,
                SelectedOptions = new List<Stu_QuizResultOption>
                {
                    new()
                    {
                        OptionId = 1,
                        QuizResultId = 1
                    }
                }
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.QuizRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuiz>(new List<Cor_LessonPartQuiz> { question }));
            mocks.QuizResultRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult> { quizResult }));

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.TotalQuestions.Should().Be(1);
            result.Data.Score.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - User not logged in → error(401)")]
        public async Task GetQuizResultHistory_UTCID02_UserNotLoggedIn()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Lesson part not found → error(404)")]
        public async Task GetQuizResultHistory_UTCID03_LessonPartNotFound()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync((Cor_LessonPart?)null);

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Lesson part not Quiz type → error(400)")]
        public async Task GetQuizResultHistory_UTCID04_NotQuizType()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId,
                Type = Cor_LessonPart.LessonPartType.Theory
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("không phải là Quiz");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - User not enrolled → error(403)")]
        public async Task GetQuizResultHistory_UTCID05_UserNotEnrolled()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId,
                Type = Cor_LessonPart.LessonPartType.Quiz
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
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(403);
            result.Message.Should().Contain("đăng ký");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - No questions → error(404)")]
        public async Task GetQuizResultHistory_UTCID06_NoQuestions()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId,
                Type = Cor_LessonPart.LessonPartType.Quiz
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
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.QuizRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuiz>(new List<Cor_LessonPartQuiz>()));

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không có câu hỏi");
        }

        [Fact(DisplayName = "UTCID07 - Abnormal - No quiz results → error(404)")]
        public async Task GetQuizResultHistory_UTCID07_NoQuizResults()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var lessonPart = new Cor_LessonPart
            {
                LessonPartId = ValidLessonPartId,
                LessonId = ValidLessonId,
                Type = Cor_LessonPart.LessonPartType.Quiz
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
            var question = new Cor_LessonPartQuiz
            {
                LessonPartQuizId = ValidQuizId,
                LessonPartId = ValidLessonPartId,
                QuestionText = "Test Question"
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.QuizRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuiz>(new List<Cor_LessonPartQuiz> { question }));
            mocks.QuizResultRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("Chưa có lịch sử làm bài quiz này");
        }

        [Fact(DisplayName = "UTCID08 - Boundary - lessonPartId = 0 → lesson part not found")]
        public async Task GetQuizResultHistory_UTCID08_ZeroLessonPartId()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).ReturnsAsync((Cor_LessonPart?)null);

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(0, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID09 - Exception - Database failure → error(500)")]
        public async Task GetQuizResultHistory_UTCID09_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var result = await mocks.Service.GetQuizResultHistoryAsync(ValidLessonPartId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }
    }

    internal record FullQuizHistoryMocks(
        CorLessonPartService Service,
        Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo,
        Mock<IBaseRepository<Mst_Lesson>> LessonRepo,
        Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo,
        Mock<IBaseRepository<Cor_LessonPartQuiz>> QuizRepo,
        Mock<IBaseRepository<Stu_QuizResult>> QuizResultRepo,
        Mock<IStuCourseEnrollmentService> EnrollmentService,
        Mock<ICurrentUserService> CurrentUser);
}

