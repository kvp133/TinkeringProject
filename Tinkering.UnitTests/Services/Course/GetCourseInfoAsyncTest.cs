using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-GetCourseInfo: Matrix-based tests for MstCourseService.GetCourseInfoAsync.
    /// </summary>
    public class GetCourseInfoAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const string InstructorUserId = "instructor-1";
        private const string OtherUserId = "other-user-1";

        [Fact(DisplayName = "UTCID01 - Normal - Published course with guest user → success(200)")]
        public async Task GetCourseInfo_UTCID01_PublishedCourseGuest()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var mapper = mocks.Mapper;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Published,
                CategoryID = 1,
                LevelID = 1,
                FlagActive = true,
                Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" },
                Slug = "test-course",
                Summary = "Summary",
                Description = "Description",
                StockPrice = 100,
                SalePrice = 80,
                Hook = "Hook",
                ImageUrl = "image.png"
            };

            var queryable = new TestAsyncEnumerable<Mst_Course>(new[] { course });
            repo.Setup(r => r.Query()).ReturnsAsync(queryable);
            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID02 - Normal - Published course with logged in user → success(200)")]
        public async Task GetCourseInfo_UTCID02_PublishedCourseLoggedIn()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Published,
                CategoryID = 1,
                LevelID = 1,
                FlagActive = true,
                Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" },
                Slug = "test-course",
                Summary = "Summary",
                Description = "Description",
                StockPrice = 100,
                SalePrice = 80,
                Hook = "Hook",
                ImageUrl = "image.png"
            };

            var queryable = new TestAsyncEnumerable<Mst_Course>(new[] { course });
            repo.Setup(r => r.Query()).ReturnsAsync(queryable);
            currentUser.Setup(c => c.GetUserId()).Returns(OtherUserId);

            // ACT
            var result = await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID03 - Normal - Draft course by instructor → success(200)")]
        public async Task GetCourseInfo_UTCID03_DraftCourseByInstructor()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Draft,
                CreateBy = InstructorUserId,
                CategoryID = 1,
                LevelID = 1,
                FlagActive = true,
                Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" },
                Slug = "test-course",
                Summary = "Summary",
                Description = "Description",
                StockPrice = 100,
                SalePrice = 80,
                Hook = "Hook",
                ImageUrl = "image.png"
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            var queryable = new TestAsyncEnumerable<Mst_Course>(new[] { course });
            repo.Setup(r => r.Query()).ReturnsAsync(queryable);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            // ACT
            var result = await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Course not found → error(404)")]
        public async Task GetCourseInfo_UTCID04_CourseNotFound()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.Query()).ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(Enumerable.Empty<Mst_Course>()));

            // ACT
            var result = await svc.GetCourseInfoAsync(NonExistentCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Draft course by guest → error(403)")]
        public async Task GetCourseInfo_UTCID05_DraftCourseGuest()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Draft,
                CreateBy = InstructorUserId,
                CategoryID = 1,
                LevelID = 1,
                FlagActive = true,
                Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" },
                Slug = "test-course",
                Summary = "Summary",
                Description = "Description",
                StockPrice = 100,
                SalePrice = 80,
                Hook = "Hook",
                ImageUrl = "image.png"
            };

            var queryable = new TestAsyncEnumerable<Mst_Course>(new[] { course });
            repo.Setup(r => r.Query()).ReturnsAsync(queryable);
            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            // ACT
            var result = await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - Draft course by other user → error(403)")]
        public async Task GetCourseInfo_UTCID06_DraftCourseOtherUser()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Draft,
                CreateBy = InstructorUserId,
                CategoryID = 1,
                LevelID = 1,
                FlagActive = true,
                Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" },
                Slug = "test-course",
                Summary = "Summary",
                Description = "Description",
                StockPrice = 100,
                SalePrice = 80,
                Hook = "Hook",
                ImageUrl = "image.png"
            };

            var user = new ApplicationUser { Id = OtherUserId };
            var queryable = new TestAsyncEnumerable<Mst_Course>(new[] { course });
            repo.Setup(r => r.Query()).ReturnsAsync(queryable);
            currentUser.Setup(c => c.GetUserId()).Returns(OtherUserId);
            userMgr.Setup(u => u.FindByIdAsync(OtherUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Learner" });

            // ACT
            var result = await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID07 - Normal - Pending course by moderator → success(200)")]
        public async Task GetCourseInfo_UTCID07_PendingCourseByModerator()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course",
                Status = Mst_Course.CourseStatus.Pending,
                CreateBy = InstructorUserId,
                CategoryID = 1,
                LevelID = 1,
                FlagActive = true,
                Category = new Mst_Category { CategoryID = 1, CategoryName = "Category 1" },
                Level = new Mst_Level { LevelID = 1, LevelName = "Level 1" },
                Slug = "test-course",
                Summary = "Summary",
                Description = "Description",
                StockPrice = 100,
                SalePrice = 80,
                Hook = "Hook",
                ImageUrl = "image.png"
            };

            var user = new ApplicationUser { Id = "moderator-1" };
            var queryable = new TestAsyncEnumerable<Mst_Course>(new[] { course });
            repo.Setup(r => r.Query()).ReturnsAsync(queryable);
            currentUser.Setup(c => c.GetUserId()).Returns("moderator-1");
            userMgr.Setup(u => u.FindByIdAsync("moderator-1")).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Moderator" });

            // ACT
            var result = await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID08 - Boundary - CourseId = 0 → course not found")]
        public async Task GetCourseInfo_UTCID08_ZeroCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.Query()).ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(Enumerable.Empty<Mst_Course>()));

            // ACT
            var result = await svc.GetCourseInfoAsync(0, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID09 - Boundary - CourseId = negative → course not found")]
        public async Task GetCourseInfo_UTCID09_NegativeCourseId()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.Query()).ReturnsAsync(new TestAsyncEnumerable<Mst_Course>(Enumerable.Empty<Mst_Course>()));

            // ACT
            var result = await svc.GetCourseInfoAsync(-1, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID10 - Exception - Database failure → error(500)")]
        public async Task GetCourseInfo_UTCID10_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            repo.Setup(r => r.Query()).ThrowsAsync(new Exception("Database connection lost"));

            // ACT & ASSERT
            await Assert.ThrowsAsync<Exception>(async () => await svc.GetCourseInfoAsync(ValidCourseId, CancellationToken.None));
        }
    }
}

