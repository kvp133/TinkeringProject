using FluentAssertions;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Bunny
{
    /// <summary>
    /// UT-GenerateSignedPlayerUrl: BunnyService.GenerateSignedPlayerUrl tests
    /// </summary>
    public class BunnyServiceGenerateSignedPlayerUrlAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Generates signed player URL successfully")]
        public void GenerateSignedPlayerUrl_UTCID01_Success()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            var bunnyVideoId = "video-123";
            var expirationMinutes = 60;

            // Act
            var result = mocks.Service.GenerateSignedPlayerUrl(bunnyVideoId, expirationMinutes);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().Contain("bcdn_token=");
            result.Should().Contain("expires=");
            result.Should().Contain(bunnyVideoId);
            result.Should().Contain("playlist.m3u8");
        }

        [Fact(DisplayName = "UTCID02 - Boundary: Default expiration (60 minutes)")]
        public void GenerateSignedPlayerUrl_UTCID02_BoundaryDefaultExpiration()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            var bunnyVideoId = "video-123";

            // Act
            var result = mocks.Service.GenerateSignedPlayerUrl(bunnyVideoId);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().Contain("bcdn_token=");
            result.Should().Contain("expires=");
        }

        [Fact(DisplayName = "UTCID03 - Exception: Missing configuration → throws")]
        public void GenerateSignedPlayerUrl_UTCID03_ExceptionMissingConfig()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            mocks.Configuration.Setup(c => c["Bunny:LibraryId"]).Returns((string?)null);
            mocks.Configuration.Setup(c => c["Bunny:TokenSecurityKey"]).Returns((string?)null);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                mocks.Service.GenerateSignedPlayerUrl("video-123"));
        }
    }
}

