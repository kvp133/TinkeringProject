using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.File
{
    /// <summary>
    /// UT-Get: FileService.GetAsync tests
    /// </summary>
    public class FileServiceGetAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns public file")]
        public async Task Get_UTCID01_PublicFile()
        {
            // Arrange
            var mocks = FileServiceTestHelper.Create();
            var fileId = 1L;
            var file = new Sys_File
            {
                FileId = fileId,
                FileName = "public.txt",
                IsPrivate = false,
                FlagActive = true
            };

            mocks.DbContext.Sys_Files.Add(file);
            await mocks.DbContext.SaveChangesAsync();

            // Act
            var result = await mocks.Service.GetAsync(fileId, "any-user", true, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result!.FileId.Should().Be(fileId);
            result.IsPrivate.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Normal: Owner can access own private file")]
        public async Task Get_UTCID02_OwnerAccessPrivateFile()
        {
            // Arrange
            var mocks = FileServiceTestHelper.Create();
            var fileId = 1L;
            var userId = "owner-1";
            var file = new Sys_File
            {
                FileId = fileId,
                FileName = "private.txt",
                OwnerUserId = userId,
                IsPrivate = true,
                FlagActive = true
            };

            mocks.DbContext.Sys_Files.Add(file);
            await mocks.DbContext.SaveChangesAsync();

            // Act
            var result = await mocks.Service.GetAsync(fileId, userId, true, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result!.FileId.Should().Be(fileId);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: File not found → null")]
        public async Task Get_UTCID03_NotFound()
        {
            // Arrange
            var mocks = FileServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.GetAsync(999, "user-1", true, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Non-owner cannot access private file → null")]
        public async Task Get_UTCID04_NonOwnerCannotAccessPrivate()
        {
            // Arrange
            var mocks = FileServiceTestHelper.Create();
            var fileId = 1L;
            var file = new Sys_File
            {
                FileId = fileId,
                OwnerUserId = "owner-1",
                IsPrivate = true,
                FlagActive = true
            };

            mocks.DbContext.Sys_Files.Add(file);
            await mocks.DbContext.SaveChangesAsync();

            // Act
            var result = await mocks.Service.GetAsync(fileId, "other-user", true, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: FileID = 0 → null")]
        public async Task Get_UTCID05_BoundaryFileIdZero()
        {
            // Arrange
            var mocks = FileServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.GetAsync(0, "user-1", true, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID06 - Boundary: includePrivateOwned = false → null for private")]
        public async Task Get_UTCID06_BoundaryIncludePrivateOwnedFalse()
        {
            // Arrange
            var mocks = FileServiceTestHelper.Create();
            var fileId = 1L;
            var userId = "owner-1";
            var file = new Sys_File
            {
                FileId = fileId,
                OwnerUserId = userId,
                IsPrivate = true,
                FlagActive = true
            };

            mocks.DbContext.Sys_Files.Add(file);
            await mocks.DbContext.SaveChangesAsync();

            // Act
            var result = await mocks.Service.GetAsync(fileId, userId, false, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }
    }
}

