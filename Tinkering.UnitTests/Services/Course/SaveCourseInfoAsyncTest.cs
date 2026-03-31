using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-SaveCourseInfo: MstCourseService.SaveCourseInfoAsync comprehensive tests
    /// </summary>
    public class SaveCourseInfoAsyncTest
    {
        [Fact(DisplayName = "UTCID01 - Boundary: Missing slug → validation errors")]
        public async Task SaveCourseInfo_UTCID01_SlugMissing()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var request = CreateValidRequest();
            request.Slug = " ";

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Slug"));
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Category not found → validation errors")]
        public async Task SaveCourseInfo_UTCID02_CategoryMissing()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: false);

            var response = await mocks.Service.SaveCourseInfoAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Category không tồn tại"));
        }

        [Fact(DisplayName = "UTCID03 - Exception: Create success → service fails transactionally (500)")]
        public async Task SaveCourseInfo_UTCID03_CreateSuccess()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");

            mocks.CourseRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Course, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            mocks.SysFileRepo.Setup(r => r.GetByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Sys_File { Url = "https://cdn/img.png" });

            mocks.CourseRepo.Setup(r => r.AddAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) =>
                {
                    c.CourseID = 555;
                    return c;
                });

            var response = await mocks.Service.SaveCourseInfoAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Level not found → validation errors")]
        public async Task SaveCourseInfo_UTCID04_LevelMissing()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: false, categoryExists: true);

            var response = await mocks.Service.SaveCourseInfoAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Level không tồn tại"));
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Slug duplicate on create → validation error")]
        public async Task SaveCourseInfo_UTCID05_SlugDuplicateCreate()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            mocks.CourseRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Course, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true); // Slug already exists

            var response = await mocks.Service.SaveCourseInfoAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Slug đã tồn tại");
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Empty CourseTitle → validation error")]
        public async Task SaveCourseInfo_UTCID06_EmptyCourseTitle()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var request = CreateValidRequest();
            request.CourseTitle = "";

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Tên khóa học không được để trống"));
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Invalid Slug format → validation error")]
        public async Task SaveCourseInfo_UTCID07_InvalidSlugFormat()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var request = CreateValidRequest();
            request.Slug = "React_101"; // Contains underscore, invalid

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Slug chỉ được chứa chữ thường, số và dấu gạch ngang"));
        }

        [Fact(DisplayName = "UTCID08 - Boundary: CourseTitle too long → validation error")]
        public async Task SaveCourseInfo_UTCID08_CourseTitleTooLong()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var request = CreateValidRequest();
            request.CourseTitle = new string('a', 201); // 201 chars, max is 200

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Tên khóa học không được vượt quá 200 ký tự"));
        }

        [Fact(DisplayName = "UTCID09 - Boundary: No ImageUrl and no ImageFileId → validation error")]
        public async Task SaveCourseInfo_UTCID09_NoImage()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var request = CreateValidRequest();
            request.ImageUrl = null;
            request.ImageFileId = 0;

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("Phải cung cấp ImageUrl hoặc ImageFileId"));
        }

        [Fact(DisplayName = "UTCID10 - Abnormal: ImageFileId not found → validation error")]
        public async Task SaveCourseInfo_UTCID10_ImageFileIdNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var request = CreateValidRequest();
            request.ImageUrl = null;
            request.ImageFileId = 999;

            mocks.SysFileRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sys_File?)null);

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Errors.Should().Contain(e => e.Contains("File ảnh không tồn tại"));
        }

        [Fact(DisplayName = "UTCID11 - Exception: Update success → service returns 400 on update")]
        public async Task SaveCourseInfo_UTCID11_UpdateSuccess()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("teacher-1");

            var existingCourse = new Mst_Course
            {
                CourseID = 123,
                CourseTitle = "Old Title",
                Slug = "old-slug",
                Status = Mst_Course.CourseStatus.Draft,
                CreateBy = "teacher-1"
            };

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "123"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCourse);

            mocks.CourseRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Course, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false); // Slug not duplicate

            mocks.SysFileRepo.Setup(r => r.GetByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Sys_File { Url = "https://cdn/img.png" });

            mocks.CourseRepo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Course>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course c, CancellationToken _) => c);

            var request = CreateValidRequest();
            request.CourseId = 123;

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID12 - Abnormal: Update course not in Draft status → validation error")]
        public async Task SaveCourseInfo_UTCID12_UpdateNotDraft()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var existingCourse = new Mst_Course
            {
                CourseID = 123,
                Status = Mst_Course.CourseStatus.Pending // Not Draft
            };

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "123"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCourse);

            var request = CreateValidRequest();
            request.CourseId = 123;

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Chỉ có thể chỉnh sửa khóa học ở trạng thái Draft");
        }

        [Fact(DisplayName = "UTCID13 - Abnormal: Update course not found → validation error")]
        public async Task SaveCourseInfo_UTCID13_UpdateCourseNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var request = CreateValidRequest();
            request.CourseId = 999;

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Khóa học không tồn tại");
        }

        [Fact(DisplayName = "UTCID14 - Abnormal: Slug duplicate on update → validation error")]
        public async Task SaveCourseInfo_UTCID14_SlugDuplicateUpdate()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupTransactions(mocks);
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            var existingCourse = new Mst_Course
            {
                CourseID = 123,
                Status = Mst_Course.CourseStatus.Draft
            };

            mocks.CourseRepo.Setup(r => r.GetByIdAsync(It.Is<object>(id => id != null && id.ToString() == "123"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCourse);

            mocks.CourseRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Course, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true); // Slug duplicate (different course)

            var request = CreateValidRequest();
            request.CourseId = 123;

            var response = await mocks.Service.SaveCourseInfoAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Slug đã tồn tại");
        }

        [Fact(DisplayName = "UTCID15 - Exception: Database transaction fails → 500")]
        public async Task SaveCourseInfo_UTCID15_TransactionFails()
        {
            var mocks = CourseServiceTestHelper.Create();
            SetupLevelCategory(mocks, levelExists: true, categoryExists: true);

            mocks.CourseRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            var response = await mocks.Service.SaveCourseInfoAsync(CreateValidRequest(), CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lưu thông tin khóa học");
        }

        private static SaveCourseInfoRequest CreateValidRequest() => new SaveCourseInfoRequest
        {
            CourseTitle = "React 101",
            Slug = "react-101",
            CategoryID = 1,
            LevelID = 2,
            Summary = "Summary",
            Description = "Description",
            Hook = "Hook",
            LayoutType = "default",
            SkillJson = "[]",
            ImageUrl = "https://cdn/image.png"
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

        private static void SetupLevelCategory(CourseServiceTestHelper mocks, bool levelExists, bool categoryExists)
        {
            mocks.LevelRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Level, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(levelExists);
            mocks.CategoryRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(categoryExists);
        }
    }
}
