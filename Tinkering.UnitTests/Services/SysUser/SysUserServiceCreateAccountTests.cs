using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.SysUser
{
    /// <summary>
    /// UT-Create: SysUserService.CreateAsync tests
    /// </summary>
    public class SysUserServiceCreateAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Creates user successfully")]
        public async Task Create_UTCID01_Success()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var request = new SysUserCreateRequest
            {
                Email = "newuser@test.com",
                UserName = "newuser",
                FirstName = "New",
                LastName = "User",
                Password = "Password123!"
            };

            var user = new ApplicationUser
            {
                Id = "user-1",
                Email = request.Email,
                UserName = request.UserName
            };

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
                .ReturnsAsync(IdentityResult.Success);

            mocks.UserManager.Setup(m => m.FindByEmailAsync(request.Email))
                .ReturnsAsync(user);

            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string>());


            // Act
            var result = await mocks.Service.CreateAsync(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(request.Email);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Invalid password → throws")]
        public async Task Create_UTCID02_InvalidPassword()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var request = new SysUserCreateRequest
            {
                Email = "user@test.com",
                UserName = "user",
                Password = "weak"
            };

            var errors = new List<IdentityError>
            {
                new() { Code = "PasswordTooShort", Description = "Password is too short" }
            };
            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            // Act & Assert
            await Assert.ThrowsAsync<System.InvalidOperationException>(async () =>
                await mocks.Service.CreateAsync(request, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty email → validation error")]
        public async Task Create_UTCID03_BoundaryEmptyEmail()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var request = new SysUserCreateRequest
            {
                Email = "",
                UserName = "user",
                Password = "Password123!"
            };

            var errors = new List<IdentityError>
            {
                new() { Code = "InvalidEmail", Description = "Email is required" }
            };
            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
                .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

            // Act & Assert
            await Assert.ThrowsAsync<System.InvalidOperationException>(async () =>
                await mocks.Service.CreateAsync(request, CancellationToken.None));
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → throws")]
        public async Task Create_UTCID04_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = SysUserServiceTestHelper.Create();
            var request = new SysUserCreateRequest
            {
                Email = "user@test.com",
                UserName = "user",
                Password = "Password123!"
            };

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
                .ThrowsAsync(new System.Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(async () =>
                await mocks.Service.CreateAsync(request, CancellationToken.None));
        }
    }
}

