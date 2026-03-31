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
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-GetMyEnrolledCourses: Matrix-based tests for MstCourseService.GetMyEnrolledCoursesAsync.
    /// </summary>
    public class GetMyEnrolledCoursesAsyncTest
    {
        private const string LearnerUserId = "learner-1";

        [Fact(DisplayName = "UTCID01 - Normal - Valid request with enrollments → success(200)")]
        public async Task GetMyEnrolledCourses_UTCID01_Success()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;

            var enrollments = new List<Stu_CourseEnrollment>
            {
                new()
                {
                    CourseID = 100,
                    UserId = LearnerUserId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true,
                    Course = new Mst_Course
                    {
                        CourseID = 100,
                        CourseTitle = "Course 1",
                        CategoryID = 1,
                        LevelID = 1,
                        Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                        Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" }
                    }
                }
            };

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(enrollments));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);
            
            // Setup repositories for CalculateCourseCompletionPercentagesAsync
            SetupCompletionCalculationRepositories(mocks);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyEnrolledCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Guest user → error(401)")]
        public async Task GetMyEnrolledCourses_UTCID02_GuestUser()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyEnrolledCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("người dùng");
        }

        [Fact(DisplayName = "UTCID03 - Normal - Filter by category → filtered results")]
        public async Task GetMyEnrolledCourses_UTCID03_FilterByCategory()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;

            var enrollments = new List<Stu_CourseEnrollment>
            {
                new()
                {
                    CourseID = 100,
                    UserId = LearnerUserId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true,
                    Course = new Mst_Course
                    {
                        CourseID = 100,
                        CategoryID = 1,
                        Category = new Mst_Category { CategoryID = 1 }
                    }
                }
            };

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(enrollments));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);
            
            // Setup repositories for CalculateCourseCompletionPercentagesAsync
            SetupCompletionCalculationRepositories(mocks);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyEnrolledCoursesAsync(request, 1, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID04 - Normal - Filter by learningStatus → filtered results")]
        public async Task GetMyEnrolledCourses_UTCID04_FilterByLearningStatus()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;

            var enrollments = new List<Stu_CourseEnrollment>
            {
                new()
                {
                    CourseID = 100,
                    UserId = LearnerUserId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true,
                    Course = new Mst_Course { CourseID = 100 }
                }
            };

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(enrollments));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);
            
            // Setup repositories for CalculateCourseCompletionPercentagesAsync
            SetupCompletionCalculationRepositories(mocks);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyEnrolledCoursesAsync(request, null, null, LearnerCourseProgressFilter.Studying, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID05 - Boundary - Empty result → success with empty list")]
        public async Task GetMyEnrolledCourses_UTCID05_EmptyResult()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(Array.Empty<Stu_CourseEnrollment>()));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyEnrolledCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID06 - Exception - Database failure → error(500)")]
        public async Task GetMyEnrolledCourses_UTCID06_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;

            enrollmentRepo.Setup(r => r.Query()).Throws(new Exception("Database connection lost"));
            currentUser.Setup(c => c.GetUserId()).Returns(LearnerUserId);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyEnrolledCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi");
        }

        private static void SetupCompletionCalculationRepositories(CourseServiceTestHelper mocks)
        {
            // Setup all repositories needed by CalculateCourseCompletionPercentagesAsync
            mocks.ModuleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_CourseModule>());
            mocks.LessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Mst_Lesson>());
            mocks.LessonPartRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPart, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPart>());
            mocks.RepoLessonPartVideo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartVideo, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartVideo>());
            mocks.RepoLessonPartTheory.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartTheory, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartTheory>());
            mocks.RepoLessonPartQuiz.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartQuiz, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartQuiz>());
            mocks.RepoLessonPartCode.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartCode, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_LessonPartCode>());
            mocks.RepoStuVideoProgress.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_VideoProgress, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_VideoProgress>());
            mocks.RepoStuTheoryCompletion.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_TheoryCompletion, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_TheoryCompletion>());
            mocks.RepoStuQuizResult.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_QuizResult, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_QuizResult>());
            mocks.RepoStuCodeSubmission.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CodeSubmission, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CodeSubmission>());
        }
    }
}

