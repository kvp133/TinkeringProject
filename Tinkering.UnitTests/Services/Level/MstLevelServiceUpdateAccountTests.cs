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
    /// UT-Update: Matrix-based tests for MstLevelService.UpdateAsync.
    /// </summary>
    public class MstLevelServiceUpdateAccountTests
    {
        private const long ValidLevelId = 1L;
        private const string ValidLevelName = "Beginner";
        private const string ValidUserId = "user-1";

        private static MstLevelServiceUpdateAccountTestsFullMocks CreateFullMocks()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var svc = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceUpdateAccountTestsFullMocks(svc, repo, mapper, currentUser);
        }

        [Fact(DisplayName = "UTCID01 - Normal: Success → updates level")]
        public async Task Update_UTCID01_Success()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName,
                FlagActive = true
            };
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName,
                FlagActive = true
            };
            var levelDto = new MstLevelDto
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName,
                FlagActive = true
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Level not found → error(404)")]
        public async Task Update_UTCID02_NotFound()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = 999L,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level { LevelID = 999L };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Collections.Generic.KeyNotFoundException("Level not found"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → error(500)")]
        public async Task Update_UTCID03_DatabaseFailure()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level { LevelID = ValidLevelId };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Database error", new Exception()));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: LevelId = 0 → not found")]
        public async Task Update_UTCID04_ZeroId()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = 0,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level { LevelID = 0 };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Collections.Generic.KeyNotFoundException("Level not found"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Negative LevelId → not found")]
        public async Task Update_UTCID05_NegativeId()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = -1,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level { LevelID = -1 };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Collections.Generic.KeyNotFoundException("Level not found"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Empty level name → validation error")]
        public async Task Update_UTCID06_EmptyName()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ""
            };
            var level = new Mst_Level { LevelID = ValidLevelId, LevelName = "" };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name is required"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID07 - Abnormal: Null level name → validation error")]
        public async Task Update_UTCID07_NullName()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = null!
            };
            var level = new Mst_Level { LevelID = ValidLevelId, LevelName = null };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name is required"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID08 - Boundary: Very long level name (200 chars) → success")]
        public async Task Update_UTCID08_VeryLongName()
        {
            var mocks = CreateFullMocks();
            var longName = new string('a', 200);
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = longName
            };
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = longName
            };
            var levelDto = new MstLevelDto
            {
                LevelID = ValidLevelId,
                LevelName = longName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.LevelName.Should().Be(longName);
        }

        [Fact(DisplayName = "UTCID09 - Abnormal: Duplicate level name → conflict error")]
        public async Task Update_UTCID09_DuplicateName()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level { LevelID = ValidLevelId, LevelName = ValidLevelName };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Level name already exists"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(409);
        }

        [Fact(DisplayName = "UTCID10 - Normal: Update FlagActive = false → success")]
        public async Task Update_UTCID10_FlagActiveFalse()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName,
                FlagActive = false
            };
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName,
                FlagActive = false
            };
            var levelDto = new MstLevelDto
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName,
                FlagActive = false
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data!.FlagActive.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID11 - Normal: UserId from GetEmail when GetUserName is null → success")]
        public async Task Update_UTCID11_UserIdFromEmail()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName
            };
            var levelDto = new MstLevelDto
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName
            };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns((string?)null);
            mocks.CurrentUser.Setup(c => c.GetEmail()).Returns("user@example.com");
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>())).ReturnsAsync(level);
            mocks.Mapper.Setup(m => m.Map<MstLevelDto>(level)).Returns(levelDto);

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID12 - Exception: Generic exception → error(500)")]
        public async Task Update_UTCID12_GenericException()
        {
            var mocks = CreateFullMocks();
            var request = new UpdateMstLevelRequest
            {
                LevelID = ValidLevelId,
                LevelName = ValidLevelName
            };
            var level = new Mst_Level { LevelID = ValidLevelId };

            mocks.CurrentUser.Setup(c => c.GetUserName()).Returns(ValidUserId);
            mocks.Mapper.Setup(m => m.Map<Mst_Level>(request)).Returns(level);
            mocks.Repo.Setup(r => r.UpdateAsync(It.IsAny<Mst_Level>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Unexpected error"));

            var result = await mocks.Service.UpdateAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi cập nhật level");
        }
    }

    internal record MstLevelServiceUpdateAccountTestsFullMocks(
        MstLevelService Service,
        Mock<IBaseRepository<Mst_Level>> Repo,
        Mock<IMapper> Mapper,
        Mock<ICurrentUserService> CurrentUser);
}
