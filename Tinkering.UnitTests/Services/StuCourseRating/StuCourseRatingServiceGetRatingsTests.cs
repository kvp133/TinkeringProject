using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.StuCourseRating
{
    /// <summary>
    /// UT-GetCourseRatings: covers summary retrieval.
    /// </summary>
    public class StuCourseRatingServiceGetRatingsTests
    {
        [Fact(DisplayName = "UTCID01 - Course missing → not found")]
        public async Task GetRatings_UTCID01_CourseMissing()
        {
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 1,
                PageSize = 5
            }, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID02")]
        public async Task GetRatings_UTCID02_Success()
        {
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1, FlagActive = true }));

            var allRatings = new List<Stu_CourseRating>
            {
                new() { RatingId = 1, CourseID = 1, UserId = "user-1", Rating = 5, FlagActive = true },
                new() { RatingId = 2, CourseID = 1, UserId = "user-2", Rating = 3, FlagActive = true }
            };
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(allRatings));

            mocks.RatingRepo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseRating, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Stu_CourseRating>
                {
                    Data = allRatings.Take(2).ToList(),
                    TotalCount = 2,
                    PageNumber = 1,
                    PageSize = 5
                });

            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(It.IsAny<Stu_CourseRating>()))
                .Returns((Stu_CourseRating rating) => new CourseRatingResponse
                {
                    RatingId = rating.RatingId,
                    Rating = rating.Rating
                });
            mocks.UserManager.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(new ApplicationUser { FirstName = "Mai", LastName = "Nguyen" });

            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 1,
                PageSize = 5
            }, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID03 - Empty ratings list → zero averages")]
        public async Task GetRatings_UTCID03_EmptyRatings()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1, FlagActive = true }));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));
            mocks.RatingRepo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseRating, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Stu_CourseRating>
                {
                    Data = new List<Stu_CourseRating>(),
                    TotalCount = 0,
                    PageNumber = 1,
                    PageSize = 5
                });

            // Act
            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 1,
                PageSize = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.AverageRating.Should().Be(0);
            response.Data.Ratings.Should().BeEmpty();
            response.Data.TotalCount.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: PageNumber = 0 → still returns")]
        public async Task GetRatings_UTCID04_BoundaryPageNumberZero()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1, FlagActive = true }));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));
            mocks.RatingRepo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseRating, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Stu_CourseRating>
                {
                    Data = new List<Stu_CourseRating>(),
                    TotalCount = 0,
                    PageNumber = 0,
                    PageSize = 5
                });

            // Act
            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 0,
                PageSize = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: CourseID = 0 → not found")]
        public async Task GetRatings_UTCID05_BoundaryCourseIdZero()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(0L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // Act
            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 0,
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Exception: Database failure → 500")]
        public async Task GetRatings_UTCID06_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // Act
            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 1,
                PageSize = 10
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("lost");
        }

        [Fact(DisplayName = "UTCID07 - User not found → defaults to 'Người dùng'")]
        public async Task GetRatings_UTCID07_UserNotFound()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1, FlagActive = true }));

            var allRatings = new List<Stu_CourseRating>
            {
                new() { RatingId = 1, CourseID = 1, UserId = "unknown-user", Rating = 5, FlagActive = true }
            };
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(allRatings));
            mocks.RatingRepo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseRating, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Stu_CourseRating>
                {
                    Data = allRatings,
                    TotalCount = 1,
                    PageNumber = 1,
                    PageSize = 5
                });
            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(It.IsAny<Stu_CourseRating>()))
                .Returns((Stu_CourseRating rating) => new CourseRatingResponse
                {
                    RatingId = rating.RatingId,
                    Rating = rating.Rating
                });
            mocks.UserManager.Setup(m => m.FindByIdAsync("unknown-user"))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 1,
                PageSize = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Ratings.Should().HaveCount(1);
            response.Data.Ratings[0].FullName.Should().Be("Người dùng");
        }

        [Fact(DisplayName = "UTCID08 - Combination: Pagination + Sorting + Multiple ratings")]
        public async Task GetRatings_UTCID08_CombinationPaginationAndSorting()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1, FlagActive = true }));

            var allRatings = new List<Stu_CourseRating>
            {
                new() { RatingId = 1, CourseID = 1, UserId = "user-1", Rating = 5, FlagActive = true },
                new() { RatingId = 2, CourseID = 1, UserId = "user-2", Rating = 3, FlagActive = true },
                new() { RatingId = 3, CourseID = 1, UserId = "user-3", Rating = 4, FlagActive = true },
                new() { RatingId = 4, CourseID = 1, UserId = "user-4", Rating = 5, FlagActive = true },
                new() { RatingId = 5, CourseID = 1, UserId = "user-5", Rating = 2, FlagActive = true }
            };
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(allRatings));

            var pagedRatings = allRatings.Take(3).ToList();
            mocks.RatingRepo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Stu_CourseRating, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Stu_CourseRating>
                {
                    Data = pagedRatings,
                    TotalCount = 5,
                    PageNumber = 1,
                    PageSize = 3
                });
            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(It.IsAny<Stu_CourseRating>()))
                .Returns((Stu_CourseRating rating) => new CourseRatingResponse
                {
                    RatingId = rating.RatingId,
                    Rating = rating.Rating
                });
            mocks.UserManager.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(new ApplicationUser { FirstName = "Test", LastName = "User" });

            // Act
            var response = await mocks.Service.GetCourseRatingsAsync(new GetCourseRatingsRequest
            {
                CourseID = 1,
                PageNumber = 1,
                PageSize = 3,
                SortBy = "ratingdate",
                SortDescending = true
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Ratings.Should().HaveCount(3);
            response.Data.TotalCount.Should().Be(5);
            response.Data.TotalPages.Should().Be(2);
            response.Data.HasNextPage.Should().BeTrue();
            // Average = (5+3+4+5+2)/5 = 3.8 rounded to 3.8
            response.Data.AverageRating.Should().Be(3.8);
            response.Data.RatingDistribution[5].Should().Be(2);
            response.Data.RatingDistribution[4].Should().Be(1);
            response.Data.RatingDistribution[3].Should().Be(1);
            response.Data.RatingDistribution[2].Should().Be(1);
        }
    }
}

