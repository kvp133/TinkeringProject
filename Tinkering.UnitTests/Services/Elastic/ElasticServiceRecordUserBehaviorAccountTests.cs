using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Application.Models.DTO;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Elastic
{
    /// <summary>
    /// UT-RecordUserBehavior: ElasticService.RecordUserBehaviorAsync tests
    /// </summary>
    public class ElasticServiceRecordUserBehaviorAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Abnormal: Null behavior event → returns false")]
        public async Task RecordUserBehavior_UTCID01_NullEvent()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();

            // Act
            var result = await mocks.Service.RecordUserBehaviorAsync(null!, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Empty UserId → returns false")]
        public async Task RecordUserBehavior_UTCID02_EmptyUserId()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var behaviorEvent = new UserBehaviorEventDto
            {
                UserId = "",
                Action = UserBehaviorAction.SearchCourseKeyword
            };

            // Act
            var result = await mocks.Service.RecordUserBehaviorAsync(behaviorEvent, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Null UserId → returns false")]
        public async Task RecordUserBehavior_UTCID03_BoundaryNullUserId()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var behaviorEvent = new UserBehaviorEventDto
            {
                UserId = null!,
                Action = UserBehaviorAction.SearchCourseKeyword
            };

            // Act
            var result = await mocks.Service.RecordUserBehaviorAsync(behaviorEvent, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Whitespace UserId → returns false")]
        public async Task RecordUserBehavior_UTCID04_BoundaryWhitespaceUserId()
        {
            // Arrange
            var mocks = ElasticServiceTestHelper.Create();
            var behaviorEvent = new UserBehaviorEventDto
            {
                UserId = "   ",
                Action = UserBehaviorAction.SearchCourseKeyword
            };

            // Act
            var result = await mocks.Service.RecordUserBehaviorAsync(behaviorEvent, CancellationToken.None);

            // Assert
            result.Should().BeFalse();
        }
    }
}

