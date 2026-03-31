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
    /// UT-GetAllNonDraftCourses: Matrix-based tests for MstCourseService.GetAllNonDraftCoursesAsync.
    /// </summary>
    public class GetAllNonDraftCoursesAsyncTest
    {
        [Fact(DisplayName = "UTCID01 - Normal - Valid request → success(200)")]
        public async Task GetAllNonDraftCourses_UTCID01_Success()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var ratingRepo = mocks.RatingRepo;
            var mapper = mocks.Mapper;

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 100, CourseTitle = "Course 1", Status = Mst_Course.CourseStatus.Published }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = 1,
                    PageNumber = 1,
                    PageSize = 10
                });

            ratingRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseRating>(Array.Empty<Stu_CourseRating>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(courses.Select(c => new CourseInfoResponse { CourseId = c.CourseID, CourseTitle = c.CourseTitle }).ToList());

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetAllNonDraftCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Data.Should().HaveCount(1);
        }

        [Fact(DisplayName = "UTCID02 - Normal - Filter by status → filtered results")]
        public async Task GetAllNonDraftCourses_UTCID02_FilterByStatus()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var ratingRepo = mocks.RatingRepo;
            var mapper = mocks.Mapper;

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 100, CourseTitle = "Course 1", Status = Mst_Course.CourseStatus.Published }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = 1,
                    PageNumber = 1,
                    PageSize = 10
                });

            ratingRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseRating>(Array.Empty<Stu_CourseRating>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(courses.Select(c => new CourseInfoResponse { CourseId = c.CourseID }).ToList());

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetAllNonDraftCoursesAsync(request, Mst_Course.CourseStatus.Published, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID03 - Normal - Filter by category and level → filtered results")]
        public async Task GetAllNonDraftCourses_UTCID03_FilterByCategoryAndLevel()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var ratingRepo = mocks.RatingRepo;
            var mapper = mocks.Mapper;

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 100, CourseTitle = "Course 1", Status = Mst_Course.CourseStatus.Published, CategoryID = 1, LevelID = 1 }
            };

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = courses,
                    TotalCount = 1,
                    PageNumber = 1,
                    PageSize = 10
                });

            ratingRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseRating>(Array.Empty<Stu_CourseRating>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(courses.Select(c => new CourseInfoResponse { CourseId = c.CourseID }).ToList());

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetAllNonDraftCoursesAsync(request, null, 1, 1, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID04 - Boundary - Empty result → success with empty list")]
        public async Task GetAllNonDraftCourses_UTCID04_EmptyResult()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var ratingRepo = mocks.RatingRepo;
            var mapper = mocks.Mapper;

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Mst_Course>
                {
                    Data = new List<Mst_Course>(),
                    TotalCount = 0,
                    PageNumber = 1,
                    PageSize = 10
                });

            ratingRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseRating>(Array.Empty<Stu_CourseRating>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(new List<CourseInfoResponse>());

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetAllNonDraftCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID05 - Exception - Database failure → error(500)")]
        public async Task GetAllNonDraftCourses_UTCID05_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetAllNonDraftCoursesAsync(request, null, null, null, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi");
        }
    }
}

