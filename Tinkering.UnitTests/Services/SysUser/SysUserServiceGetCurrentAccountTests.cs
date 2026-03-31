using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.SysUser
{
    /// <summary>
    /// UT-GetCurrent: SysUserService.GetCurrentAsync tests
    /// </summary>
    public class SysUserServiceGetCurrentAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns current user from claims")]
        public async Task GetCurrent_UTCID01_Success()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var userId = "user-1";
            var user = new ApplicationUser
            {
                Id = userId,
                Email = "test@example.com",
                UserName = "testuser"
            };

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims));

            mocks.UserManager.Setup(m => m.GetUserAsync(principal))
                .ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });

            // Act
            var result = await mocks.Service.GetCurrentAsync(principal, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(userId);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: User not found in claims → throws")]
        public async Task GetCurrent_UTCID02_UserNotFound()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            mocks.UserManager.Setup(m => m.GetUserAsync(principal))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            await Assert.ThrowsAsync<System.Collections.Generic.KeyNotFoundException>(async () =>
                await mocks.Service.GetCurrentAsync(principal, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Null principal → throws")]
        public async Task GetCurrent_UTCID03_BoundaryNullPrincipal()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.GetUserAsync(null!))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            await Assert.ThrowsAsync<System.Collections.Generic.KeyNotFoundException>(async () =>
                await mocks.Service.GetCurrentAsync(null!, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → throws")]
        public async Task GetCurrent_UTCID04_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var principal = new ClaimsPrincipal(new ClaimsIdentity());
            mocks.UserManager.Setup(m => m.GetUserAsync(principal))
                .ThrowsAsync(new System.Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(async () =>
                await mocks.Service.GetCurrentAsync(principal, CancellationToken.None));
        }
    }
}

