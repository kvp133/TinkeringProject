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
    /// UT-GetAllActive: Matrix-based tests for MstLevelService.GetAllActiveAsync.
    /// </summary>
    public class MstLevelServiceGetAllActiveAccountTests
    {
        private static MstLevelServiceGetAllActiveAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceGetAllActiveAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success with active levels → returns list")]
        public async Task GetAllActive_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var levels = new List<Mst_Level>
            {
                new()
                {
                    LevelID = 1,
                    LevelName = "Beginner",
                    FlagActive = true
                }
            };
            var levelDtos = new List<MstLevelDto>
            {
                new() { LevelID = 1, LevelName = "Beginner", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Level, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCount(1);
            result.Data.All(l => l.FlagActive).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID02 - Normal: Success with empty list → returns empty")]
        public async Task GetAllActive_UTCID02_EmptyList()
        {
            var mocks = CreateFullMocks();
            var levels = new List<Mst_Level>();
            var levelDtos = new List<MstLevelDto>();

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Level, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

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
            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Level, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi lấy danh sách level");
        }

        [Fact(DisplayName = "UTCID04 - Normal: Large list (50 active levels) → returns all")]
        public async Task GetAllActive_UTCID04_LargeList()
        {
            var mocks = CreateFullMocks();
            var levels = Enumerable.Range(1, 50).Select(i => new Mst_Level
            {
                LevelID = i,
                LevelName = $"Level {i}",
                FlagActive = true
            }).ToList();
            var levelDtos = levels.Select(l => new MstLevelDto
            {
                LevelID = l.LevelID,
                LevelName = l.LevelName,
                FlagActive = true
            }).ToList();

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Level, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(50);
            result.Data.All(l => l.FlagActive).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID05 - Normal: Multiple active levels → returns all active")]
        public async Task GetAllActive_UTCID05_MultipleActive()
        {
            var mocks = CreateFullMocks();
            var levels = new List<Mst_Level>
            {
                new() { LevelID = 1, LevelName = "Beginner", FlagActive = true },
                new() { LevelID = 2, LevelName = "Intermediate", FlagActive = true },
                new() { LevelID = 3, LevelName = "Advanced", FlagActive = true }
            };
            var levelDtos = new List<MstLevelDto>
            {
                new() { LevelID = 1, LevelName = "Beginner", FlagActive = true },
                new() { LevelID = 2, LevelName = "Intermediate", FlagActive = true },
                new() { LevelID = 3, LevelName = "Advanced", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Level, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(levels);
            mocks.Mapper.Setup(m => m.Map<List<MstLevelDto>>(levels)).Returns(levelDtos);

            var result = await mocks.Service.GetAllActiveAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.Should().HaveCount(3);
            result.Data.All(l => l.FlagActive).Should().BeTrue();
        }
    }

    internal record MstLevelServiceGetAllActiveAccountTestsFullMocks(
        MstLevelService Service,
        Mock<IBaseRepository<Mst_Level>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
