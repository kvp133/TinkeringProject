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
    /// UT-DeleteCourse: Matrix-based tests for MstCourseService.DeleteCourseAsync.
    /// </summary>
    public class DeleteCourseAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const long ModuleId = 10L;
        private const long LessonId = 20L;

        [Fact(DisplayName = "UTCID01 - Normal: Draft course with no enrollments → deleted successfully")]
        public async Task DeleteCourse_UTCID01_DraftCourseNoEnrollments()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;
            var lessonPartQuizOptionRepo = mocks.RepoLessonPartQuizOption;
            var lessonPartQuizRepo = mocks.RepoLessonPartQuiz;
            var lessonPartCodeRepo = mocks.RepoLessonPartCode;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Draft
            };

            var modules = new List<Mst_CourseModule>
            {
                new() { CourseModuleID = ModuleId, CourseID = ValidCourseId }
            };

            var lessons = new List<Mst_Lesson>
            {
                new() { LessonID = LessonId, ModuleID = ModuleId }
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.DeleteAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) => c);
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(modules);
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(lessons);
            lessonRepo.Setup(r => r.RemoveRangeAsync(It.IsAny<IEnumerable<Mst_Lesson>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            moduleRepo.Setup(r => r.RemoveRangeAsync(It.IsAny<IEnumerable<Mst_CourseModule>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            
            // Mock lesson parts repositories
            lessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart>());
            lessonPartRepo.Setup(r => r.RemoveRangeAsync(It.IsAny<IEnumerable<Cor_LessonPart>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            lessonPartQuizOptionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartQuizOption, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartQuizOption>());
            lessonPartQuizOptionRepo.Setup(r => r.RemoveRangeAsync(It.IsAny<IEnumerable<Cor_LessonPartQuizOption>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            lessonPartQuizRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartQuiz, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartQuiz>());
            lessonPartQuizRepo.Setup(r => r.RemoveRangeAsync(It.IsAny<IEnumerable<Cor_LessonPartQuiz>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            lessonPartCodeRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode>());
            lessonPartCodeRepo.Setup(r => r.RemoveRangeAsync(It.IsAny<IEnumerable<Cor_LessonPartCode>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("thành công");
            repo.Verify(r => r.DeleteAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Course not found → error(404)")]
        public async Task DeleteCourse_UTCID02_CourseNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var result = await svc.DeleteCourseAsync(NonExistentCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Published course → error(400)")]
        public async Task DeleteCourse_UTCID03_PublishedCourse()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Published
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Draft");
            repo.Verify(r => r.DeleteAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Pending course → error(400)")]
        public async Task DeleteCourse_UTCID04_PendingCourse()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Pending
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Draft");
        }

        [Fact(DisplayName = "UTCID05 - Boundary: CourseId = 0 → course not found")]
        public async Task DeleteCourse_UTCID05_ZeroCourseId()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var result = await svc.DeleteCourseAsync(0, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Exception: Database failure → error(500)")]
        public async Task DeleteCourse_UTCID06_DatabaseFailure()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi xóa");
        }

        [Fact(DisplayName = "UTCID07 - Exception: Transaction rollback on error → error(500)")]
        public async Task DeleteCourse_UTCID07_TransactionRollback()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var moduleRepo = mocks.ModuleRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Draft
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            moduleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi xóa");
            repo.Verify(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID08 - Abnormal: Status = Approved → error(400)")]
        public async Task DeleteCourse_UTCID08_StatusApproved()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Approved
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Draft");
        }

        [Fact(DisplayName = "UTCID09 - Abnormal: Status = Unpublished → error(400)")]
        public async Task DeleteCourse_UTCID09_StatusUnpublished()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                Status = Mst_Course.CourseStatus.Unpublished
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));

            var result = await svc.DeleteCourseAsync(ValidCourseId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Draft");
        }

        [Fact(DisplayName = "UTCID10 - Boundary: CourseId = negative → course not found")]
        public async Task DeleteCourse_UTCID10_NegativeCourseId()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var result = await svc.DeleteCourseAsync(-1, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }
    }
}
