using System;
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
using Xunit;

namespace Tinkering.UnitTests.Services.Auth
{
    /// <summary>
    /// Unit tests for <see cref="AuthService.VerifyEmailAsync"/>.
    /// </summary>
    public class AuthServiceVerifyEmailAccountTests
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
            var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
            var svc = new AuthService(userMgr.Object, signInMgr.Object, jwt.Object, db, email.Object, config);
            return (svc, userMgr);
        }

        [Fact(DisplayName = "UTCID01 - Success -> email confirmed")]
        public async Task VerifyEmail_UTCID01_Success()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = false,
                EmailVerificationToken = "token",
                EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddHours(1)
            };

            userMgr.Setup(m => m.FindByEmailAsync(user.Email)).ReturnsAsync(user);
            userMgr.Setup(m => m.ConfirmEmailAsync(user, "token")).ReturnsAsync(IdentityResult.Success);
            userMgr.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var res = await svc.VerifyEmailAsync(new VerifyEmailRequest { Email = user.Email, Token = "token" });

            res.IsSuccess.Should().BeTrue();
            res.Message.Should().Be(AuthConstants.Messages.EmailVerifySuccess);
            user.EmailConfirmed.Should().BeTrue();
            user.EmailVerificationToken.Should().BeNull();
            user.EmailVerificationTokenExpiryTime.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID02 - Email not found -> 404")]
        public async Task VerifyEmail_UTCID02_EmailNotFound()
        {
            var (svc, userMgr) = CreateService();
            userMgr.Setup(m => m.FindByEmailAsync("ghost@example.com")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.VerifyEmailAsync(new VerifyEmailRequest { Email = "ghost@example.com", Token = "token" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(404);
            res.Message.Should().Be(AuthConstants.Messages.EmailNotFound);
        }

        [Fact(DisplayName = "UTCID03 - Already verified -> 400")]
        public async Task VerifyEmail_UTCID03_AlreadyVerified()
        {
            var (svc, userMgr) = CreateService();
            var alreadyVerifiedUser = new ApplicationUser
            {
                Email = "done@example.com",
                EmailConfirmed = true
            };
            userMgr.Setup(m => m.FindByEmailAsync(alreadyVerifiedUser.Email)).ReturnsAsync(alreadyVerifiedUser);

            var res = await svc.VerifyEmailAsync(new VerifyEmailRequest { Email = alreadyVerifiedUser.Email, Token = "token" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.EmailAlreadyVerified);
        }

        [Fact(DisplayName = "UTCID04 - Token expired/missing -> error")]
        public async Task VerifyEmail_UTCID04_TokenExpired()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = false,
                EmailVerificationToken = null,
                EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddHours(-1)
            };

            userMgr.Setup(m => m.FindByEmailAsync(user.Email)).ReturnsAsync(user);

            var res = await svc.VerifyEmailAsync(new VerifyEmailRequest { Email = user.Email, Token = "token" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.VerificationTokenInvalidOrExpired);
        }

        [Fact(DisplayName = "UTCID05 - Token mismatch -> 400")]
        public async Task VerifyEmail_UTCID05_TokenMismatch()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = false,
                EmailVerificationToken = "correct",
                EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddHours(1)
            };

            userMgr.Setup(m => m.FindByEmailAsync(user.Email)).ReturnsAsync(user);

            var res = await svc.VerifyEmailAsync(new VerifyEmailRequest { Email = user.Email, Token = "wrong" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.VerificationTokenMismatch);
        }

        [Fact(DisplayName = "UTCID06 - ConfirmEmail fails -> EmailVerifyFailed")]
        public async Task VerifyEmail_UTCID06_ConfirmFails()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = false,
                EmailVerificationToken = "token",
                EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddHours(1)
            };

            userMgr.Setup(m => m.FindByEmailAsync(user.Email)).ReturnsAsync(user);
            userMgr.Setup(m => m.ConfirmEmailAsync(user, "token"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Failed" }));

            var res = await svc.VerifyEmailAsync(new VerifyEmailRequest { Email = user.Email, Token = "token" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.EmailVerifyFailed);
        }
    }
}

