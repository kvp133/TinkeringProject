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
    /// UT-GetMyCourses: Matrix-based tests for MstCourseService.GetMyCoursesAsync.
    /// </summary>
    public class GetMyCoursesAsyncTest
    {
        private const string InstructorUserId = "instructor-1";

        [Fact(DisplayName = "UTCID01 - Normal - Valid request with courses → success(200)")]
        public async Task GetMyCourses_UTCID01_Success()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;
            var mapper = mocks.Mapper;

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 100, CourseTitle = "Course 1", CreateBy = InstructorUserId, Status = Mst_Course.CourseStatus.Published }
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

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(Array.Empty<Stu_CourseEnrollment>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(courses.Select(c => new CourseInfoResponse { CourseId = c.CourseID, CourseTitle = c.CourseTitle }).ToList());
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyCoursesAsync(request, status: null, cancellationToken: CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Data.Should().HaveCount(1);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal - Guest user → error(401)")]
        public async Task GetMyCourses_UTCID02_GuestUser()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyCoursesAsync(request, status: null, cancellationToken: CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("người dùng");
        }

        [Fact(DisplayName = "UTCID03 - Normal - Filter by status → filtered results")]
        public async Task GetMyCourses_UTCID03_FilterByStatus()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;
            var mapper = mocks.Mapper;

            var courses = new List<Mst_Course>
            {
                new() { CourseID = 100, CourseTitle = "Course 1", CreateBy = InstructorUserId, Status = Mst_Course.CourseStatus.Published }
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

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(Array.Empty<Stu_CourseEnrollment>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(courses.Select(c => new CourseInfoResponse { CourseId = c.CourseID }).ToList());
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyCoursesAsync(request, status: Mst_Course.CourseStatus.Published, cancellationToken: CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID04 - Boundary - Empty result → success with empty list")]
        public async Task GetMyCourses_UTCID04_EmptyResult()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var currentUser = mocks.CurrentUser;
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

            enrollmentRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(Array.Empty<Stu_CourseEnrollment>()));
            mapper.Setup(m => m.Map<List<CourseInfoResponse>>(It.IsAny<IEnumerable<Mst_Course>>()))
                .Returns(new List<CourseInfoResponse>());
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyCoursesAsync(request, status: null, cancellationToken: CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID05 - Exception - Database failure → error(500)")]
        public async Task GetMyCourses_UTCID05_DatabaseFailure()
        {
            // ARRANGE
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            repo.Setup(r => r.GetPagedAsync(
                    It.IsAny<PagedRequest>(),
                    It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Course, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            // ACT
            var result = await svc.GetMyCoursesAsync(request, status: null, cancellationToken: CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi");
        }
    }
}

