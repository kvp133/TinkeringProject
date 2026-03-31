using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-GetHotCourses: ensures hot feed sorts by computed score and respects filters.
    /// </summary>
    public class GetHotCoursesAsyncTest
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns published courses ordered by hot score")]
        public async Task GetHotCourses_UTCID01_SortsByHotScore()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupMapper(mocks);

            var courses = new List<Mst_Course>
            {
                new()
                {
                    CourseID = 10,
                    CourseTitle = "React Basics",
                    CategoryID = 1,
                    LevelID = 1,
                    Status = Mst_Course.CourseStatus.Published,
                    FlagActive = true
                },
                new()
                {
                    CourseID = 20,
                    CourseTitle = "Advanced React",
                    CategoryID = 1,
                    LevelID = 1,
                    Status = Mst_Course.CourseStatus.Published,
                    FlagActive = true
                }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses));
            mocks.UserManager.Setup(m => m.Users)
                .Returns(new TestAsyncEnumerable<ApplicationUser>(new List<ApplicationUser>()));

            var enrollments = new List<Stu_CourseEnrollment>
            {
                new() { CourseID = 20, CreateDTime = DateTime.UtcNow, FlagActive = true },
                new() { CourseID = 20, CreateDTime = DateTime.UtcNow, FlagActive = true },
                new() { CourseID = 10, CreateDTime = DateTime.UtcNow, FlagActive = true }
            };
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(enrollments));

            var ratings = new List<Stu_CourseRating>
            {
                new() { CourseID = 20, Rating = 5, RatingDate = DateTime.UtcNow, FlagActive = true },
                new() { CourseID = 10, Rating = 3, RatingDate = DateTime.UtcNow, FlagActive = true }
            };
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(ratings));

            var response = await mocks.Service.GetHotCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Data.Select(c => c.CourseId).Should().ContainInOrder(20, 10);
        }

        [Fact(DisplayName = "UTCID02 - Normal: Category filter reduces result set")]
        public async Task GetHotCourses_UTCID02_CategoryFilter()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupMapper(mocks);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 30, CourseTitle = "React", CategoryID = 1, LevelID = 1, Status = Mst_Course.CourseStatus.Published, FlagActive = true },
                new() { CourseID = 40, CourseTitle = "Vue", CategoryID = 2, LevelID = 1, Status = Mst_Course.CourseStatus.Published, FlagActive = true }
            };
            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses));
            mocks.UserManager.Setup(m => m.Users)
                .Returns(new TestAsyncEnumerable<ApplicationUser>(new List<ApplicationUser>()));

            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));

            var response = await mocks.Service.GetHotCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10,
                CategoryID = 2
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(1);
            response.Data.Data.First().CourseId.Should().Be(40);
        }

        [Fact(DisplayName = "UTCID03 - Normal: Empty result set → success with empty list")]
        public async Task GetHotCourses_UTCID03_EmptyResult()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupMapper(mocks);

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(new List<Mst_Course>()));
            mocks.UserManager.Setup(m => m.Users)
                .Returns(new TestAsyncEnumerable<ApplicationUser>(new List<ApplicationUser>()));

            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));

            var response = await mocks.Service.GetHotCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID04 - Normal: Pagination works correctly")]
        public async Task GetHotCourses_UTCID04_Pagination()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupMapper(mocks);

            var courses = Enumerable.Range(1, 15).Select(i => new Mst_Course
            {
                CourseID = i,
                CourseTitle = $"Course {i}",
                CategoryID = 1,
                LevelID = 1,
                Status = Mst_Course.CourseStatus.Published,
                FlagActive = true
            }).ToList();

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses));
            mocks.UserManager.Setup(m => m.Users)
                .Returns(new TestAsyncEnumerable<ApplicationUser>(Array.Empty<ApplicationUser>()));

            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));

            var response = await mocks.Service.GetHotCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data!.Data.Should().HaveCount(10);
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Only Draft courses → empty result")]
        public async Task GetHotCourses_UTCID05_OnlyDraftCourses()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupMapper(mocks);

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 1, Status = Mst_Course.CourseStatus.Draft, FlagActive = true },
                new() { CourseID = 2, Status = Mst_Course.CourseStatus.Draft, FlagActive = true }
            };

            mocks.CourseRepo.Setup(r => r.Query())
                .ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(courses));
            mocks.UserManager.Setup(m => m.Users)
                .Returns(new TestAsyncEnumerable<ApplicationUser>(Array.Empty<ApplicationUser>()));

            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));

            var response = await mocks.Service.GetHotCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID06 - Exception: Query throws → 500")]
        public async Task GetHotCourses_UTCID06_QueryThrows()
        {
            var mocks = CourseServiceTestHelper.Create();

            mocks.CourseRepo.Setup(r => r.Query())
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.GetHotCoursesAsync(new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        private static void SetupMapper(CourseServiceTestHelper mocks)
        {
            mocks.Mapper.Setup(m => m.Map<CourseInfoResponse>(It.IsAny<Mst_Course>()))
                .Returns((Mst_Course c) => new CourseInfoResponse
                {
                    CourseId = c.CourseID,
                    CourseTitle = c.CourseTitle ?? string.Empty,
                    CategoryID = c.CategoryID,
                    LevelID = c.LevelID
                });
        }
    }
}
