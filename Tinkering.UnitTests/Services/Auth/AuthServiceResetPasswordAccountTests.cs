using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Models.Auth;
using Tinkering.Application.Services;
using Tinkering.Constants;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;

namespace Tinkering.UnitTests.Services.Auth
{
    public class AuthServiceResetPasswordAccountTests
    {
        private static (AuthService svc, Mock<UserManager<ApplicationUser>> userMgr) CreateService()
        {
            var db = new ApplicationContextDB(new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options);

            var userMgr = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null, null, null, null, null, null, null, null);

            var signInMgr = new Mock<SignInManager<ApplicationUser>>(
                userMgr.Object,
                new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object,
                new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>().Object,
                null, null, null, null);

            var jwt = new Mock<IJwtService>();
            var email = new Mock<IEmailService>();
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();

            var svc = new AuthService(userMgr.Object, signInMgr.Object, jwt.Object, db, email.Object, config);
            return (svc, userMgr);
        }

        [Fact(DisplayName = "UTCID01 - Valid token → ResetSuccess")]
        public async Task ResetPassword_UTCID01_Success()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                PasswordResetToken = "token",
                PasswordResetTokenExpiryTime = DateTime.UtcNow.AddMinutes(10)
            };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);
            userMgr.Setup(m => m.ResetPasswordAsync(user, "token", "NewPassword1!")).ReturnsAsync(IdentityResult.Success);
            userMgr.Setup(m => m.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);

            var res = await svc.ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "mai@example.com",
                Token = "token",
                NewPassword = "NewPassword1!"
            });

            res.IsSuccess.Should().BeTrue();
            res.Message.Should().Be(AuthConstants.Messages.ResetSuccess);
            user.PasswordResetToken.Should().BeNull();
            user.PasswordResetTokenExpiryTime.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID02 - Email not found → 404")]
        public async Task ResetPassword_UTCID02_EmailNotFound()
        {
            var (svc, userMgr) = CreateService();
            userMgr.Setup(m => m.FindByEmailAsync("ghost@example.com")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "ghost@example.com",
                Token = "token",
                NewPassword = "NewPassword1!"
            });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(404);
            res.Message.Should().Be(AuthConstants.Messages.EmailNotFound);
        }

        [Fact(DisplayName = "UTCID03 - Token expired → ResetTokenInvalidOrExpired")]
        public async Task ResetPassword_UTCID03_TokenExpired()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                PasswordResetToken = "token",
                PasswordResetTokenExpiryTime = DateTime.UtcNow.AddMinutes(-1)
            };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);

            var res = await svc.ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "mai@example.com",
                Token = "token",
                NewPassword = "NewPassword1!"
            });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.ResetTokenInvalidOrExpired);
        }

        [Fact(DisplayName = "UTCID04 - Token mismatch → ResetTokenMismatch")]
        public async Task ResetPassword_UTCID04_TokenMismatch()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                PasswordResetToken = "token",
                PasswordResetTokenExpiryTime = DateTime.UtcNow.AddMinutes(5)
            };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);

            var res = await svc.ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "mai@example.com",
                Token = "wrong",
                NewPassword = "NewPassword1!"
            });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.ResetTokenMismatch);
        }

        [Fact(DisplayName = "UTCID05 - ResetPasswordAsync fails → ResetFailed")]
        public async Task ResetPassword_UTCID05_ResetFails()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                PasswordResetToken = "token",
                PasswordResetTokenExpiryTime = DateTime.UtcNow.AddMinutes(5)
            };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);
            userMgr.Setup(m => m.ResetPasswordAsync(user, "token", "NewPassword1!"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "weak" }));

            var res = await svc.ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "mai@example.com",
                Token = "token",
                NewPassword = "NewPassword1!"
            });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.ResetFailed);
            res.Errors.Should().Contain("weak");
        }
    }
}

