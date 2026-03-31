using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Category
{
    /// <summary>
    /// UT-Delete: Matrix-based tests for MstCategoryService.DeleteAsync.
    /// </summary>
    public class MstCategoryServiceDeleteAccountTests
    {
        private const long ValidCategoryId = 1L;
        private const long NonExistentCategoryId = 999L;

        [Fact(DisplayName = "UTCID01 - Normal: Success → deletes category")]
        public async Task Delete_UTCID01_Success()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = "Programming"
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Repo.Setup(r => r.RemoveAsync(category, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await mocks.Service.DeleteAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Category not found → error(404)")]
        public async Task Delete_UTCID02_NotFound()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetByIdAsync(NonExistentCategoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.DeleteAsync(NonExistentCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Boundary: CategoryId = 0 → not found")]
        public async Task Delete_UTCID03_ZeroId()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.DeleteAsync(0, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → error(500)")]
        public async Task Delete_UTCID04_DatabaseFailure()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            var category = new Mst_Category { CategoryID = ValidCategoryId };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Repo.Setup(r => r.RemoveAsync(category, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Database error", new Exception()));

            var result = await mocks.Service.DeleteAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Negative CategoryId → not found")]
        public async Task Delete_UTCID05_NegativeId()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.DeleteAsync(-1, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very large CategoryId → not found")]
        public async Task Delete_UTCID06_VeryLargeId()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            var veryLargeId = long.MaxValue;
            mocks.Repo.Setup(r => r.GetByIdAsync(veryLargeId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.DeleteAsync(veryLargeId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Normal: Delete inactive category → success")]
        public async Task Delete_UTCID07_InactiveCategory()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = "Programming",
                FlagActive = false
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Repo.Setup(r => r.RemoveAsync(category, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await mocks.Service.DeleteAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID08 - Exception: Generic exception → error(500)")]
        public async Task Delete_UTCID08_GenericException()
        {
            var mocks = MstCategoryServiceTestHelper.Create();
            var category = new Mst_Category { CategoryID = ValidCategoryId };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Repo.Setup(r => r.RemoveAsync(category, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            var result = await mocks.Service.DeleteAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Không thể xóa lĩnh vực");
        }
    }
}
