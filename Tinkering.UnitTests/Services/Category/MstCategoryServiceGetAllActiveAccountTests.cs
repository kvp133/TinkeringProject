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
    /// UT-GetAllActive: Matrix-based tests for MstCategoryService.GetAllActiveAsync.
    /// </summary>
    public class MstCategoryServiceGetAllActiveAccountTests
    {
        private static MstCategoryServiceGetAllActiveAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceGetAllActiveAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success with active categories → returns list")]
        public async Task GetAllActive_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var categories = new List<Mst_Category>
            {
                new()
                {
                    CategoryID = 1,
                    CategoryName = "Programming",
                    FlagActive = true
                }
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCount(1);
            result.Data.All(c => c.FlagActive).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID02 - Normal: Success with empty list → returns empty")]
        public async Task GetAllActive_UTCID02_EmptyList()
        {
            var mocks = CreateFullMocks();
            var categories = new List<Mst_Category>();
            var categoryDtos = new List<MstCategoryDto>();

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → error(500)")]
        public async Task GetAllActive_UTCID03_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi lấy danh sách category");
        }

        [Fact(DisplayName = "UTCID04 - Normal: Large list (50 active categories) → returns all")]
        public async Task GetAllActive_UTCID04_LargeList()
        {
            var mocks = CreateFullMocks();
            var categories = Enumerable.Range(1, 50).Select(i => new Mst_Category
            {
                CategoryID = i,
                CategoryName = $"Category {i}",
                FlagActive = true
            }).ToList();
            var categoryDtos = categories.Select(c => new MstCategoryDto
            {
                CategoryID = c.CategoryID,
                CategoryName = c.CategoryName,
                FlagActive = true
            }).ToList();

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(50);
            result.Data.All(c => c.FlagActive).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID05 - Normal: Multiple active categories → returns all active")]
        public async Task GetAllActive_UTCID05_MultipleActive()
        {
            var mocks = CreateFullMocks();
            var categories = new List<Mst_Category>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = true },
                new() { CategoryID = 2, CategoryName = "Design", FlagActive = true },
                new() { CategoryID = 3, CategoryName = "Business", FlagActive = true }
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = true },
                new() { CategoryID = 2, CategoryName = "Design", FlagActive = true },
                new() { CategoryID = 3, CategoryName = "Business", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(3);
            result.Data.All(c => c.FlagActive).Should().BeTrue();
        }
    }

    internal record MstCategoryServiceGetAllActiveAccountTestsFullMocks(
        MstCategoryService Service,
        Mock<IBaseRepository<Mst_Category>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
