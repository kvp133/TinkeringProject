using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Services;
using Tinkering.Constants;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;

namespace Tinkering.UnitTests.Services.Auth
{
    /// <summary>
    /// UT-Logout: matrix-based coverage for AuthService.LogoutAsync without touching production code.
    /// </summary>
    public class AuthServiceLogoutAccountTests
    {
        private static (AuthService svc,
            Mock<UserManager<ApplicationUser>> userMgr) CreateService()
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

        [Fact(DisplayName = "UTCID01 - User found -> refresh token cleared + success")]
        public async Task Logout_UTCID01_UserFound()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser
            {
                Id = "user-1",
                RefreshToken = "old-token",
                RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(2)
            };

            userMgr.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(user);
            userMgr.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var res = await svc.LogoutAsync("user-1");

            res.IsSuccess.Should().BeTrue();
            res.Message.Should().Be(AuthConstants.Messages.LogoutSuccess);
            user.RefreshToken.Should().BeNull();
            user.RefreshTokenExpiryTime.Should().BeNull();
            userMgr.Verify(m => m.UpdateAsync(user), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - User missing -> still returns success")]
        public async Task Logout_UTCID02_UserNotFound()
        {
            var (svc, userMgr) = CreateService();
            userMgr.Setup(m => m.FindByIdAsync("ghost")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.LogoutAsync("ghost");

            res.IsSuccess.Should().BeTrue();
            res.Message.Should().Be(AuthConstants.Messages.LogoutSuccess);
            userMgr.Verify(m => m.UpdateAsync(It.IsAny<ApplicationUser>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID03 - Update throws -> error(500, LogoutErrorFormat)")]
        public async Task Logout_UTCID03_UpdateThrows()
        {
            var (svc, userMgr) = CreateService();
            var user = new ApplicationUser { Id = "user-err" };

            userMgr.Setup(m => m.FindByIdAsync("user-err")).ReturnsAsync(user);
            userMgr.Setup(m => m.UpdateAsync(user)).ThrowsAsync(new Exception("DB_DOWN"));

            var res = await svc.LogoutAsync("user-err");

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(500);
            res.Message.Should().Contain("DB_DOWN");
        }
    }
}

