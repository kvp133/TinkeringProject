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
    /// UT-Create: Matrix-based tests for MstCategoryService.CreateAsync.
    /// </summary>
    public class MstCategoryServiceCreateAccountTests
    {
        private const string ValidCategoryName = "Programming";
        private const string ValidUserId = "user-1";

        private static MstCategoryServiceCreateAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceCreateAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → creates category")]
        public async Task Create_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName,
                CreateBy = ValidUserId
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.CategoryName.Should().Be(ValidCategoryName);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Empty category name → validation error")]
        public async Task Create_UTCID02_EmptyName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = "" };
            var category = new Mst_Category { CategoryName = "" };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name is required"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → error(500)")]
        public async Task Create_UTCID03_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category { CategoryName = ValidCategoryName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Database error", new Exception()));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Null category name → validation error")]
        public async Task Create_UTCID04_NullName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = null! };
            var category = new Mst_Category { CategoryName = null };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name is required"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Whitespace category name → validation error")]
        public async Task Create_UTCID05_WhitespaceName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = "   " };
            var category = new Mst_Category { CategoryName = "   " };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name is required"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very long category name (200 chars) → success")]
        public async Task Create_UTCID06_VeryLongName()
        {
            var mocks = CreateFullMocks();
            var longName = new string('a', 200);
            var request = new CreateMstCategoryRequest { CategoryName = longName };
            var category = new Mst_Category
            {
                CategoryID = 1,
                CategoryName = longName,
                CreateBy = ValidUserId
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = 1,
                CategoryName = longName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.CategoryName.Should().Be(longName);
        }

        [Fact(DisplayName = "UTCID07 - Abnormal: Duplicate category name → conflict error")]
        public async Task Create_UTCID07_DuplicateName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category { CategoryName = ValidCategoryName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Category name already exists"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
            result.Message.Should().Contain("already exists");
        }

        [Fact(DisplayName = "UTCID08 - Normal: UserId from GetEmail when GetUserName is null → success")]
        public async Task Create_UTCID08_UserIdFromEmail()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName,
                CreateBy = "user@example.com"
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns("user@example.com");
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID09 - Normal: UserId from GetUserId when GetUserName and GetEmail are null → success")]
        public async Task Create_UTCID09_UserIdFromGetUserId()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName,
                CreateBy = "user-123"
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-123");
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID10 - Normal: UserId = System when all user methods return null → success")]
        public async Task Create_UTCID10_UserIdSystem()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName,
                CreateBy = "System"
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = 1,
                CategoryName = ValidCategoryName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID11 - Exception: Generic exception → error(500)")]
        public async Task Create_UTCID11_GenericException()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstCategoryRequest { CategoryName = ValidCategoryName };
            var category = new Mst_Category { CategoryName = ValidCategoryName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi tạo category");
        }

        [Fact(DisplayName = "UTCID12 - Boundary: Category name with special characters → success")]
        public async Task Create_UTCID12_SpecialCharacters()
        {
            var mocks = CreateFullMocks();
            var specialName = "C++ & .NET Framework";
            var request = new CreateMstCategoryRequest { CategoryName = specialName };
            var category = new Mst_Category
            {
                CategoryID = 1,
                CategoryName = specialName,
                CreateBy = ValidUserId
            };
            var categoryDto = new MstCategoryDto
            {
                CategoryID = 1,
                CategoryName = specialName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Category>(request)).Returns(category);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Category>(), It.IsAny<CancellationToken>())).ReturnsAsync(category);
            mocks.Mapper.Setup(m => m.Map<MstCategoryDto>(category)).Returns(categoryDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.CategoryName.Should().Be(specialName);
        }
    }

    internal record MstCategoryServiceCreateAccountTestsFullMocks(
        MstCategoryService Service,
        Mock<IBaseRepository<Mst_Category>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
