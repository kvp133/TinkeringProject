using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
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
    /// UT-GetById: Matrix-based tests for MstCategoryService.GetByIdAsync.
    /// </summary>
    public class MstCategoryServiceGetByIdAccountTests
    {
        private const long ValidCategoryId = 1L;
        private const long NonExistentCategoryId = 999L;

        private static MstCategoryServiceGetByIdAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceGetByIdAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → returns category")]
        public async Task GetById_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = "Programming",
                FlagActive = true
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = ValidCategoryId,
                CategoryName = "Programming",
                FlagActive = true
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.GetByIdAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.CategoryID.Should().Be(ValidCategoryId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Category not found → error(404)")]
        public async Task GetById_UTCID02_NotFound()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(NonExistentCategoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.GetByIdAsync(NonExistentCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("Không tìm thấy");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: CategoryId = 0 → not found")]
        public async Task GetById_UTCID03_ZeroId()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.GetByIdAsync(0, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → error(500)")]
        public async Task GetById_UTCID04_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await mocks.Service.GetByIdAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Negative CategoryId → not found")]
        public async Task GetById_UTCID05_NegativeId()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.GetByIdAsync(-1, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very large CategoryId → not found")]
        public async Task GetById_UTCID06_VeryLargeId()
        {
            var mocks = CreateFullMocks();
            var veryLargeId = long.MaxValue;
            mocks.Repo.Setup(r => r.GetByIdAsync(veryLargeId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Category?)null);

            var result = await mocks.Service.GetByIdAsync(veryLargeId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Normal: Get inactive category → success")]
        public async Task GetById_UTCID07_InactiveCategory()
        {
            var mocks = CreateFullMocks();
            var category = new Mst_Category
            {
                CategoryID = ValidCategoryId,
                CategoryName = "Programming",
                FlagActive = false
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = ValidCategoryId,
                CategoryName = "Programming",
                FlagActive = false
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.GetByIdAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.FlagActive.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID08 - Exception: Task cancelled → error(500)")]
        public async Task GetById_UTCID08_TaskCancelled()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(ValidCategoryId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TaskCanceledException("Operation was cancelled"));

            var result = await mocks.Service.GetByIdAsync(ValidCategoryId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }
    }

    internal record MstCategoryServiceGetByIdAccountTestsFullMocks(
        MstCategoryService Service,
        Mock<IBaseRepository<Mst_Category>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
