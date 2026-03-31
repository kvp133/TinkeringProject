using System;
using System.Collections.Generic;
using System.Threading;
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
    public class AuthServiceForgotPasswordAccountTests
    {
        private static (AuthService svc,
            Mock<UserManager<ApplicationUser>> userMgr,
            Mock<IEmailService> emailSvc) CreateService()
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
            email.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();

            var svc = new AuthService(userMgr.Object, signInMgr.Object, jwt.Object, db, email.Object, config);
            return (svc, userMgr, email);
        }

        [Fact(DisplayName = "UTCID01 - Email exists & confirmed → reset link sent")]
        public async Task ForgotPassword_UTCID01_Success()
        {
            var (svc, userMgr, emailSvc) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = true,
                LastName = "Mai"
            };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);
            userMgr.Setup(m => m.GeneratePasswordResetTokenAsync(user)).ReturnsAsync("reset-token");
            userMgr.Setup(m => m.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);

            var res = await svc.ForgotPasswordAsync(new ForgotPasswordRequest { Email = "mai@example.com" });

            res.IsSuccess.Should().BeTrue();
            res.Message.Should().Be(AuthConstants.Messages.ResetRequestNeutral);
            user.PasswordResetToken.Should().Be("reset-token");
            user.PasswordResetTokenExpiryTime.Should().NotBeNull();
            user.PasswordResetTokenExpiryTime.Should().BeAfter(DateTime.UtcNow);
            emailSvc.Verify(e => e.SendAsync(
                "mai@example.com",
                AuthConstants.Subjects.PasswordReset,
                It.IsAny<string>(),
                "Mai",
                null,
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Email not found → neutral response")]
        public async Task ForgotPassword_UTCID02_EmailNotFound()
        {
            var (svc, userMgr, emailSvc) = CreateService();
            userMgr.Setup(m => m.FindByEmailAsync("ghost@example.com")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.ForgotPasswordAsync(new ForgotPasswordRequest { Email = "ghost@example.com" });

            res.IsSuccess.Should().BeFalse();
            res.Message.Should().Be(AuthConstants.Messages.ResetRequestNeutral);
            emailSvc.Verify(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID03 - Email not confirmed → MustVerifyEmailFirst")]
        public async Task ForgotPassword_UTCID03_EmailNotConfirmed()
        {
            var (svc, userMgr, emailSvc) = CreateService();
            var user = new ApplicationUser { Email = "mai@example.com", EmailConfirmed = false };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);

            var res = await svc.ForgotPasswordAsync(new ForgotPasswordRequest { Email = "mai@example.com" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.MustVerifyEmailFirst);
            emailSvc.Verify(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID04 - Email send fails → error 500")]
        public async Task ForgotPassword_UTCID04_EmailSendFails()
        {
            var (svc, userMgr, emailSvc) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = true,
                LastName = "Mai"
            };
            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);
            userMgr.Setup(m => m.GeneratePasswordResetTokenAsync(user)).ReturnsAsync("reset-token");
            userMgr.Setup(m => m.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);
            emailSvc.Setup(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("SMTP down"));

            var res = await svc.ForgotPasswordAsync(new ForgotPasswordRequest { Email = "mai@example.com" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(500);
            res.Message.Should().Contain("SMTP down");
        }
    }
}

