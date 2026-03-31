using FluentAssertions;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Bunny
{
    /// <summary>
    /// UT-GenerateSignedUrl: BunnyService.GenerateSignedUrl tests
    /// </summary>
    public class BunnyServiceGenerateSignedUrlAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Generates signed URL successfully")]
        public void GenerateSignedUrl_UTCID01_Success()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            var bunnyVideoId = "video-123";
            var expirationMinutes = 60;

            // Act
            var result = mocks.Service.GenerateSignedUrl(bunnyVideoId, expirationMinutes);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().Contain("token=");
            result.Should().Contain("expires=");
            result.Should().Contain(bunnyVideoId);
        }

        [Fact(DisplayName = "UTCID02 - Boundary: Default expiration (60 minutes)")]
        public void GenerateSignedUrl_UTCID02_BoundaryDefaultExpiration()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            var bunnyVideoId = "video-123";

            // Act
            var result = mocks.Service.GenerateSignedUrl(bunnyVideoId);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().Contain("token=");
            result.Should().Contain("expires=");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Custom expiration minutes")]
        public void GenerateSignedUrl_UTCID03_BoundaryCustomExpiration()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            var bunnyVideoId = "video-123";
            var expirationMinutes = 120;

            // Act
            var result = mocks.Service.GenerateSignedUrl(bunnyVideoId, expirationMinutes);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().Contain("token=");
            result.Should().Contain("expires=");
        }

        [Fact(DisplayName = "UTCID04 - Exception: Missing configuration → throws")]
        public void GenerateSignedUrl_UTCID04_ExceptionMissingConfig()
        {
            // Arrange
            var mocks = BunnyServiceTestHelper.Create();
            mocks.Configuration.Setup(c => c["Bunny:LibraryId"]).Returns((string?)null);
            mocks.Configuration.Setup(c => c["Bunny:TokenSecurityKey"]).Returns((string?)null);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                mocks.Service.GenerateSignedUrl("video-123"));
        }
    }
}

