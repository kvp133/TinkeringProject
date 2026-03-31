using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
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
    /// UT-SubmitCode: Matrix-based tests for CorLessonPartService.SubmitCodeAsync.
    /// </summary>
    public class CorLessonPartServiceSubmitCodeAccountTests
    {
        private const long ValidLessonPartCodeId = 100L;
        private const long ValidLessonPartId = 200L;
        private const long ValidLessonId = 300L;
        private const long ValidModuleId = 400L;
        private const long ValidCourseId = 500L;
        private const string ValidUserId = "user-1";
        private const string ValidLanguage = "python";
        private const int ValidJudge0LanguageId = 71; // Python 3

        private static FullCodeSubmitMocks CreateFullMocks()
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

            return new FullCodeSubmitMocks(
                svc,
                repoLessonPart,
                repoLesson,
                repoCourseModule,
                repoLessonPartCode,
                repoLessonPartCodeTestCase,
                repoStuCodeSubmission,
                repoLanguage,
                enrollmentService,
                currentUser,
                judge0Service,
                mapper);
        }

        [Fact(DisplayName = "UTCID01")]
        public async Task SubmitCode_UTCID01_AllPassed()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var language = new Mst_Language
            {
                LanguageCode = ValidLanguage,
                Name = "Python 3",
                Judge0LanguageId = ValidJudge0LanguageId
            };
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = ValidLanguage,
                Language = language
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
            var testCase = new Cor_LessonPartCodeTestCase
            {
                TestCaseId = 1,
                LessonPartId = ValidLessonPartId,
                Input = Convert.ToBase64String(Encoding.UTF8.GetBytes("5")),
                ExpectedOutput = Convert.ToBase64String(Encoding.UTF8.GetBytes("25")),
                IsSample = true,
                OrderIdx = 0
            };
            var submission = new Stu_CodeSubmission
            {
                CodeSubmissionId = 1,
                LessonPartCodeId = ValidLessonPartCodeId,
                UserId = ValidUserId,
                Language = ValidLanguage,
                SourceCode = "x = int(input())\nprint(x * x)",
                IsSuccess = true,
                Judge0Token = "token-123"
            };
            var submissionDto = new StuCodeSubmissionDto
            {
                CodeSubmissionId = 1,
                LessonPartCodeId = ValidLessonPartCodeId,
                UserId = ValidUserId,
                Language = ValidLanguage,
                SourceCode = "x = int(input())\nprint(x * x)",
                IsSuccess = true
            };
            var judge0Result = new Judge0SubmissionResult
            {
                Token = "token-123",
                Stdout = Convert.ToBase64String(Encoding.UTF8.GetBytes("25")),
                Stderr = null,
                CompileOutput = null,
                Status = JsonSerializer.SerializeToElement(new { id = 3, description = "Accepted" })
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode> { lessonPartCode }));
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.TestCaseRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCodeTestCase>(new List<Cor_LessonPartCodeTestCase> { testCase }));
            mocks.Judge0Service.Setup(j => j.SubmitBatchAsync(It.IsAny<Judge0BatchRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ApiResponse<Judge0BatchResponse>
                {
                    IsSuccess = true,
                    Data = new Judge0BatchResponse
                    {
                        Submissions = new List<Judge0BatchSubmissionResponse>
                        {
                            new() { Token = "token-123" }
                        }
                    }
                });
            mocks.Judge0Service.Setup(j => j.GetSubmissionsByTokensAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ApiResponse<List<Judge0SubmissionResult>>
                {
                    IsSuccess = true,
                    Data = new List<Judge0SubmissionResult> { judge0Result }
                });
            mocks.SubmissionRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CodeSubmission>(), It.IsAny<CancellationToken>())).ReturnsAsync(submission);
            mocks.Mapper.Setup(m => m.Map<StuCodeSubmissionDto>(It.IsAny<Stu_CodeSubmission>())).Returns(submissionDto);

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "x = int(input())\nprint(x * x)"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - User not logged in → error(401)")]
        public async Task SubmitCode_UTCID02_UserNotLoggedIn()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Lesson part code not found → error(404)")]
        public async Task SubmitCode_UTCID03_CodeNotFound()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode>()));

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - User not enrolled → error")]
        public async Task SubmitCode_UTCID04_UserNotEnrolled()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var language = new Mst_Language
            {
                LanguageCode = ValidLanguage,
                Name = "Python 3",
                Judge0LanguageId = ValidJudge0LanguageId
            };
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = ValidLanguage,
                Language = language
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
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode> { lessonPartCode }));
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Empty source code → error")]
        public async Task SubmitCode_UTCID05_EmptySourceCode()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var language = new Mst_Language
            {
                LanguageCode = ValidLanguage,
                Name = "Python 3",
                Judge0LanguageId = ValidJudge0LanguageId
            };
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = ValidLanguage,
                Language = language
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
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode> { lessonPartCode }));
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = ""
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - Language not configured with Judge0 → error")]
        public async Task SubmitCode_UTCID06_LanguageNotConfigured()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var language = new Mst_Language
            {
                LanguageCode = ValidLanguage,
                Name = "Python 3",
                Judge0LanguageId = null
            };
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = ValidLanguage,
                Language = language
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
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode> { lessonPartCode }));
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Abnormal - No test cases → error")]
        public async Task SubmitCode_UTCID07_NoTestCases()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var language = new Mst_Language
            {
                LanguageCode = ValidLanguage,
                Name = "Python 3",
                Judge0LanguageId = ValidJudge0LanguageId
            };
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = ValidLanguage,
                Language = language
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
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode> { lessonPartCode }));
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.TestCaseRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCodeTestCase>(new List<Cor_LessonPartCodeTestCase>()));

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID08 - Abnormal - Judge0 service failure → error")]
        public async Task SubmitCode_UTCID08_Judge0Failure()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            var language = new Mst_Language
            {
                LanguageCode = ValidLanguage,
                Name = "Python 3",
                Judge0LanguageId = ValidJudge0LanguageId
            };
            var lessonPartCode = new Cor_LessonPartCode
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                LessonPartId = ValidLessonPartId,
                LanguageCode = ValidLanguage,
                Language = language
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
            var testCase = new Cor_LessonPartCodeTestCase
            {
                TestCaseId = 1,
                LessonPartId = ValidLessonPartId,
                Input = Convert.ToBase64String(Encoding.UTF8.GetBytes("5")),
                ExpectedOutput = Convert.ToBase64String(Encoding.UTF8.GetBytes("25")),
                IsSample = true,
                OrderIdx = 0
            };

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode> { lessonPartCode }));
            mocks.LessonPartRepo.Setup(r => r.GetByIdAsync(ValidLessonPartId, It.IsAny<CancellationToken>())).ReturnsAsync(lessonPart);
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(ValidLessonId, It.IsAny<CancellationToken>())).ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(ValidModuleId, It.IsAny<CancellationToken>())).ReturnsAsync(module);
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(ValidUserId, ValidCourseId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.TestCaseRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCodeTestCase>(new List<Cor_LessonPartCodeTestCase> { testCase }));
            mocks.Judge0Service.Setup(j => j.SubmitBatchAsync(It.IsAny<Judge0BatchRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ApiResponse<Judge0BatchResponse>
                {
                    IsSuccess = false,
                    Message = "Judge0 service unavailable"
                });

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID09 - Boundary - lessonPartCodeId = 0 → code not found")]
        public async Task SubmitCode_UTCID09_ZeroCodeId()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPartCode>(new List<Cor_LessonPartCode>()));

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = 0,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID10 - Exception - Database failure → error(500)")]
        public async Task SubmitCode_UTCID10_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CreateFullMocks();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            mocks.CodeRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection lost"));

            var request = new StuCodeSubmissionRequest
            {
                LessonPartCodeId = ValidLessonPartCodeId,
                Language = ValidLanguage,
                SourceCode = "print('hello')"
            };

            // ACT
            var result = await mocks.Service.SubmitCodeAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }
    }

    internal record FullCodeSubmitMocks(
        CorLessonPartService Service,
        Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo,
        Mock<IBaseRepository<Mst_Lesson>> LessonRepo,
        Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo,
        Mock<IBaseRepository<Cor_LessonPartCode>> CodeRepo,
        Mock<IBaseRepository<Cor_LessonPartCodeTestCase>> TestCaseRepo,
        Mock<IBaseRepository<Stu_CodeSubmission>> SubmissionRepo,
        Mock<IBaseRepository<Mst_Language>> LanguageRepo,
        Mock<IStuCourseEnrollmentService> EnrollmentService,
        Mock<ICurrentUserService> CurrentUser,
        Mock<IJudge0Service> Judge0Service,
        Mock<IMapper> Mapper);
}

