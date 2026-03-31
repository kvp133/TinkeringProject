using System;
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
    /// <summary>
    /// UT-SendEmailVerification: validates AuthService.SendEmailVerificationAsync without touching production code.
    /// </summary>
    public class AuthServiceSendEmailVerificationAccountTests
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
            var email = new Mock<IEmailService>(MockBehavior.Strict);
            email.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
            var svc = new AuthService(userMgr.Object, signInMgr.Object, jwt.Object, db, email.Object, config);
            return (svc, userMgr, email);
        }

        [Fact(DisplayName = "UTCID01 - Success -> email sent and token stored")]
        public async Task SendEmailVerification_UTCID01_Success()
        {
            var (svc, userMgr, emailSvc) = CreateService();
            var user = new ApplicationUser
            {
                Email = "mai@example.com",
                EmailConfirmed = false,
                LastName = "Mai"
            };

            userMgr.Setup(m => m.FindByEmailAsync("mai@example.com")).ReturnsAsync(user);
            userMgr.Setup(m => m.GenerateEmailConfirmationTokenAsync(user)).ReturnsAsync("token");
            userMgr.Setup(m => m.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);

            var res = await svc.SendEmailVerificationAsync(new EmailVerificationRequest { Email = "mai@example.com" });

            res.IsSuccess.Should().BeTrue();
            res.Message.Should().Be(AuthConstants.Messages.SendVerificationSuccess);
            user.EmailVerificationToken.Should().Be("token");
            user.EmailVerificationTokenExpiryTime.Should().NotBeNull();
            user.EmailVerificationTokenExpiryTime.Should().BeAfter(DateTime.UtcNow);
            emailSvc.Verify(e => e.SendAsync(
                "mai@example.com",
                It.IsAny<string>(),
                It.IsAny<string>(),
                "Mai",
                null,
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Email not found -> 404")]
        public async Task SendEmailVerification_UTCID02_EmailNotFound()
        {
            var (svc, userMgr, _) = CreateService();
            userMgr.Setup(m => m.FindByEmailAsync("ghost@example.com")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.SendEmailVerificationAsync(new EmailVerificationRequest { Email = "ghost@example.com" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(404);
            res.Message.Should().Be(AuthConstants.Messages.EmailNotFound);
        }

        [Fact(DisplayName = "UTCID03 - Already verified -> 400")]
        public async Task SendEmailVerification_UTCID03_AlreadyVerified()
        {
            var (svc, userMgr, _) = CreateService();
            userMgr.Setup(m => m.FindByEmailAsync("done@example.com")).ReturnsAsync(new ApplicationUser
            {
                Email = "done@example.com",
                EmailConfirmed = true
            });

            var res = await svc.SendEmailVerificationAsync(new EmailVerificationRequest { Email = "done@example.com" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(400);
            res.Message.Should().Be(AuthConstants.Messages.EmailAlreadyVerified);
        }

        [Fact(DisplayName = "UTCID04 - Email service throws -> error 500")]
        public async Task SendEmailVerification_UTCID04_EmailServiceThrows()
        {
            var (svc, userMgr, emailSvc) = CreateService();
            var user = new ApplicationUser { Email = "mai@example.com", EmailConfirmed = false };
            userMgr.Setup(m => m.FindByEmailAsync(user.Email)).ReturnsAsync(user);
            userMgr.Setup(m => m.GenerateEmailConfirmationTokenAsync(user)).ReturnsAsync("token");
            userMgr.Setup(m => m.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);

            emailSvc.Setup(e => e.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("smtp down"));

            var res = await svc.SendEmailVerificationAsync(new EmailVerificationRequest { Email = "mai@example.com" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(500);
            res.Message.Should().Contain("smtp down");
        }
    }
}

