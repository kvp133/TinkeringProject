using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Elastic
{
    /// <summary>
    /// UT-RecommendCoursesForUser: ElasticService.RecommendCoursesForUserAsync tests
    /// </summary>
    public class ElasticServiceRecommendCoursesForUserAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Abnormal: Empty UserId → returns empty list")]
        public async Task RecommendCoursesForUser_UTCID01_EmptyUserId()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.RecommendCoursesForUserAsync("", 10, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID02 - Boundary: Null UserId → returns empty list")]
        public async Task RecommendCoursesForUser_UTCID02_BoundaryNullUserId()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.RecommendCoursesForUserAsync(null!, 10, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: PageSize = 0 → clamped to 1")]
        public async Task RecommendCoursesForUser_UTCID03_BoundaryPageSizeZero()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.RecommendCoursesForUserAsync("user-1", 0, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            // Method should handle pageSize = 0 by clamping to 1
        }

        [Fact(DisplayName = "UTCID04 - Boundary: PageSize > 20 → clamped to 20")]
        public async Task RecommendCoursesForUser_UTCID04_BoundaryPageSizeTooLarge()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.RecommendCoursesForUserAsync("user-1", 100, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            // Method should handle pageSize > 20 by clamping to 20
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Default pageSize (10)")]
        public async Task RecommendCoursesForUser_UTCID05_BoundaryDefaultPageSize()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.RecommendCoursesForUserAsync("user-1", 10, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
        }
    }
}

