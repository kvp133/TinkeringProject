using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Xunit;

namespace Tinkering.UnitTests.Services.Level
{
    /// <summary>
    /// UT-Delete: Matrix-based tests for MstLevelService.DeleteAsync.
    /// </summary>
    public class MstLevelServiceDeleteAccountTests
    {
        private const long ValidLevelId = 1L;
        private const long NonExistentLevelId = 999L;

        private static MstLevelServiceDeleteAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<AutoMapper.IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceDeleteAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → deletes level")]
        public async Task Delete_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = "Beginner"
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Repo.Setup(r => r.RemoveAsync(level, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await mocks.Service.DeleteAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Level not found → error(404)")]
        public async Task Delete_UTCID02_NotFound()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(NonExistentLevelId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.DeleteAsync(NonExistentLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Boundary: LevelId = 0 → not found")]
        public async Task Delete_UTCID03_ZeroId()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.DeleteAsync(0, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → error(500)")]
        public async Task Delete_UTCID04_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            var level = new Mst_Level { LevelID = ValidLevelId };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Repo.Setup(r => r.RemoveAsync(level, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Database error", new Exception()));

            var result = await mocks.Service.DeleteAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Negative LevelId → not found")]
        public async Task Delete_UTCID05_NegativeId()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.DeleteAsync(-1, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very large LevelId → not found")]
        public async Task Delete_UTCID06_VeryLargeId()
        {
            var mocks = CreateFullMocks();
            var veryLargeId = long.MaxValue;
            mocks.Repo.Setup(r => r.GetByIdAsync(veryLargeId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.DeleteAsync(veryLargeId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Normal: Delete inactive level → success")]
        public async Task Delete_UTCID07_InactiveLevel()
        {
            var mocks = CreateFullMocks();
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = "Beginner",
                FlagActive = false
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Repo.Setup(r => r.RemoveAsync(level, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await mocks.Service.DeleteAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID08 - Exception: Generic exception → error(500)")]
        public async Task Delete_UTCID08_GenericException()
        {
            var mocks = CreateFullMocks();
            var level = new Mst_Level { LevelID = ValidLevelId };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Repo.Setup(r => r.RemoveAsync(level, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            var result = await mocks.Service.DeleteAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Không thể xóa level");
        }
    }

    internal record MstLevelServiceDeleteAccountTestsFullMocks(
        MstLevelService Service,
        Mock<IBaseRepository<Mst_Level>> Repo,
        Mock<AutoMapper.IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
