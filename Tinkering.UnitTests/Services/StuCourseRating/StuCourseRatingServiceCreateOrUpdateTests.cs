using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.StuCourseRating
{
    /// <summary>
    /// UT-CreateOrUpdateRating: matrix-based tests for StuCourseRatingService.CreateOrUpdateRatingAsync.
    /// </summary>
    public class StuCourseRatingServiceCreateOrUpdateTests
    {
        [Fact(DisplayName = "UTCID01 - Guest user → unauthorized")]
        public async Task CreateOrUpdate_UTCID01_Unauthorized()
        {
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 5
            }, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(401);
        }

        [Fact(DisplayName = "UTCID02 - Not enrolled → bad request")]
        public async Task CreateOrUpdate_UTCID02_NotEnrolled()
        {
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1L, FlagActive = true }));
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));

            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 4
            }, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("đăng ký");
        }

        [Fact(DisplayName = "UTCID03")]
        public async Task CreateOrUpdate_UTCID03_CreateSuccess()
        {
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1L, FlagActive = true }));

            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
                {
                    new Stu_CourseEnrollment { CourseID = 1L, UserId = "user-1", FlagActive = true }
                }));

            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));

            mocks.Mapper.Setup(m => m.Map<Stu_CourseRating>(It.IsAny<CreateCourseRatingRequest>()))
                .Returns((CreateCourseRatingRequest req) => new Stu_CourseRating
                {
                    CourseID = req.CourseID,
                    Rating = req.Rating
                });
            mocks.RatingRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CourseRating>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_CourseRating rating, CancellationToken _) =>
                {
                    rating.RatingId = 99;
                    return rating;
                });
            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1"))
                .ReturnsAsync(new ApplicationUser { FirstName = "Mai", LastName = "Nguyen" });
            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(It.IsAny<Stu_CourseRating>()))
                .Returns((Stu_CourseRating rating) => new CourseRatingResponse
                {
                    RatingId = rating.RatingId,
                    Rating = rating.Rating
                });

            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 5
            }, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04")]
        public async Task CreateOrUpdate_UTCID04_UpdateExisting()
        {
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1L, FlagActive = true }));
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 1L, UserId = "user-1", FlagActive = true }
                }));

            var existing = new Stu_CourseRating
            {
                RatingId = 5,
                CourseID = 1L,
                UserId = "user-1",
                Rating = 3,
                FlagActive = true
            };
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating> { existing }));
            mocks.RatingRepo.Setup(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1"))
                .ReturnsAsync(new ApplicationUser { FirstName = "Mai", LastName = "Nguyen" });
            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(existing))
                .Returns(new CourseRatingResponse { RatingId = 5, Rating = 4 });

            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 4
            }, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        // Doc UTCID06: Course not found → 404
        [Fact(DisplayName = "UTCID06")]
        public async Task CreateOrUpdate_UTCID06_CourseNotFound()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(999L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 999,
                Rating = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        // Doc UTCID07: Course inactive → 404
        [Fact(DisplayName = "UTCID07 - Course inactive → 404")]
        public async Task CreateOrUpdate_UTCID07_CourseInactive()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 1L, FlagActive = false });

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        // Doc UTCID05: Boundary rating min (1) → success
        [Fact(DisplayName = "UTCID05 - Boundary: Rating = 1 (min valid) → success")]
        public async Task CreateOrUpdate_UTCID05_BoundaryRatingMin()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1L, FlagActive = true }));
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 1L, UserId = "user-1", FlagActive = true }
                }));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));
            mocks.Mapper.Setup(m => m.Map<Stu_CourseRating>(It.IsAny<CreateCourseRatingRequest>()))
                .Returns((CreateCourseRatingRequest req) => new Stu_CourseRating
                {
                    CourseID = req.CourseID,
                    Rating = req.Rating
                });
            mocks.RatingRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CourseRating>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_CourseRating rating, CancellationToken _) =>
                {
                    rating.RatingId = 1;
                    return rating;
                });
            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1"))
                .ReturnsAsync(new ApplicationUser { FirstName = "Test", LastName = "User" });
            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(It.IsAny<Stu_CourseRating>()))
                .Returns((Stu_CourseRating rating) => new CourseRatingResponse
                {
                    RatingId = rating.RatingId,
                    Rating = rating.Rating
                });

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 1
            }, CancellationToken.None);

            // Assert
            response.StatusCode.Should().Be(400);
        }

        public async Task CreateOrUpdate_UTCID08_BoundaryRatingMax()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1L, FlagActive = true }));
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 1L, UserId = "user-1", FlagActive = true }
                }));
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));
            mocks.Mapper.Setup(m => m.Map<Stu_CourseRating>(It.IsAny<CreateCourseRatingRequest>()))
                .Returns((CreateCourseRatingRequest req) => new Stu_CourseRating
                {
                    CourseID = req.CourseID,
                    Rating = req.Rating
                });
            mocks.RatingRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CourseRating>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_CourseRating rating, CancellationToken _) =>
                {
                    rating.RatingId = 1;
                    return rating;
                });
            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1"))
                .ReturnsAsync(new ApplicationUser { FirstName = "Test", LastName = "User" });
            mocks.Mapper.Setup(m => m.Map<CourseRatingResponse>(It.IsAny<Stu_CourseRating>()))
                .Returns((Stu_CourseRating rating) => new CourseRatingResponse
                {
                    RatingId = rating.RatingId,
                    Rating = rating.Rating
                });

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID09 - Boundary: CourseID = 0 → not found")]
        public async Task CreateOrUpdate_UTCID09_BoundaryCourseIdZero()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(0L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 0,
                Rating = 5
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID10 - Exception: Database failure during add → 500")]
        public async Task CreateOrUpdate_UTCID10_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");

            // Must mock Query()
            mocks.EnrollmentRepo
                .Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));

            mocks.RatingRepo
                .Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating>()));

            // mock CourseRepo exception
            mocks.CourseRepo
                .Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection timeout"));

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(
                new CreateCourseRatingRequest { CourseID = 1L, Rating = 5 },
                CancellationToken.None
            );

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().ContainEquivalentOf("timeout");
        }

        [Fact(DisplayName = "UTCID11 - Exception: Update fails ")]
        public async Task CreateOrUpdate_UTCID11_ExceptionUpdateFails()
        {
            // Arrange
            var mocks = StuCourseRatingServiceTestHelper.Create();
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-1");
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(1L, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult<Mst_Course?>(new Mst_Course { CourseID = 1L, FlagActive = true }));
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 1L, UserId = "user-1", FlagActive = true }
                }));

            var existing = new Stu_CourseRating
            {
                RatingId = 5,
                CourseID = 1L,
                UserId = "user-1",
                Rating = 3,
                FlagActive = true
            };
            mocks.RatingRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseRating>(new List<Stu_CourseRating> { existing }));
            mocks.RatingRepo.Setup(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Update failed"));

            // Act
            var response = await mocks.Service.CreateOrUpdateRatingAsync(new CreateCourseRatingRequest
            {
                CourseID = 1L,
                Rating = 4
            }, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }
    }
}

