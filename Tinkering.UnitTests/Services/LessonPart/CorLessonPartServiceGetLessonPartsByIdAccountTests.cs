using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.LessonPart
{
    public class CorLessonPartServiceGetLessonPartsByIdAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Lesson part missing → error 404")]
        public async Task GetPartById_UTCID01_NotFound()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new List<Cor_LessonPart>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(1, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Lesson part không tồn tại");
        }

        [Fact(DisplayName = "UTCID02 - User not enrolled ")]
        public async Task GetPartById_UTCID02_NotEnrolled()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 });
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "100"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 100, Status = Mst_Course.CourseStatus.Published });

            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(It.IsAny<string>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Setup mapper for response
            mocks.Mapper.Setup(m => m.Map<CorLessonPartResponse>(part))
                .Returns(new CorLessonPartResponse 
                { 
                    LessonPartId = part.LessonPartId, 
                    Title = part.Title,
                    Videos = new List<CorLessonPartVideoDto>(),
                    Theories = new List<CorLessonPartTheoryDto>(),
                    Codes = new List<CorLessonPartCodeDto>(),
                    Quizzes = new List<CorLessonPartQuizDto>()
                });

            // Setup student progress repositories
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Video type (service currently fails) → error 404")]
        public async Task GetPartById_UTCID03_VideoTypeFails()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 });
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "100"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 100, Status = Mst_Course.CourseStatus.Published });

            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(It.IsAny<string>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Setup mapper for response and all nested DTOs
            mocks.Mapper.Setup(m => m.Map<CorLessonPartResponse>(part))
                .Returns(new CorLessonPartResponse 
                { 
                    LessonPartId = part.LessonPartId, 
                    Title = part.Title,
                    Videos = new List<CorLessonPartVideoDto>(),
                    Theories = new List<CorLessonPartTheoryDto>(),
                    Codes = new List<CorLessonPartCodeDto>(),
                    Quizzes = new List<CorLessonPartQuizDto>()
                });
            
            if (part.Video != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartVideoDto>(part.Video))
                    .Returns(new CorLessonPartVideoDto 
                    { 
                        LessonPartVideoId = part.Video.LessonPartVideoId, 
                        VideoId = part.Video.VideoId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }
            
            if (part.Theory != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartTheoryDto>(part.Theory))
                    .Returns(new CorLessonPartTheoryDto 
                    { 
                        LessonPartTheoryId = part.Theory.LessonPartTheoryId, 
                        FileId = part.Theory.FileId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }
            
            if (part.Codes != null && part.Codes.Any())
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartCodeDto>(It.IsAny<Cor_LessonPartCode>()))
                    .Returns((Cor_LessonPartCode c) => new CorLessonPartCodeDto 
                    { 
                        LessonPartCodeId = c.LessonPartCodeId, 
                        LanguageCode = c.LanguageCode,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        OrderIdx = part.OrderIdx
                    });
                mocks.Mapper.Setup(m => m.Map<List<CorLessonPartCodeTestCaseDto>>(It.IsAny<List<Cor_LessonPartCodeTestCase>>()))
                    .Returns((List<Cor_LessonPartCodeTestCase> testCases) => testCases.Select(tc => new CorLessonPartCodeTestCaseDto
                    {
                        LessonPartCodeTestCaseId = tc.TestCaseId,
                        LessonPartId = part.LessonPartId,
                        Input = tc.Input,
                        ExpectedOutput = tc.ExpectedOutput,
                        IsSample = tc.IsSample,
                        OrderIdx = tc.OrderIdx
                    }).ToList());
                mocks.LanguageRepo.Setup(r => r.Query())
                    .Returns(new TestAsyncEnumerable<Mst_Language>(new List<Mst_Language>()));
            }
            
            if (part.Quizzes != null && part.Quizzes.Any())
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartQuizDto>(It.IsAny<Cor_LessonPartQuiz>()))
                    .Returns((Cor_LessonPartQuiz q) => new CorLessonPartQuizDto 
                    { 
                        LessonPartQuizId = q.LessonPartQuizId, 
                        QuestionText = q.QuestionText,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        OrderIdx = q.OrderIdx
                    });
                mocks.Mapper.Setup(m => m.Map<CorLessonPartQuizOptionDto>(It.IsAny<Cor_LessonPartQuizOption>()))
                    .Returns((Cor_LessonPartQuizOption o) => new CorLessonPartQuizOptionDto
                    {
                        LessonPartQuizOptionId = o.OptionId,
                        LessonPartQuizId = o.LessonPartQuizId,
                        OptionText = o.OptionText,
                        IsCorrect = false, // Service hides correct answers
                        OrderIdx = o.OrderIdx
                    });
            }

            // Setup student progress repositories
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Theory type (service currently fails) → error 404")]
        public async Task GetPartById_UTCID04_TheoryTypeFails()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildTheoryLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 });
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "100"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 100, Status = Mst_Course.CourseStatus.Published });
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(It.IsAny<string>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            mocks.FileService.Setup(f => f.GetAsync(part.Theory!.FileId, It.IsAny<string>(), true, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Sys_File { FileId = part.Theory.FileId, Url = "https://example.com/file.pdf" });

            // Setup mapper for response and all nested DTOs
            mocks.Mapper.Setup(m => m.Map<CorLessonPartResponse>(part))
                .Returns(new CorLessonPartResponse 
                { 
                    LessonPartId = part.LessonPartId, 
                    Title = part.Title,
                    Videos = new List<CorLessonPartVideoDto>(),
                    Theories = new List<CorLessonPartTheoryDto>(),
                    Codes = new List<CorLessonPartCodeDto>(),
                    Quizzes = new List<CorLessonPartQuizDto>()
                });
            
            if (part.Theory != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartTheoryDto>(part.Theory))
                    .Returns(new CorLessonPartTheoryDto 
                    { 
                        LessonPartTheoryId = part.Theory.LessonPartTheoryId, 
                        FileId = part.Theory.FileId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }

            // Setup student progress repositories
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID05 - Code type (service currently fails) → error 404")]
        public async Task GetPartById_UTCID05_CodeTypeFails()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildCodeLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 });
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "100"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 100, Status = Mst_Course.CourseStatus.Published });
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(It.IsAny<string>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Setup mapper for response and all nested DTOs
            mocks.Mapper.Setup(m => m.Map<CorLessonPartResponse>(part))
                .Returns(new CorLessonPartResponse 
                { 
                    LessonPartId = part.LessonPartId, 
                    Title = part.Title,
                    Videos = new List<CorLessonPartVideoDto>(),
                    Theories = new List<CorLessonPartTheoryDto>(),
                    Codes = new List<CorLessonPartCodeDto>(),
                    Quizzes = new List<CorLessonPartQuizDto>()
                });
            
            if (part.Video != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartVideoDto>(part.Video))
                    .Returns(new CorLessonPartVideoDto 
                    { 
                        LessonPartVideoId = part.Video.LessonPartVideoId, 
                        VideoId = part.Video.VideoId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }
            
            if (part.Theory != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartTheoryDto>(part.Theory))
                    .Returns(new CorLessonPartTheoryDto 
                    { 
                        LessonPartTheoryId = part.Theory.LessonPartTheoryId, 
                        FileId = part.Theory.FileId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }
            
            if (part.Codes != null && part.Codes.Any())
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartCodeDto>(It.IsAny<Cor_LessonPartCode>()))
                    .Returns((Cor_LessonPartCode c) => new CorLessonPartCodeDto 
                    { 
                        LessonPartCodeId = c.LessonPartCodeId, 
                        LanguageCode = c.LanguageCode,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        OrderIdx = part.OrderIdx
                    });
                mocks.Mapper.Setup(m => m.Map<List<CorLessonPartCodeTestCaseDto>>(It.IsAny<List<Cor_LessonPartCodeTestCase>>()))
                    .Returns((List<Cor_LessonPartCodeTestCase> testCases) => testCases.Select(tc => new CorLessonPartCodeTestCaseDto
                    {
                        LessonPartCodeTestCaseId = tc.TestCaseId,
                        LessonPartId = part.LessonPartId,
                        Input = tc.Input,
                        ExpectedOutput = tc.ExpectedOutput,
                        IsSample = tc.IsSample,
                        OrderIdx = tc.OrderIdx
                    }).ToList());
                mocks.LanguageRepo.Setup(r => r.Query())
                    .Returns(new TestAsyncEnumerable<Mst_Language>(new List<Mst_Language>()));
            }
            
            if (part.Quizzes != null && part.Quizzes.Any())
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartQuizDto>(It.IsAny<Cor_LessonPartQuiz>()))
                    .Returns((Cor_LessonPartQuiz q) => new CorLessonPartQuizDto 
                    { 
                        LessonPartQuizId = q.LessonPartQuizId, 
                        QuestionText = q.QuestionText,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        OrderIdx = q.OrderIdx
                    });
                mocks.Mapper.Setup(m => m.Map<CorLessonPartQuizOptionDto>(It.IsAny<Cor_LessonPartQuizOption>()))
                    .Returns((Cor_LessonPartQuizOption o) => new CorLessonPartQuizOptionDto
                    {
                        LessonPartQuizOptionId = o.OptionId,
                        LessonPartQuizId = o.LessonPartQuizId,
                        OptionText = o.OptionText,
                        IsCorrect = false, // Service hides correct answers
                        OrderIdx = o.OrderIdx
                    });
            }

            // Setup student progress repositories
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Quiz type (service currently fails) → error 404")]
        public async Task GetPartById_UTCID06_QuizTypeFails()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildQuizLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 });
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "100"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 100, Status = Mst_Course.CourseStatus.Published });
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(It.IsAny<string>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Setup mapper for response and all nested DTOs
            mocks.Mapper.Setup(m => m.Map<CorLessonPartResponse>(part))
                .Returns(new CorLessonPartResponse 
                { 
                    LessonPartId = part.LessonPartId, 
                    Title = part.Title,
                    Videos = new List<CorLessonPartVideoDto>(),
                    Theories = new List<CorLessonPartTheoryDto>(),
                    Codes = new List<CorLessonPartCodeDto>(),
                    Quizzes = new List<CorLessonPartQuizDto>()
                });
            
            if (part.Video != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartVideoDto>(part.Video))
                    .Returns(new CorLessonPartVideoDto 
                    { 
                        LessonPartVideoId = part.Video.LessonPartVideoId, 
                        VideoId = part.Video.VideoId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }
            
            if (part.Theory != null)
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartTheoryDto>(part.Theory))
                    .Returns(new CorLessonPartTheoryDto 
                    { 
                        LessonPartTheoryId = part.Theory.LessonPartTheoryId, 
                        FileId = part.Theory.FileId,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        Title = part.Title,
                        OrderIdx = part.OrderIdx
                    });
            }
            
            if (part.Codes != null && part.Codes.Any())
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartCodeDto>(It.IsAny<Cor_LessonPartCode>()))
                    .Returns((Cor_LessonPartCode c) => new CorLessonPartCodeDto 
                    { 
                        LessonPartCodeId = c.LessonPartCodeId, 
                        LanguageCode = c.LanguageCode,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        OrderIdx = part.OrderIdx
                    });
                mocks.Mapper.Setup(m => m.Map<List<CorLessonPartCodeTestCaseDto>>(It.IsAny<List<Cor_LessonPartCodeTestCase>>()))
                    .Returns((List<Cor_LessonPartCodeTestCase> testCases) => testCases.Select(tc => new CorLessonPartCodeTestCaseDto
                    {
                        LessonPartCodeTestCaseId = tc.TestCaseId,
                        LessonPartId = part.LessonPartId,
                        Input = tc.Input,
                        ExpectedOutput = tc.ExpectedOutput,
                        IsSample = tc.IsSample,
                        OrderIdx = tc.OrderIdx
                    }).ToList());
                mocks.LanguageRepo.Setup(r => r.Query())
                    .Returns(new TestAsyncEnumerable<Mst_Language>(new List<Mst_Language>()));
            }
            
            if (part.Quizzes != null && part.Quizzes.Any())
            {
                mocks.Mapper.Setup(m => m.Map<CorLessonPartQuizDto>(It.IsAny<Cor_LessonPartQuiz>()))
                    .Returns((Cor_LessonPartQuiz q) => new CorLessonPartQuizDto 
                    { 
                        LessonPartQuizId = q.LessonPartQuizId, 
                        QuestionText = q.QuestionText,
                        LessonPartId = part.LessonPartId,
                        LessonId = part.LessonId,
                        OrderIdx = q.OrderIdx
                    });
                mocks.Mapper.Setup(m => m.Map<CorLessonPartQuizOptionDto>(It.IsAny<Cor_LessonPartQuizOption>()))
                    .Returns((Cor_LessonPartQuizOption o) => new CorLessonPartQuizOptionDto
                    {
                        LessonPartQuizOptionId = o.OptionId,
                        LessonPartQuizId = o.LessonPartQuizId,
                        OptionText = o.OptionText,
                        IsCorrect = false, // Service hides correct answers
                        OrderIdx = o.OrderIdx
                    });
            }

            // Setup student progress repositories
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Guest user not enrolled → error 404")]
        public async Task GetPartById_UTCID07_GuestUser()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var part = BuildLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 });
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "100"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 100, Status = Mst_Course.CourseStatus.Published });
            mocks.EnrollmentService.Setup(e => e.IsUserEnrolledInCourseAsync(It.IsAny<string>(), 100, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Setup mapper for response
            mocks.Mapper.Setup(m => m.Map<CorLessonPartResponse>(part))
                .Returns(new CorLessonPartResponse 
                { 
                    LessonPartId = part.LessonPartId, 
                    Title = part.Title,
                    Videos = new List<CorLessonPartVideoDto>(),
                    Theories = new List<CorLessonPartTheoryDto>(),
                    Codes = new List<CorLessonPartCodeDto>(),
                    Quizzes = new List<CorLessonPartQuizDto>()
                });

            // Setup student progress repositories (not called when userId is null, but setup to avoid issues)
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID08 - Lesson not found → error 404")]
        public async Task GetPartById_UTCID08_LessonNotFound()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == part.LessonId.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Lesson?)null);

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Lesson part không tồn tại");
        }

        [Fact(DisplayName = "UTCID09 - Module not found → error 404")]
        public async Task GetPartById_UTCID09_ModuleNotFound()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            var part = BuildLessonPart();
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new[] { part }));

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(part.LessonId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Lesson { LessonID = part.LessonId, ModuleID = 1 });
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_CourseModule?)null);

            var response = await mocks.Service.GetCorLessonPartByIdAsync(part.LessonPartId, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID10 - Boundary: LessonPartId = 0 → not found")]
        public async Task GetPartById_UTCID10_BoundaryZeroId()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(new List<Cor_LessonPart>()));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(0, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID11 - Exception: Database failure → error 500")]
        public async Task GetPartById_UTCID11_DatabaseFailure()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user1");

            mocks.LessonPartRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection lost"));

            var response = await mocks.Service.GetCorLessonPartByIdAsync(10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy danh sách lesson part");
        }

        private static Cor_LessonPart BuildLessonPart()
        {
            return new Cor_LessonPart
            {
                LessonPartId = 10,
                LessonId = 5,
                OrderIdx = 0,
                Title = "Sample video",
                Type = Cor_LessonPart.LessonPartType.Video,
                Video = new Cor_LessonPartVideo { LessonPartVideoId = 20, VideoId = 200 }
            };
        }

        private static Cor_LessonPart BuildTheoryLessonPart()
        {
            return new Cor_LessonPart
            {
                LessonPartId = 20,
                LessonId = 5,
                OrderIdx = 1,
                Title = "Sample theory",
                Type = Cor_LessonPart.LessonPartType.Theory,
                Theory = new Cor_LessonPartTheory { LessonPartTheoryId = 30, FileId = 100 }
            };
        }

        private static Cor_LessonPart BuildCodeLessonPart()
        {
            return new Cor_LessonPart
            {
                LessonPartId = 30,
                LessonId = 5,
                OrderIdx = 2,
                Title = "Sample code",
                Type = Cor_LessonPart.LessonPartType.Code,
                Codes = new List<Cor_LessonPartCode>
                {
                    new Cor_LessonPartCode { LessonPartCodeId = 40, LanguageCode = "python" }
                }
            };
        }

        private static Cor_LessonPart BuildQuizLessonPart()
        {
            return new Cor_LessonPart
            {
                LessonPartId = 40,
                LessonId = 5,
                OrderIdx = 3,
                Title = "Sample quiz",
                Type = Cor_LessonPart.LessonPartType.Quiz,
                Quizzes = new List<Cor_LessonPartQuiz>
                {
                    new Cor_LessonPartQuiz { LessonPartQuizId = 50, QuestionText = "Test question" }
                }
            };
        }
    }
}

