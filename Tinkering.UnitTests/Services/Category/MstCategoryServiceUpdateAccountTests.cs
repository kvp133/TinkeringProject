using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.MstCategory;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Xunit;
using IMapper = AutoMapper.IMapper;

namespace Tinkering.UnitTests.Services.Category
{
    /// <summary>
    /// UT-Update: Matrix-based tests for MstCategoryService.UpdateAsync.
    /// </summary>
    public class MstCategoryServiceUpdateAccountTests
    {
        private const long ValidCategoryId = 1L;
        private const string ValidCategoryName = "Programming";
        private const string ValidUserId = "user-1";

        private static MstCategoryServiceUpdateAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceUpdateAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → updates category")]
        public async Task Update_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName,
                FlagActive = true
            };
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName,
                FlagActive = true
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName,
                FlagActive = true
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Category not found → error(404)")]
        public async Task Update_UTCID02_NotFound()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = 999L,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category { CategoryID = 999L };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Collections.Generic.KeyNotFoundException("Category not found"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → error(500)")]
        public async Task Update_UTCID03_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category { CategoryID = ValidCategoryId };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Database error", new Exception()));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: CategoryId = 0 → not found")]
        public async Task Update_UTCID04_ZeroId()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = 0,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category { CategoryID = 0 };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Collections.Generic.KeyNotFoundException("Category not found"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Negative CategoryId → not found")]
        public async Task Update_UTCID05_NegativeId()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = -1,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category { CategoryID = -1 };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Collections.Generic.KeyNotFoundException("Category not found"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Empty category name → validation error")]
        public async Task Update_UTCID06_EmptyName()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ""
            };
            var category = new Mst_Category { CategoryID = ValidCategoryId, CategoryName = "" };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name is required"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID07 - Abnormal: Null category name → validation error")]
        public async Task Update_UTCID07_NullName()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = null!
            };
            var category = new Mst_Category { CategoryID = ValidCategoryId, CategoryName = null };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name is required"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID08 - Boundary: Very long category name (200 chars) → success")]
        public async Task Update_UTCID08_VeryLongName()
        {
            var mocks = CreateFullMocks();
            var longName = new string('a', 200);
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = longName
            };
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = longName
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = ValidCategoryId,
                CategoryName = longName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.CategoryName.Should().Be(longName);
        }

        [Fact(DisplayName = "UTCID09 - Abnormal: Duplicate category name → conflict error")]
        public async Task Update_UTCID09_DuplicateName()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category { CategoryID = ValidCategoryId, CategoryName = ValidCategoryName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name already exists"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID10 - Normal: Update FlagActive = false → success")]
        public async Task Update_UTCID10_FlagActiveFalse()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName,
                FlagActive = false
            };
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName,
                FlagActive = false
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName,
                FlagActive = false
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.FlagActive.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID11 - Normal: UserId from GetEmail when GetUserName is null → success")]
        public async Task Update_UTCID11_UserIdFromEmail()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns("user@example.com");
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID12 - Exception: Generic exception → error(500)")]
        public async Task Update_UTCID12_GenericException()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstCategoryRequest
            {
                CategoryID = ValidCategoryId,
                CategoryName = ValidCategoryName
            };
            var category = new Mst_Category { CategoryID = ValidCategoryId };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi cập nhật category");
        }
    }

    internal record MstCategoryServiceUpdateAccountTestsFullMocks(
        MstCategoryService Service,
        Mock<IBaseRepository<Mst_Category>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
