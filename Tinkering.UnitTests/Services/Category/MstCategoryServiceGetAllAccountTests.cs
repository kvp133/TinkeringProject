using System;
using System.Collections.Generic;
using System.Linq;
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
    /// UT-GetAll: Matrix-based tests for MstCategoryService.GetAllAsync.
    /// </summary>
    public class MstCategoryServiceGetAllAccountTests
    {
        private static MstCategoryServiceGetAllAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceGetAllAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success with categories → returns list")]
        public async Task GetAll_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var categories = new List<Mst_Category>
            {
                new()
                {
                    CategoryID = 1,
                    CategoryName = "Programming",
                    FlagActive = true
                },
                new()
                {
                    CategoryID = 2,
                    CategoryName = "Design",
                    FlagActive = true
                }
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Programming" },
                new() { CategoryID = 2, CategoryName = "Design" }
            };

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCount(2);
        }

        [Fact(DisplayName = "UTCID02 - Normal: Success with empty list → returns empty")]
        public async Task GetAll_UTCID02_EmptyList()
        {
            var mocks = CreateFullMocks();
            var categories = new List<Mst_Category>();
            var categoryDtos = new List<MstCategoryDto>();

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → error(500)")]
        public async Task GetAll_UTCID03_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi lấy danh sách category");
        }

        [Fact(DisplayName = "UTCID04 - Normal: Large list (100 categories) → returns all")]
        public async Task GetAll_UTCID04_LargeList()
        {
            var mocks = CreateFullMocks();
            var categories = Enumerable.Range(1, 100).Select(i => new Mst_Category
            {
                CategoryID = i,
                CategoryName = $"Category {i}",
                FlagActive = true
            }).ToList();
            var categoryDtos = categories.Select(c => new MstCategoryDto
            {
                CategoryID = c.CategoryID,
                CategoryName = c.CategoryName
            }).ToList();

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(100);
        }

        [Fact(DisplayName = "UTCID05 - Normal: Mixed active/inactive categories → returns all")]
        public async Task GetAll_UTCID05_MixedActiveInactive()
        {
            var mocks = CreateFullMocks();
            var categories = new List<Mst_Category>
            {
                new() { CategoryID = 1, CategoryName = "Active", FlagActive = true },
                new() { CategoryID = 2, CategoryName = "Inactive", FlagActive = false }
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Active", FlagActive = true },
                new() { CategoryID = 2, CategoryName = "Inactive", FlagActive = false }
            };

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(2);
        }
    }

    internal record MstCategoryServiceGetAllAccountTestsFullMocks(
        MstCategoryService Service,
        Mock<IBaseRepository<Mst_Category>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
