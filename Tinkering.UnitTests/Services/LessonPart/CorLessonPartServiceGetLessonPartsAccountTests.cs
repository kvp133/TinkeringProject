using System.Collections.Generic;
using System.Linq;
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
    public class CorLessonPartServiceGetLessonPartsAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Lesson not found → error")]
        public async Task GetLessonPartsByLesson_UTCID01_NotFound()
        {
            var mocks = LessonPartServiceTestHelper.Create();
            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "10"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Lesson?)null);

            var response = await mocks.Service.GetCorLessonPartByLessonIdAsync(10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID02 - Success → returns grouped lesson parts")]
        public async Task GetLessonPartsByLesson_UTCID02_Success()
        {
            var mocks = LessonPartServiceTestHelper.Create();

            var lesson = new Mst_Lesson { LessonID = 10, ModuleID = 1 };
            var module = new Mst_CourseModule { CourseModuleID = 1, CourseID = 100 };
            var course = new Mst_Course { CourseID = 100 };

            mocks.LessonRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "10"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lesson);
            mocks.ModuleRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == lesson.ModuleID.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(module);
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == module.CourseID.ToString()), It.IsAny<CancellationToken>()))
                .ReturnsAsync(course);

            var parts = new List<Cor_LessonPart>
            {
                new Cor_LessonPart
                {
                    LessonPartId = 1,
                    LessonId = 10,
                    OrderIdx = 0,
                    Title = "Video",
                    Type = Cor_LessonPart.LessonPartType.Video,
                    Video = new Cor_LessonPartVideo { LessonPartVideoId = 11, VideoId = 201 }
                },
                new Cor_LessonPart
                {
                    LessonPartId = 2,
                    LessonId = 10,
                    OrderIdx = 1,
                    Title = "Theory",
                    Type = Cor_LessonPart.LessonPartType.Theory,
                    Theory = new Cor_LessonPartTheory { LessonPartTheoryId = 21, FileId = 301 }
                }
            };

            // Setup Query() to return TestAsyncEnumerable for both calls (initial query and query with Include)
            mocks.LessonPartRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Cor_LessonPart>(parts));

            // Setup mapper to return DTOs
            mocks.Mapper.Setup(m => m.Map<List<CorLessonPartDto>>(It.IsAny<List<Cor_LessonPart>>()))
                .Returns((List<Cor_LessonPart> source) => source.Select(p => new CorLessonPartDto
                {
                    LessonPartId = p.LessonPartId,
                    LessonId = p.LessonId,
                    OrderIdx = p.OrderIdx,
                    Title = p.Title,
                    Type = (LessonPartType)(int)p.Type
                }).ToList());

            // Setup CurrentUser
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");

            // Setup all the student progress repositories to return empty lists
            mocks.TheoryCompletionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_TheoryCompletion>(new List<Stu_TheoryCompletion>()));
            mocks.VideoProgressRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_VideoProgress>(new List<Stu_VideoProgress>()));
            mocks.QuizResultRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_QuizResult>(new List<Stu_QuizResult>()));
            mocks.CodeSubmissionRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CodeSubmission>(new List<Stu_CodeSubmission>()));

            var response = await mocks.Service.GetCorLessonPartByLessonIdAsync(10, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Count.Should().Be(2);
        }
    }
}

