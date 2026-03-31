using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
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
    /// UT-Create: Matrix-based tests for MstLevelService.CreateAsync.
    /// </summary>
    public class MstLevelServiceCreateAccountTests
    {
        private const string ValidLevelName = "Beginner";
        private const string ValidUserId = "user-1";

        private static MstLevelServiceCreateAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceCreateAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → creates level")]
        public async Task Create_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level
            {
                LevelID = 1,
                LevelName = ValidLevelName,
                CreateBy = ValidUserId
            };
            var levelDto = new MstLevelDto
            {
                LevelID = 1,
                LevelName = ValidLevelName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.LevelName.Should().Be(ValidLevelName);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Empty level name → validation error")]
        public async Task Create_UTCID02_EmptyName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = "" };
            var level = new Mst_Level { LevelName = "" };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name is required"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → error(500)")]
        public async Task Create_UTCID03_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level { LevelName = ValidLevelName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Database error", new Exception()));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Null level name → validation error")]
        public async Task Create_UTCID04_NullName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = null! };
            var level = new Mst_Level { LevelName = null };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name is required"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Whitespace level name → validation error")]
        public async Task Create_UTCID05_WhitespaceName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = "   " };
            var level = new Mst_Level { LevelName = "   " };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name is required"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Very long level name (200 chars) → success")]
        public async Task Create_UTCID06_VeryLongName()
        {
            var mocks = CreateFullMocks();
            var longName = new string('a', 200);
            var request = new CreateMstLevelRequest { LevelName = longName };
            var level = new Mst_Level
            {
                LevelID = 1,
                LevelName = longName,
                CreateBy = ValidUserId
            };
            var levelDto = new MstLevelDto
            {
                LevelID = 1,
                LevelName = longName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.LevelName.Should().Be(longName);
        }

        [Fact(DisplayName = "UTCID07 - Abnormal: Duplicate level name → conflict error")]
        public async Task Create_UTCID07_DuplicateName()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level { LevelName = ValidLevelName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name already exists"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
            result.Message.Should().Contain("already exists");
        }

        [Fact(DisplayName = "UTCID08 - Normal: UserId from GetEmail when GetUserName is null → success")]
        public async Task Create_UTCID08_UserIdFromEmail()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level
            {
                LevelID = 1,
                LevelName = ValidLevelName,
                CreateBy = "user@example.com"
            };
            var levelDto = new MstLevelDto
            {
                LevelID = 1,
                LevelName = ValidLevelName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns("user@example.com");
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID09 - Normal: UserId from GetUserId when GetUserName and GetEmail are null → success")]
        public async Task Create_UTCID09_UserIdFromGetUserId()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level
            {
                LevelID = 1,
                LevelName = ValidLevelName,
                CreateBy = "user-123"
            };
            var levelDto = new MstLevelDto
            {
                LevelID = 1,
                LevelName = ValidLevelName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns("user-123");
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID10 - Normal: UserId = System when all user methods return null → success")]
        public async Task Create_UTCID10_UserIdSystem()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level
            {
                LevelID = 1,
                LevelName = ValidLevelName,
                CreateBy = "System"
            };
            var levelDto = new MstLevelDto
            {
                LevelID = 1,
                LevelName = ValidLevelName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetUserId()).Returns((string?)null);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID11 - Exception: Generic exception → error(500)")]
        public async Task Create_UTCID11_GenericException()
        {
            var mocks = CreateFullMocks();
            var request = new CreateMstLevelRequest { LevelName = ValidLevelName };
            var level = new Mst_Level { LevelName = ValidLevelName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi tạo level");
        }

        [Fact(DisplayName = "UTCID12 - Boundary: Level name with special characters → success")]
        public async Task Create_UTCID12_SpecialCharacters()
        {
            var mocks = CreateFullMocks();
            var specialName = "Level 1 - Beginner";
            var request = new CreateMstLevelRequest { LevelName = specialName };
            var level = new Mst_Level
            {
                LevelID = 1,
                LevelName = specialName,
                CreateBy = ValidUserId
            };
            var levelDto = new MstLevelDto
            {
                LevelID = 1,
                LevelName = specialName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.AddAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.LevelName.Should().Be(specialName);
        }
    }

    internal record MstLevelServiceCreateAccountTestsFullMocks(
        MstLevelService Service,
        Mock<IBaseRepository<Mst_Level>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
