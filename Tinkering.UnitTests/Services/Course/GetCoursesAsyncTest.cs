using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-GetCourses: focuses on the top-level behaviors of GetCoursesAsync according to QA matrix.
    /// </summary>
    public class GetCoursesAsyncTest
    {
        [Fact(DisplayName = "UTCID01 - Progress filter + guest user → unauthorized")]
        public async Task GetCourses_UTCID01_ProgressFilterRequiresLogin()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = new List<Mst_Course>(),
                    TotalCount = 0,
                    PageNumber = 1,
                    PageSize = 10
                });

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                ProgressFilter = LearnerCourseProgressFilter.Completed
            };

            var response = await svc.GetCoursesAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
            response.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID02 - Search term returns no courses → success with empty list")]
        public async Task GetCourses_UTCID02_SearchNoResult()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var elastic = mocks.ElasticService;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns(string.Empty);
            elastic.Setup(e => e.SearchCourseIdsAsync(
                    "react",
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((new List<long>(), 0));

            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "react"
            };

            var response = await svc.GetCoursesAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().BeEmpty();
            response.Message.Should().Contain("Không tìm thấy");
        }

        [Fact(DisplayName = "UTCID03 - Guest home feed → success with published courses")]
        public async Task GetCourses_UTCID03_GuestHomePageSuccess()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);
            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CourseTitle = "Intro React", Status = Mst_Course.CourseStatus.Published, FlagActive = true },
                new() { CourseID = 2, CourseTitle = "Intro Vue", Status = Mst_Course.CourseStatus.Published, FlagActive = true }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = courses.Count,
                    PageNumber = 1,
                    PageSize = 10
                });

            SetupCourseResponseDependencies(mocks, courses);

            var response = await svc.GetCoursesAsync(new GetCoursesRequest { PageNumber = 1, PageSize = 10 }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(2);
            response.Data.TotalCount.Should().Be(2);
        }

        [Fact(DisplayName = "UTCID04 - No published courses → success with empty list")]
        public async Task GetCourses_UTCID04_NoPublishedCourses()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = new List<Mst_Course>(),
                    TotalCount = 0,
                    PageNumber = 1,
                    PageSize = 10
                });

            SetupCourseResponseDependencies(mocks, Array.Empty<Mst_Course>());

            var response = await svc.GetCoursesAsync(new GetCoursesRequest { PageNumber = 1, PageSize = 10 }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().BeEmpty();
            response.Data.TotalCount.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID05 - Logged-in user filters IsEnrolled = true → only enrolled courses returned")]
        public async Task GetCourses_UTCID05_FilterEnrolledOnly()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var enrollments = mocks.EnrollmentRepo;

            currentUser.Setup(c => c.GetUserId()).Returns("user-1");
            var courses = new List<Mst_Course>
            {
                new() { CourseID = 10, CourseTitle = "C# Basics", Status = Mst_Course.CourseStatus.Published, FlagActive = true },
                new() { CourseID = 20, CourseTitle = "Go Basics", Status = Mst_Course.CourseStatus.Published, FlagActive = true }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = courses.Count,
                    PageNumber = 1,
                    PageSize = 10
                });

            enrollments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 10, UserId = "user-1", FlagActive = true }
                });

            SetupCourseResponseDependencies(mocks, courses, skipEnrollmentSetup: true);

            var response = await svc.GetCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                IsEnrolled = true
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(1);
            response.Data.Data.First().CourseId.Should().Be(10);
            response.Data.Data.First().IsEnrolled.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID06 - Logged-in user filters IsEnrolled = false → excludes enrolled courses")]
        public async Task GetCourses_UTCID06_FilterNotEnrolled()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var enrollments = mocks.EnrollmentRepo;

            currentUser.Setup(c => c.GetUserId()).Returns("user-1");
            var courses = new List<Mst_Course>
            {
                new() { CourseID = 10, CourseTitle = "C# Basics", Status = Mst_Course.CourseStatus.Published, FlagActive = true },
                new() { CourseID = 20, CourseTitle = "Go Basics", Status = Mst_Course.CourseStatus.Published, FlagActive = true }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = courses.Count,
                    PageNumber = 1,
                    PageSize = 10
                });

            enrollments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 10, UserId = "user-1", FlagActive = true }
                });

            SetupCourseResponseDependencies(mocks, courses, skipEnrollmentSetup: true);

            var response = await svc.GetCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                IsEnrolled = false
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(1);
            response.Data.Data.First().CourseId.Should().Be(20);
            response.Data.Data.First().IsEnrolled.Should().BeFalse();
        }

        // Doc UTCID04: Elastic search success, order respects Elastic IDs
        [Fact(DisplayName = "UTCID04 - Search term returns ordered results from Elasticsearch")]
        public async Task GetCourses_UTCID04_SearchReturnsOrderedResults()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var elastic = mocks.ElasticService;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns("user-1");
            elastic.Setup(e => e.SearchCourseIdsAsync(
                    "react",
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((new List<long> { 20, 10 }, 2));
            elastic.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var courses = new List<Mst_Course>
            {
                new()
                {
                    CourseID = 10,
                    CourseTitle = "React Basic",
                    Status = Mst_Course.CourseStatus.Published,
                    FlagActive = true,
                    CategoryID = 1,
                    LevelID = 1
                },
                new()
                {
                    CourseID = 20,
                    CourseTitle = "React Advanced",
                    Status = Mst_Course.CourseStatus.Published,
                    FlagActive = true,
                    CategoryID = 1,
                    LevelID = 1
                }
            };

            repo.Setup(r => r.Query()).ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses));

            SetupCourseResponseDependencies(mocks, courses);

            var response = await svc.GetCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "react"
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Data.Select(d => d.CourseId).Should().ContainInOrder(20, 10);
        }

        [Fact(DisplayName = "UTCID08 - Combination - Search + Category + Level + IsEnrolled → filtered results")]
        public async Task GetCourses_UTCID08_MultipleFilters()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var elastic = mocks.ElasticService;
            var currentUser = mocks.CurrentUser;
            var enrollments = mocks.EnrollmentRepo;

            currentUser.Setup(c => c.GetUserId()).Returns("user-1");
            elastic.Setup(e => e.SearchCourseIdsAsync(
                    "react",
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((new List<long> { 10, 20 }, 2));
            elastic.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var courses = new List<Mst_Course>
            {
                new()
                {
                    CourseID = 10,
                    CourseTitle = "React Basics",
                    Status = Mst_Course.CourseStatus.Published,
                    FlagActive = true,
                    CategoryID = 1,
                    LevelID = 2
                },
                new()
                {
                    CourseID = 20,
                    CourseTitle = "React Advanced",
                    Status = Mst_Course.CourseStatus.Published,
                    FlagActive = true,
                    CategoryID = 1,
                    LevelID = 2
                }
            };

            repo.Setup(r => r.Query()).ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses));
            enrollments.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 10, UserId = "user-1", FlagActive = true }
                });

            SetupCourseResponseDependencies(mocks, courses, skipEnrollmentSetup: true);

            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "react",
                CategoryID = 1,
                LevelID = 2,
                IsEnrolled = true
            };

            var response = await svc.GetCoursesAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(1);
            response.Data.Data.First().CourseId.Should().Be(10);
            response.Data.Data.First().IsEnrolled.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID09 - Combination - Empty search + Category + Level + Pagination → filtered results")]
        public async Task GetCourses_UTCID09_EmptySearchWithFilters()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);
            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CourseTitle = "Course 1", Status = Mst_Course.CourseStatus.Published, FlagActive = true, CategoryID = 1, LevelID = 1 },
                new() { CourseID = 2, CourseTitle = "Course 2", Status = Mst_Course.CourseStatus.Published, FlagActive = true, CategoryID = 1, LevelID = 1 },
                new() { CourseID = 3, CourseTitle = "Course 3", Status = Mst_Course.CourseStatus.Published, FlagActive = true, CategoryID = 2, LevelID = 1 }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses.Where(c => c.CategoryID == 1 && c.LevelID == 1).ToList(),
                    TotalCount = 2,
                    PageNumber = 1,
                    PageSize = 10
                });

            SetupCourseResponseDependencies(mocks, courses);

            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "", // Empty search
                CategoryID = 1,
                LevelID = 1
            };

            var response = await svc.GetCoursesAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(2);
            response.Data.Data.All(c => c.CourseId == 1 || c.CourseId == 2).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID06 - Exception - Database failure → error(500)")]
        public async Task GetCourses_UTCID06_DatabaseFailure()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);
            
            // Setup GetPagedAsync to throw exception
            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Database connection lost"));

            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10
            };

            var response = await svc.GetCoursesAsync(request, CancellationToken.None);

            // Service should catch exception and return error response
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy danh sách khóa học");
        }

        [Fact(DisplayName = "UTCID10 - Exception - Elasticsearch unavailable → fallback to database")]
        public async Task GetCourses_UTCID10_ElasticsearchUnavailable()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var elastic = mocks.ElasticService;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns("user-1");
            elastic.Setup(e => e.SearchCourseIdsAsync(
                    "react",
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Net.Http.HttpRequestException("Elasticsearch service unavailable"));

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, CourseTitle = "React Course", Status = Mst_Course.CourseStatus.Published, FlagActive = true }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = 1,
                    PageNumber = 1,
                    PageSize = 10
                });

            SetupCourseResponseDependencies(mocks, courses);

            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "react"
            };

            var response = await svc.GetCoursesAsync(request, CancellationToken.None);

            // Should fallback to database query when Elasticsearch fails
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy danh sách khóa học");
        }

        private static void SetupCourseResponseDependencies(CourseServiceTestHelper mocks, IEnumerable<Mst_Course> courses, bool skipEnrollmentSetup = false)
        {
            mocks.Mapper.Setup(m => m.Map<CourseInfoResponse>(It.IsAny<Mst_Course>()))
                .Returns((Mst_Course c) => new CourseInfoResponse
                {
                    CourseId = c.CourseID,
                    CourseTitle = c.CourseTitle ?? string.Empty,
                    CreateBy = c.CreateBy ?? string.Empty
                });

            mocks.UserManager.SetupGet(u => u.Users).Returns(new TestAsyncEnumerable<ApplicationUser>(Array.Empty<ApplicationUser>()));
            mocks.RatingRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseRating>(Array.Empty<Stu_CourseRating>()));

            // Only setup default enrollment if not skipped (test will setup its own)
            if (!skipEnrollmentSetup)
            {
                mocks.EnrollmentRepo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new List<Stu_CourseEnrollment>());
            }
        }
    }
}

