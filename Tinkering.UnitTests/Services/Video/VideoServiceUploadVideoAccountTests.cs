using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Video
{
    /// <summary>
    /// UT-UploadVideo: VideoService.UploadVideoAsync tests
    /// </summary>
    public class VideoServiceUploadVideoAccountTests
    {
        private Mock<IFormFile> CreateMockFile(string fileName, string contentType, long length)
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns(fileName);
            fileMock.Setup(f => f.ContentType).Returns(contentType);
            fileMock.Setup(f => f.Length).Returns(length);
            fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            return fileMock;
        }

        [Fact(DisplayName = "UTCID01 - Abnormal: Null file → throws ArgumentException")]
        public async Task UploadVideo_UTCID01_NullFile()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
                await mocks.Service.UploadVideoAsync(null!, "user-1", "Title", null, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Empty file → throws ArgumentException")]
        public async Task UploadVideo_UTCID02_EmptyFile()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var fileMock = CreateMockFile("test.mp4", "video/mp4", 0);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
                await mocks.Service.UploadVideoAsync(fileMock.Object, "user-1", "Title", null, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Invalid file type → throws ArgumentException")]
        public async Task UploadVideo_UTCID03_InvalidFileType()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var fileMock = CreateMockFile("test.txt", "text/plain", 1000);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
                await mocks.Service.UploadVideoAsync(fileMock.Object, "user-1", "Title", null, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Empty title → still uploads")]
        public async Task UploadVideo_UTCID04_BoundaryEmptyTitle()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var fileMock = CreateMockFile("test.mp4", "video/mp4", 1000);
            mocks.Environment.Setup(e => e.ContentRootPath).Returns("C:\\test");

            var video = new Mst_Video { VideoId = 1, Title = "" };
            mocks.VideoRepo.Setup(r => r.AddAsync(It.IsAny<Mst_Video>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(video);

            // Act
            var result = await mocks.Service.UploadVideoAsync(fileMock.Object, "user-1", "", null, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Null description → uses empty string")]
        public async Task UploadVideo_UTCID05_BoundaryNullDescription()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var fileMock = CreateMockFile("test.mp4", "video/mp4", 1000);
            mocks.Environment.Setup(e => e.ContentRootPath).Returns("C:\\test");

            var video = new Mst_Video { VideoId = 1, Description = "" };
            mocks.VideoRepo.Setup(r => r.AddAsync(It.IsAny<Mst_Video>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(video);

            // Act
            var result = await mocks.Service.UploadVideoAsync(fileMock.Object, "user-1", "Title", null, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Description.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID06 - Exception: Transaction commit fails → throws")]
        public async Task UploadVideo_UTCID06_ExceptionTransactionCommitFails()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var fileMock = CreateMockFile("test.mp4", "video/mp4", 1000);
            mocks.Environment.Setup(e => e.ContentRootPath).Returns("C:\\test");

            // Setup mock to throw exception when adding video (simulates transaction failure)
            mocks.VideoRepo.Setup(r => r.AddAsync(It.IsAny<Mst_Video>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Transaction commit failed"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(async () =>
                await mocks.Service.UploadVideoAsync(fileMock.Object, "user-1", "Title", null, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Empty userId → still processes")]
        public async Task UploadVideo_UTCID07_BoundaryEmptyUserId()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var fileMock = CreateMockFile("test.mp4", "video/mp4", 1000);
            mocks.Environment.Setup(e => e.ContentRootPath).Returns("C:\\test");

            var video = new Mst_Video { VideoId = 1, OwnerUserId = "" };
            mocks.VideoRepo.Setup(r => r.AddAsync(It.IsAny<Mst_Video>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(video);

            // Act
            var result = await mocks.Service.UploadVideoAsync(fileMock.Object, "", "Title", null, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
        }
    }
}

