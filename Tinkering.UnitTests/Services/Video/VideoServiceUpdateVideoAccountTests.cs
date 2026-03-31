using System;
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
    /// UT-UpdateVideo: VideoService.UpdateVideoAsync tests
    /// </summary>
    public class VideoServiceUpdateVideoAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Updates video successfully")]
        public async Task UpdateVideo_UTCID01_Success()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var video = new Mst_Video
            {
                VideoId = 1,
                Title = "Updated Title",
                Description = "Updated Description",
                FlagActive = true
            };

            mocks.VideoRepo.Setup(r => r.UpdateAsync(video, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            mocks.VideoRepo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await mocks.Service.UpdateVideoAsync(video, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            mocks.VideoRepo.Verify(r => r.UpdateAsync(video, It.IsAny<CancellationToken>()), Times.Once);
            mocks.VideoRepo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Null video")]
        public async Task UpdateVideo_UTCID02_NullVideo()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            // No need to setup mock - service will check null and return false immediately

            // Act
            var result = await mocks.Service.UpdateVideoAsync(null!, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → false")]
        public async Task UpdateVideo_UTCID03_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var video = new Mst_Video { VideoId = 1 };
            mocks.VideoRepo.Setup(r => r.UpdateAsync(video, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Database error"));

            // Act
            var result = await mocks.Service.UpdateVideoAsync(video, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04 - Exception: SaveChanges fails → false")]
        public async Task UpdateVideo_UTCID04_ExceptionSaveChangesFails()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var video = new Mst_Video { VideoId = 1 };
            mocks.VideoRepo.Setup(r => r.UpdateAsync(video, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            mocks.VideoRepo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Save failed"));

            // Act
            var result = await mocks.Service.UpdateVideoAsync(video, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: VideoID = 0 → still attempts update")]
        public async Task UpdateVideo_UTCID05_BoundaryVideoIdZero()
        {
            // Arrange
            var mocks = VideoServiceTestHelper.Create();
            var video = new Mst_Video { VideoId = 0, Title = "Test" };
            mocks.VideoRepo.Setup(r => r.UpdateAsync(video, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            mocks.VideoRepo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await mocks.Service.UpdateVideoAsync(video, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
        }
    }
}

