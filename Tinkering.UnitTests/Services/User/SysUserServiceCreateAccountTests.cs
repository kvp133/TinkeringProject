using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-CreateUser: SysUserService.CreateAsync comprehensive matrix-based coverage.
    /// </summary>
    public class SysUserServiceCreateAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Valid request with role → success response")]
        public async Task CreateUser_UTCID01_Success()
        {
            var mocks = UserServiceTestHelper.Create();
            var userManager = mocks.UserManager;
            var roleManager = mocks.RoleManager;

            userManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Success);
            userManager.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Instructor"))
                .ReturnsAsync(IdentityResult.Success);
            userManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Instructor" });

            roleManager.Setup(r => r.RoleExistsAsync("Instructor")).ReturnsAsync(true);

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen",
                Role = "Instructor"
            };

            var result = await mocks.Service.CreateAsync(request);

            result.UserName.Should().Be("mai");
            result.Roles.Should().ContainSingle("Instructor");
            userManager.Verify(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"), Times.Once);
            userManager.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Instructor"), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - CreateAsync fails (weak password) → throws InvalidOperationException")]
        public async Task CreateUser_UTCID02_WeakPassword()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "weak"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Mật khẩu quá yếu" }));

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "weak"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Tạo người dùng thất bại: Mật khẩu quá yếu");
        }

        [Fact(DisplayName = "UTCID03 - Username duplicate → CreateAsync fails")]
        public async Task CreateUser_UTCID03_DuplicateUsername()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Username 'mai' is already taken" }));

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Username 'mai' is already taken*");
        }

        [Fact(DisplayName = "UTCID04 - Email duplicate → CreateAsync fails")]
        public async Task CreateUser_UTCID04_DuplicateEmail()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email 'dup@example.com' is already taken" }));

            var request = new SysUserCreateRequest
            {
                Email = "dup@example.com",
                UserName = "newuser",
                Password = "Strong#123",
                FirstName = "New",
                LastName = "User"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Email 'dup@example.com' is already taken*");
        }

        [Fact(DisplayName = "UTCID05 - AddToRoleAsync fails → throws InvalidOperationException")]
        public async Task CreateUser_UTCID05_AddRoleFails()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), "BadRole"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Phân công vai trò thất bại" }));
            mocks.RoleManager.Setup(r => r.RoleExistsAsync("BadRole")).ReturnsAsync(true);

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen",
                Role = "BadRole"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Gán vai trò thất bại: Phân công vai trò thất bại");
        }

        [Fact(DisplayName = "UTCID06 - No role provided → user created without role")]
        public async Task CreateUser_UTCID06_NoRole()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string>()); // No roles

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen",
                Role = null // No role
            };

            var result = await mocks.Service.CreateAsync(request);

            result.UserName.Should().Be("mai");
            result.Roles.Should().BeEmpty();
            mocks.UserManager.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID07 - Role doesn't exist → auto-creates role")]
        public async Task CreateUser_UTCID07_RoleAutoCreate()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.RoleManager.Setup(r => r.RoleExistsAsync("NewRole")).ReturnsAsync(false);
            mocks.RoleManager.Setup(r => r.CreateAsync(It.IsAny<ApplicationRole>()))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), "NewRole"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "NewRole" });

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen",
                Role = "NewRole"
            };

            var result = await mocks.Service.CreateAsync(request);

            result.Roles.Should().ContainSingle("NewRole");
            mocks.RoleManager.Verify(r => r.CreateAsync(It.Is<ApplicationRole>(ar => ar.Name == "NewRole")), Times.Once);
        }

        [Fact(DisplayName = "UTCID08 - Empty username → CreateAsync validates")]
        public async Task CreateUser_UTCID08_EmptyUsername()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Username is required" }));

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "", // Empty
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Username is required*");
        }

        [Fact(DisplayName = "UTCID09 - Empty email → CreateAsync validates")]
        public async Task CreateUser_UTCID09_EmptyEmail()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email is required" }));

            var request = new SysUserCreateRequest
            {
                Email = "", // Empty
                UserName = "mai",
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Email is required*");
        }

        [Fact(DisplayName = "UTCID10 - Empty password → CreateAsync validates")]
        public async Task CreateUser_UTCID10_EmptyPassword()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), ""))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password is required" }));

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "mai",
                Password = "", // Empty
                FirstName = "Mai",
                LastName = "Nguyen"
            };

            var act = () => mocks.Service.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Password is required*");
        }

        [Fact(DisplayName = "UTCID11 - Very long inputs (256 chars) → success")]
        public async Task CreateUser_UTCID11_VeryLongInputs()
        {
            var mocks = UserServiceTestHelper.Create();
            var longString = new string('a', 256);

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string>());

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = longString,
                Password = "Strong#123",
                FirstName = longString,
                LastName = longString,
                Address = longString
            };

            var result = await mocks.Service.CreateAsync(request);

            result.UserName.Should().Be(longString);
            result.FirstName.Should().Be(longString);
        }

        [Fact(DisplayName = "UTCID12 - Special characters in username → CreateAsync handles")]
        public async Task CreateUser_UTCID12_SpecialCharsInUsername()
        {
            var mocks = UserServiceTestHelper.Create();

            mocks.UserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), "Strong#123"))
                .ReturnsAsync(IdentityResult.Success);
            mocks.UserManager.Setup(m => m.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string>());

            var request = new SysUserCreateRequest
            {
                Email = "mai@example.com",
                UserName = "user@name#123", // Special chars
                Password = "Strong#123",
                FirstName = "Mai",
                LastName = "Nguyen"
            };

            var result = await mocks.Service.CreateAsync(request);

            result.UserName.Should().Be("user@name#123");
        }
    }
}
