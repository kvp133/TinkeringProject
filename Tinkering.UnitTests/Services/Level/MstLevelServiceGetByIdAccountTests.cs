using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.MstLevel;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Xunit;
using IMapper = AutoMapper.IMapper;

namespace Tinkering.UnitTests.Services.Level
{
    /// <summary>
    /// UT-GetById: Matrix-based tests for MstLevelService.GetByIdAsync.
    /// </summary>
    public class MstLevelServiceGetByIdAccountTests
    {
        private const long ValidLevelId = 1L;
        private const long NonExistentLevelId = 999L;

        private static MstLevelServiceGetByIdAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceGetByIdAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → returns level")]
        public async Task GetById_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = "Beginner",
                FlagActive = true
            };
            var levelDto = new MstLevelDto
            {
                LevelID = ValidLevelId,
                LevelName = "Beginner",
                FlagActive = true
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.GetByIdAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.LevelID.Should().Be(ValidLevelId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Level not found → error(404)")]
        public async Task GetById_UTCID02_NotFound()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(NonExistentLevelId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.GetByIdAsync(NonExistentLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
            result.Message.Should().Contain("Không tìm thấy");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: LevelId = 0 → not found")]
        public async Task GetById_UTCID03_ZeroId()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.GetByIdAsync(0, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → error(500)")]
        public async Task GetById_UTCID04_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await mocks.Service.GetByIdAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Negative LevelId → not found")]
        public async Task GetById_UTCID05_NegativeId()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.GetByIdAsync(-1, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very large LevelId → not found")]
        public async Task GetById_UTCID06_VeryLargeId()
        {
            var mocks = CreateFullMocks();
            var veryLargeId = long.MaxValue;
            mocks.Repo.Setup(r => r.GetByIdAsync(veryLargeId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Level?)null);

            var result = await mocks.Service.GetByIdAsync(veryLargeId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Normal: Get inactive level → success")]
        public async Task GetById_UTCID07_InactiveLevel()
        {
            var mocks = CreateFullMocks();
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = "Beginner",
                FlagActive = false
            };
            var levelDto = new MstLevelDto
            {
                LevelID = ValidLevelId,
                LevelName = "Beginner",
                FlagActive = false
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.GetByIdAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.FlagActive.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID08 - Exception: Task cancelled → error(500)")]
        public async Task GetById_UTCID08_TaskCancelled()
        {
            var mocks = CreateFullMocks();
            mocks.Repo.Setup(r => r.GetByIdAsync(ValidLevelId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TaskCanceledException("Operation was cancelled"));

            var result = await mocks.Service.GetByIdAsync(ValidLevelId, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }
    }

    internal record MstLevelServiceGetByIdAccountTestsFullMocks(
        MstLevelService Service,
        Mock<IBaseRepository<Mst_Level>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
