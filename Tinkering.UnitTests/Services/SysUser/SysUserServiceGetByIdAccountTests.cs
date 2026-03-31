using System.Collections.Generic;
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
    /// UT-GetById: SysUserService.GetByIdAsync tests
    /// </summary>
    public class SysUserServiceGetByIdAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns user by ID")]
        public async Task GetById_UTCID01_Success()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var userId = "user-1";
            var user = new ApplicationUser
            {
                Id = userId,
                Email = "test@example.com",
                UserName = "testuser",
                FirstName = "Test",
                LastName = "User"
            };

            mocks.UserManager.Setup(m => m.FindByIdAsync(userId))
                .ReturnsAsync(user);
            mocks.UserManager.Setup(m => m.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Learner" });

            // Act
            var result = await mocks.Service.GetByIdAsync(userId, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(userId);
            result.Email.Should().Be("test@example.com");
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: User not found → null")]
        public async Task GetById_UTCID02_NotFound()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.FindByIdAsync("non-existent"))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await mocks.Service.GetByIdAsync("non-existent", CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty ID → null")]
        public async Task GetById_UTCID03_BoundaryEmptyId()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.FindByIdAsync(""))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await mocks.Service.GetByIdAsync("", CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Null ID → null")]
        public async Task GetById_UTCID04_BoundaryNullId()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.FindByIdAsync(null!))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await mocks.Service.GetByIdAsync(null!, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID05 - Exception: Database failure → throws")]
        public async Task GetById_UTCID05_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1"))
                .ThrowsAsync(new System.Exception("Database timeout"));

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(async () =>
                await mocks.Service.GetByIdAsync("user-1", CancellationToken.None));
        }
    }
}

