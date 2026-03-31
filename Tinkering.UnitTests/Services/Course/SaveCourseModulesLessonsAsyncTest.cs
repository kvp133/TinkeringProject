using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-SaveCourseModulesLessons: MstCourseService.SaveCourseModulesLessonsAsync comprehensive tests
    /// </summary>
    public class SaveCourseModulesLessonsAsyncTest
    {
        [Fact(DisplayName = "UTCID01 - Abnormal: Missing modules/lessons → validation errors")]
        public async Task SaveCourseModules_UTCID01_NoModulesLessons()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            var request = new SaveCourseModulesLessonsRequest
            {
                CourseId = 1,
                CourseModules = new List<SaveCourseModuleRequest>(),
                Lessons = new List<SaveLessonRequest>()
            };

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("Phải có ít nhất 1 module"));
            response.Errors.Should().Contain(e => e.Contains("Phải có ít nhất 1 lesson"));
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Course not found → validation error")]
        public async Task SaveCourseModules_UTCID02_CourseNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var request = CreateValidRequest();

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("Khóa học không tồn tại"));
        }

        [Fact(DisplayName = "UTCID03 - Normal: Draft course with valid modules/lessons → success")]
        public async Task SaveCourseModules_UTCID03_Success()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            mocks.CourseRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mocks.CourseRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mocks.CourseRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Existing modules/lessons empty
            mocks.ModuleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_CourseModule>());

            mocks.ModuleRepo.Setup(r => r.AddAsync(It.IsAny<Mst_CourseModule>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_CourseModule module, CancellationToken _) =>
                {
                    module.CourseModuleID = 10;
                    return module;
                });

            mocks.ModuleRepo.Setup(r => r.UpdateAsync(It.IsAny<Mst_CourseModule>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_CourseModule module, CancellationToken _) => module);

            mocks.ModuleRepo.Setup(r => r.RemoveAsync(It.IsAny<Mst_CourseModule>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mocks.LessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_Lesson>());

            mocks.LessonRepo.Setup(r => r.AddAsync(It.IsAny<Mst_Lesson>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Lesson lesson, CancellationToken _) =>
                {
                    lesson.LessonID = 100;
                    return lesson;
                });

            mocks.LessonRepo.Setup(r => r.RemoveAsync(It.IsAny<Mst_Lesson>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Modules.Should().HaveCount(1);
            response.Data.Lessons.Should().HaveCount(1);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Course status not Draft → validation error")]
        public async Task SaveCourseModules_UTCID04_CourseNotDraft()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Pending });

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("Chỉ có thể chỉnh sửa khóa học ở trạng thái Draft") || e.Contains("Draft hoặc Rejected"));
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Duplicate TempModuleId → validation error")]
        public async Task SaveCourseModules_UTCID05_DuplicateTempModuleId()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            var request = CreateValidRequest();
            request.CourseModules.Add(new SaveCourseModuleRequest
            {
                TempModuleId = "module-1", // Duplicate
                CourseModuleTitle = "Module 2",
                OrderIdx = 1
            });

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("TempModuleId không được trùng lặp"));
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Empty TempModuleId → validation error")]
        public async Task SaveCourseModules_UTCID06_EmptyTempModuleId()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            var request = CreateValidRequest();
            request.CourseModules[0].TempModuleId = " ";

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("TempModuleId"));
        }

        [Fact(DisplayName = "UTCID07 - Abnormal: Module title too long → validation error")]
        public async Task SaveCourseModules_UTCID07_ModuleTitleTooLong()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            var request = CreateValidRequest();
            request.CourseModules[0].CourseModuleTitle = new string('a', 201); // 201 chars

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("Tên module không được vượt quá 200 ký tự"));
        }

        [Fact(DisplayName = "UTCID08 - Abnormal: Module OrderIdx negative → validation error")]
        public async Task SaveCourseModules_UTCID08_NegativeOrderIdx()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            var request = CreateValidRequest();
            request.CourseModules[0].OrderIdx = -1;

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("Thứ tự module không được âm"));
        }

        [Fact(DisplayName = "UTCID09 - Abnormal: Lesson references non-existent module → validation error")]
        public async Task SaveCourseModules_UTCID09_LessonInvalidModule()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "1"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1, Status = Mst_Course.CourseStatus.Draft });

            var request = CreateValidRequest();
            request.Lessons[0].TempModuleId = "non-existent-module";

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.Errors.Should().Contain(e => e.Contains("TempModuleId") && e.Contains("không tồn tại"));
        }

        [Fact(DisplayName = "UTCID10 - Exception: Database transaction fails → 500")]
        public async Task SaveCourseModules_UTCID10_TransactionFails()
        {
            var mocks = CourseServiceTestHelper.Create();

            mocks.CourseRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Database connection failed"));

            var response = await mocks.Service.SaveCourseModulesLessonsAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi");
        }

        private static SaveCourseModulesLessonsRequest CreateValidRequest() => new SaveCourseModulesLessonsRequest
        {
            CourseId = 1,
            CourseModules = new List<SaveCourseModuleRequest>
            {
                new SaveCourseModuleRequest
                {
                    TempModuleId = "module-1",
                    CourseModuleTitle = "Module 1",
                    OrderIdx = 0
                }
            },
            Lessons = new List<SaveLessonRequest>
            {
                new SaveLessonRequest
                {
                    TempLessonId = "lesson-1",
                    TempModuleId = "module-1",
                    LessonTitle = "Lesson 1",
                    OrderIdx = 0,
                    LayoutType = "video",
                    Description = "Desc"
                }
            }
        };

        private static void SetupTransactions(CourseServiceTestHelper mocks)
        {
            mocks.CourseRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            mocks.CourseRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            mocks.CourseRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
        }
    }
}
