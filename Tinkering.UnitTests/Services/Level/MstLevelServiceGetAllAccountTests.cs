using System;
using System.Collections.Generic;
using System.Linq;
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
    /// UT-GetAll: Matrix-based tests for MstLevelService.GetAllAsync.
    /// </summary>
    public class MstLevelServiceGetAllAccountTests
    {
        private static MstLevelServiceGetAllAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceGetAllAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success with levels → returns list")]
        public async Task GetAll_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var levels = new List<Mst_Level>
            {
                new()
                {
                    LevelID = 1,
                    LevelName = "Beginner",
                    FlagActive = true
                },
                new()
                {
                    LevelID = 2,
                    LevelName = "Intermediate",
                    FlagActive = true
                }
            };
            var levelDtos = new List<MstLevelDto>
            {
                new() { LevelID = 1, LevelName = "Beginner" },
                new() { LevelID = 2, LevelName = "Intermediate" }
            };

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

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
            var levels = new List<Mst_Level>();
            var levelDtos = new List<MstLevelDto>();

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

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
            result.Message.Should().Contain("Lỗi lấy danh sách level");
        }

        [Fact(DisplayName = "UTCID04 - Normal: Large list (100 levels) → returns all")]
        public async Task GetAll_UTCID04_LargeList()
        {
            var mocks = CreateFullMocks();
            var levels = Enumerable.Range(1, 100).Select(i => new Mst_Level
            {
                LevelID = i,
                LevelName = $"Level {i}",
                FlagActive = true
            }).ToList();
            var levelDtos = levels.Select(l => new MstLevelDto
            {
                LevelID = l.LevelID,
                LevelName = l.LevelName
            }).ToList();

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(100);
        }

        [Fact(DisplayName = "UTCID05 - Normal: Mixed active/inactive levels → returns all")]
        public async Task GetAll_UTCID05_MixedActiveInactive()
        {
            var mocks = CreateFullMocks();
            var levels = new List<Mst_Level>
            {
                new() { LevelID = 1, LevelName = "Active", FlagActive = true },
                new() { LevelID = 2, LevelName = "Inactive", FlagActive = false }
            };
            var levelDtos = new List<MstLevelDto>
            {
                new() { LevelID = 1, LevelName = "Active", FlagActive = true },
                new() { LevelID = 2, LevelName = "Inactive", FlagActive = false }
            };

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

            var result = await mocks.Service.GetAllAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(2);
        }
    }

    internal record MstLevelServiceGetAllAccountTestsFullMocks(
        MstLevelService Service,
        Mock<IBaseRepository<Mst_Level>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
