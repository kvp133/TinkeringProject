using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Application.Models.DTO;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Elastic
{
    /// <summary>
    /// UT-SearchCoursesByBehavior: ElasticService.SearchCoursesByBehaviorAsync tests
    /// </summary>
    public class ElasticServiceSearchCoursesByBehaviorAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Abnormal: Empty UserId → returns empty result")]
        public async Task SearchCoursesByBehavior_UTCID01_EmptyUserId()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var request = new GetCoursesRequest();

            // Act
            var result = await mocks.Service.SearchCoursesByBehaviorAsync("", request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
        }

        [Fact(DisplayName = "UTCID02 - Boundary: Null request → uses default")]
        public async Task SearchCoursesByBehavior_UTCID02_BoundaryNullRequest()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.SearchCoursesByBehaviorAsync("user-1", null!, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageNumber.Should().BeGreaterThan(0);
            result.PageSize.Should().BeGreaterThan(0);
        }

        [Fact(DisplayName = "UTCID03 - Boundary: PageNumber = 0 → clamped to 1")]
        public async Task SearchCoursesByBehavior_UTCID03_BoundaryPageNumberZero()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var request = new GetCoursesRequest
            {
                PageNumber = 0,
                PageSize = 10
            };

            // Act
            var result = await mocks.Service.SearchCoursesByBehaviorAsync("user-1", request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageNumber.Should().Be(1);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: PageSize = 0 → clamped to 10")]
        public async Task SearchCoursesByBehavior_UTCID04_BoundaryPageSizeZero()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 0
            };

            // Act
            var result = await mocks.Service.SearchCoursesByBehaviorAsync("user-1", request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageSize.Should().Be(10);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: PageSize > 50 → clamped to 50")]
        public async Task SearchCoursesByBehavior_UTCID05_BoundaryPageSizeTooLarge()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var request = new GetCoursesRequest
            {
                PageNumber = 1,
                PageSize = 100
            };

            // Act
            var result = await mocks.Service.SearchCoursesByBehaviorAsync("user-1", request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.PageSize.Should().Be(50);
        }
    }
}

