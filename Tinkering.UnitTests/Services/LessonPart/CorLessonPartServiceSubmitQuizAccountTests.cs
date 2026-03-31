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
    /// UT-SubmitQuiz: Matrix-based tests for CorLessonPartService.SubmitQuizAsync.
    /// </summary>
    public class CorLessonPartServiceSubmitQuizAccountTests
    {
        private const long ValidLessonPartId = 200L;
        private const long ValidLessonId = 300L;
        private const long ValidModuleId = 400L;
        private const long ValidCourseId = 500L;
        private const string ValidUserId = "user-1";
        private const long ValidQuizId = 100L;
        private const long ValidOptionId = 1L;

        private static FullQuizSubmitMocks CreateFullMocks()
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

            return new FullQuizSubmitMocks(
                svc,
                repoLessonPart,
                repoLesson,
                repoCourseModule,
                repoLessonPartQuiz,
                repoLessonPartQuizOption,
                repoStuQuizResult,
                repoStuQuizResultOption,
                enrollmentService,
                currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal - Submit quiz with all correct answers → pass")]
        public async Task SubmitQuiz_UTCID01_AllCorrectPass()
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
                AllowMultiple = false
            };
            var correctOption = new Cor_LessonPartQuizOption
            {
                OptionId = ValidOptionId,
                LessonPartQuizId = ValidQuizId,
                OptionText = "Correct Answer",
                IsCorrect = true,
                OrderIdx = 0
            };
            var quizResult = new Stu_QuizResult
            {
                QuizResultId = 1,
                LessonPartQuizId = ValidQuizId,
                UserId = ValidUserId,
                AttemptNumber = 1,
                IsCorrect = true,
                TotalCorrectOptions = 1,
                TotalSelectedOptions = 1
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.QuizRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuiz>(new List<Cor_LessonPartQuiz> { question }));
            mocks.OptionRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuizOption>(new List<Cor_LessonPartQuizOption> { correctOption }));
            mocks.QuizResultRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.QuizResultRepo.Setup(r => r.AddAsync(It.IsAny<Stu_QuizResult>(), It.IsAny<CancellationToken>())).ReturnsAsync(quizResult);
            mocks.QuizResultOptionRepo.Setup(r => r.AddAsync(It.IsAny<Stu_QuizResultOption>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_QuizResultOption o, CancellationToken _) => o);

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>
                {
                    new()
                    {
                        LessonPartQuizId = ValidQuizId,
                        OptionIds = new List<long> { ValidOptionId }
                    }
                }
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Score.Should().Be(1);
            result.Data.TotalQuestions.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Submit quiz with incorrect answers → error")]
        public async Task SubmitQuiz_UTCID02_IncorrectFail()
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
                AllowMultiple = false
            };
            var correctOption = new Cor_LessonPartQuizOption
            {
                OptionId = ValidOptionId,
                LessonPartQuizId = ValidQuizId,
                OptionText = "Correct Answer",
                IsCorrect = true,
                OrderIdx = 0
            };
            var incorrectOption = new Cor_LessonPartQuizOption
            {
                OptionId = 2L,
                LessonPartQuizId = ValidQuizId,
                OptionText = "Incorrect Answer",
                IsCorrect = false,
                OrderIdx = 1
            };
            var quizResult = new Stu_QuizResult
            {
                QuizResultId = 1,
                LessonPartQuizId = ValidQuizId,
                UserId = ValidUserId,
                AttemptNumber = 1,
                IsCorrect = false,
                TotalCorrectOptions = 1,
                TotalSelectedOptions = 1
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.QuizRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuiz>(new List<Cor_LessonPartQuiz> { question }));
            mocks.OptionRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartQuizOption>(new List<Cor_LessonPartQuizOption> { correctOption, incorrectOption }));
            mocks.QuizResultRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.QuizResultRepo.Setup(r => r.AddAsync(It.IsAny<Stu_QuizResult>(), It.IsAny<CancellationToken>())).ReturnsAsync(quizResult);
            mocks.QuizResultOptionRepo.Setup(r => r.AddAsync(It.IsAny<Stu_QuizResultOption>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_QuizResultOption o, CancellationToken _) => o);

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>
                {
                    new()
                    {
                        LessonPartQuizId = ValidQuizId,
                        OptionIds = new List<long> { 2L } // Incorrect option
                    }
                }
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Data.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - User not logged in → error(401)")]
        public async Task SubmitQuiz_UTCID03_UserNotLoggedIn()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Lesson part not found → error(400)")]
        public async Task SubmitQuiz_UTCID04_LessonPartNotFound()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync((Cor_LessonPart?)null);

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Lesson part not Quiz type → error(400)")]
        public async Task SubmitQuiz_UTCID05_NotQuizType()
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

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - User not enrolled → error(400)")]
        public async Task SubmitQuiz_UTCID06_UserNotEnrolled()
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

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID07 - Abnormal - No questions → error(400)")]
        public async Task SubmitQuiz_UTCID07_NoQuestions()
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

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Phải có ít nhất 1 câu hỏi");
        }

        [Fact(DisplayName = "UTCID08 - Boundary - lessonPartId = 0 → error(400)")]
        public async Task SubmitQuiz_UTCID08_ZeroLessonPartId()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);

            var request = new StuQuizResultRequest
            {
                LessonPartId = 0,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("không hợp lệ");
        }

        [Fact(DisplayName = "UTCID09 - Boundary - Empty questions list → error(400)")]
        public async Task SubmitQuiz_UTCID09_EmptyQuestions()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>()
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("ít nhất 1 câu hỏi");
        }

        [Fact(DisplayName = "UTCID10 - Exception - Database failure → error(500)")]
        public async Task SubmitQuiz_UTCID10_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var request = new StuQuizResultRequest
            {
                LessonPartId = ValidLessonPartId,
                Questions = new List<QuizQuestionAnswer>
                {
                    new()
                    {
                        LessonPartQuizId = ValidQuizId,
                        OptionIds = new List<long> { ValidOptionId }
                    }
                }
            };

            // ACT
            var result = await mocks.Service.SubmitQuizAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }
    }

    internal record FullQuizSubmitMocks(
        CorLessonPartService Service,
        Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo,
        Mock<IBaseRepository<Mst_Lesson>> LessonRepo,
        Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo,
        Mock<IBaseRepository<Cor_LessonPartQuiz>> QuizRepo,
        Mock<IBaseRepository<Cor_LessonPartQuizOption>> OptionRepo,
        Mock<IBaseRepository<Stu_QuizResult>> QuizResultRepo,
        Mock<IBaseRepository<Stu_QuizResultOption>> QuizResultOptionRepo,
        Mock<IStuCourseEnrollmentService> EnrollmentService,
        Mock<ICurrentUserService> CurrentUser);
}

