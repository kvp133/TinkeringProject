using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Video
{
    /// <summary>
    /// UT-GetVideoInfo: VideoService.GetVideoInfoAsync tests
    /// </summary>
    public class VideoServiceGetVideoInfoAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns video info")]
        public async Task GetVideoInfo_UTCID01_Success()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var videoId = 1L;
            var video = new Mst_Video
            {
                VideoId = videoId,
                Title = "Test Video",
                OwnerUserId = "user-1",
                FlagActive = true
            };

            mocks.VideoRepo.Setup(r => r.GetByIdAsync(videoId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(video);

            // Act
            var result = await mocks.Service.GetVideoInfoAsync(videoId, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result!.VideoId.Should().Be(videoId);
            result.Title.Should().Be("Test Video");
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Video not found → null")]
        public async Task GetVideoInfo_UTCID02_NotFound()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            mocks.VideoRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Video?)null);

            // Act
            var result = await mocks.Service.GetVideoInfoAsync(999, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: VideoID = 0 → null")]
        public async Task GetVideoInfo_UTCID03_BoundaryVideoIdZero()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            mocks.VideoRepo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Video?)null);

            // Act
            var result = await mocks.Service.GetVideoInfoAsync(0, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Negative VideoID → null")]
        public async Task GetVideoInfo_UTCID04_BoundaryNegativeVideoId()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            mocks.VideoRepo.Setup(r => r.GetByIdAsync(-1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Video?)null);

            // Act
            var result = await mocks.Service.GetVideoInfoAsync(-1, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID05 - Exception: Database failure → throws")]
        public async Task GetVideoInfo_UTCID05_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            mocks.VideoRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Database connection timeout"));

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(async () =>
                await mocks.Service.GetVideoInfoAsync(1, CancellationToken.None));
        }
    }
}

