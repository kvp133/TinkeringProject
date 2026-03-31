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
    /// UT-GetPaged: Matrix-based tests for MstCategoryService.GetPagedAsync.
    /// </summary>
    public class MstCategoryServiceGetPagedAccountTests
    {
        private static MstCategoryServiceGetPagedAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceGetPagedAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success with categories → returns paged result")]
        public async Task GetPaged_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };
            var categories = new List<Mst_Category>
            {
                new() { CategoryID = 1, CategoryName = "Programming" }
            };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = categories,
                TotalCount = 1,
                PageNumber = 1,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Programming" }
            };

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Data.Should().HaveCount(1);
        }

        [Fact(DisplayName = "UTCID02 - Normal: Success with flagActive = true → returns filtered")]
        public async Task GetPaged_UTCID02_WithFilterTrue()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };
            var categories = new List<Mst_Category>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = true }
            };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = categories,
                TotalCount = 1,
                PageNumber = 1,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, true, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID03 - Normal: Success with flagActive = false → returns filtered")]
        public async Task GetPaged_UTCID03_WithFilterFalse()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };
            var categories = new List<Mst_Category>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = false }
            };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = categories,
                TotalCount = 1,
                PageNumber = 1,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 1, CategoryName = "Programming", FlagActive = false }
            };

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, false, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID04 - Normal: Empty result → returns empty list")]
        public async Task GetPaged_UTCID04_EmptyResult()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = new List<Mst_Category>(),
                TotalCount = 0,
                PageNumber = 1,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>();

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(It.IsAny<List<Mst_Category>>())).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Data.Should().BeEmpty();
            result.Data.TotalCount.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: PageNumber = 0 → handled by repository")]
        public async Task GetPaged_UTCID05_ZeroPageNumber()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 0, PageSize = 10 };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = new List<Mst_Category>(),
                TotalCount = 0,
                PageNumber = 0,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>();

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(It.IsAny<List<Mst_Category>>())).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID06 - Boundary: PageSize = 0 → handled by repository")]
        public async Task GetPaged_UTCID06_ZeroPageSize()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 0 };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = new List<Mst_Category>(),
                TotalCount = 0,
                PageNumber = 1,
                PageSize = 0
            };
            var categoryDtos = new List<MstCategoryDto>();

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(It.IsAny<List<Mst_Category>>())).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Very large PageNumber → returns empty")]
        public async Task GetPaged_UTCID07_VeryLargePageNumber()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = int.MaxValue, PageSize = 10 };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = new List<Mst_Category>(),
                TotalCount = 0,
                PageNumber = int.MaxValue,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>();

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(It.IsAny<List<Mst_Category>>())).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID08 - Normal: Multiple pages → returns correct page")]
        public async Task GetPaged_UTCID08_MultiplePages()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 2, PageSize = 10 };
            var categories = new List<Mst_Category>
            {
                new() { CategoryID = 11, CategoryName = "Category 11" }
            };
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = categories,
                TotalCount = 25,
                PageNumber = 2,
                PageSize = 10
            };
            var categoryDtos = new List<MstCategoryDto>
            {
                new() { CategoryID = 11, CategoryName = "Category 11" }
            };

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.PageNumber.Should().Be(2);
            result.Data.TotalCount.Should().Be(25);
        }

        [Fact(DisplayName = "UTCID09 - Normal: Large page size → returns all")]
        public async Task GetPaged_UTCID09_LargePageSize()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 1000 };
            var categories = Enumerable.Range(1, 50).Select(i => new Mst_Category { CategoryID = i, CategoryName = $"Category {i}" }).ToList();
            var pagedResult = new PagedResult<Mst_Category>
            {
                Data = categories,
                TotalCount = 50,
                PageNumber = 1,
                PageSize = 1000
            };
            var categoryDtos = categories.Select(c => new MstCategoryDto { CategoryID = c.CategoryID, CategoryName = c.CategoryName }).ToList();

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);
            mocks.Mapper.Setup(m => m.Map<List<MstCategoryDto>>(categories)).Returns(categoryDtos);

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Data.Should().HaveCount(50);
        }

        [Fact(DisplayName = "UTCID10 - Exception: Database failure → error(500)")]
        public async Task GetPaged_UTCID10_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            mocks.Repo.Setup(r => r.GetPagedAsync(request, It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Category, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi lấy danh sách category phân trang");
        }
    }

    internal record MstCategoryServiceGetPagedAccountTestsFullMocks(
        MstCategoryService Service,
        Mock<IBaseRepository<Mst_Category>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
