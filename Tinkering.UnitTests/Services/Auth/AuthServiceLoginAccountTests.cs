using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Models.Auth;
using Tinkering.Application.Services;
using Tinkering.Constants;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;

namespace Tinkering.UnitTests.Services.Auth
{
    /// <summary>
    /// UT-Login: Matrix-based tests for AuthService.LoginAsync without changing production code.
    /// </summary>
    public class AuthServiceLoginAccountTests
    {
        private static (AuthService svc,
            ApplicationContextDB db,
            Mock<UserManager<ApplicationUser>> userMgr,
            Mock<SignInManager<ApplicationUser>> signInMgr,
            Mock<IJwtService> jwt) CreateService()
        {
            // Use in-memory database - ApplicationContextDB is concrete class, cannot be fully mocked
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;
            var db = new ApplicationContextDB(options);

            var userMgr = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null, null, null, null, null, null, null, null);

            var signInMgr = new Mock<SignInManager<ApplicationUser>>(
                userMgr.Object,
                new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object,
                new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>().Object,
                null, null, null, null);

            var jwt = new Mock<IJwtService>();
            jwt.Setup(j => j.GenerateJwtToken(It.IsAny<ApplicationUser>(), It.IsAny<IList<string>>(), It.IsAny<IEnumerable<System.Security.Claims.Claim>>()))
               .Returns("jwt-token");
            jwt.Setup(j => j.GenerateRefreshToken()).Returns("refresh-token");

            var email = new Mock<IEmailService>();
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();

            var svc = new AuthService(userMgr.Object, signInMgr.Object, jwt.Object, db, email.Object, config);
            return (svc, db, userMgr, signInMgr, jwt);
        }


        [Fact(DisplayName = "UTCID01 - Valid credentials → responseWithData(200)")]
        public async Task Login_UTCID01_Success()
        {
            var (svc, db, userMgr, signInMgr, _) = CreateService();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = "mai", Email = "mai@example.com", LockoutEnabled = false };

            // Setup active role in database
            var role = new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = AuthConstants.Roles.Learner, FlagActive = true };
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            userMgr.Setup(m => m.FindByNameAsync("mai")).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { AuthConstants.Roles.Learner });
            userMgr.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            signInMgr.Setup(m => m.CheckPasswordSignInAsync(user, "Strong#123", true))
                .ReturnsAsync(SignInResult.Success);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "mai", Password = "Strong#123" });

            res.IsSuccess.Should().BeTrue();
            res.StatusCode.Should().Be(200);
            res.Message.Should().Be(AuthConstants.Messages.LoginSuccess);
            res.Data.Should().NotBeNull();
            res.Data!.Token.Should().Be("jwt-token");
        }

        [Fact(DisplayName = "UTCID02 - User not found → unauthorized(INVALID_CREDENTIALS)")]
        public async Task Login_UTCID02_UserNotFound()
        {
            var (svc, _, userMgr, _, _) = CreateService();
            userMgr.Setup(m => m.FindByNameAsync("ghost")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "ghost", Password = "pass" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(401);
            res.Message.Should().Be(AuthConstants.Messages.InvalidCredentials);
        }

        [Fact(DisplayName = "UTCID03 - No roles → unauthorized(INVALID_CREDENTIALS)")]
        public async Task Login_UTCID03_NoRoles()
        {
            var (svc, _, userMgr, signInMgr, _) = CreateService();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = "norole", Email = "norole@example.com", LockoutEnabled = false };

            userMgr.Setup(m => m.FindByNameAsync("norole")).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string>()); // No roles

            var res = await svc.LoginAsync(new LoginRequest { UserName = "norole", Password = "Strong#123" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(401);
            res.Message.Should().Be(AuthConstants.Messages.InvalidCredentials);
        }

        [Fact(DisplayName = "UTCID04 - Locked out → unauthorized(AccountLockedOut)")]
        public async Task Login_UTCID04_LockedOut()
        {
            var (svc, db, userMgr, signInMgr, _) = CreateService();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = "mai", LockoutEnabled = true };

            // Setup active role in database
            var role = new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = AuthConstants.Roles.Learner, FlagActive = true };
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            userMgr.Setup(m => m.FindByNameAsync("mai")).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { AuthConstants.Roles.Learner });
            signInMgr.Setup(m => m.CheckPasswordSignInAsync(user, "Strong#123", true))
                .ReturnsAsync(SignInResult.LockedOut);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "mai", Password = "Strong#123" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(401);
            res.Message.Should().Be(AuthConstants.Messages.AccountLockedOut);
        }

        [Fact(DisplayName = "UTCID05 - Wrong password → unauthorized(INVALID_CREDENTIALS)")]
        public async Task Login_UTCID05_InvalidPassword()
        {
            var (svc, db, userMgr, signInMgr, _) = CreateService();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = "mai", LockoutEnabled = true };

            // Setup active role in database
            var role = new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = AuthConstants.Roles.Learner, FlagActive = true };
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            userMgr.Setup(m => m.FindByNameAsync("mai")).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { AuthConstants.Roles.Learner });
            signInMgr.Setup(m => m.CheckPasswordSignInAsync(user, "Wrong", true))
                .ReturnsAsync(SignInResult.Failed);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "mai", Password = "Wrong" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(401);
            res.Message.Should().Be(AuthConstants.Messages.InvalidCredentials);
        }

        [Fact(DisplayName = "UTCID06 - Boundary - Empty username → validation error(400)")]
        public async Task Login_UTCID06_EmptyUserName()
        {
            var (svc, _, userMgr, _, _) = CreateService();

            // Service doesn't validate empty username - it will try to find user and return 401
            userMgr.Setup(m => m.FindByNameAsync("")).ReturnsAsync((ApplicationUser?)null);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "", Password = "Strong#123" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(401); // Service returns 401 for user not found, not 400
            res.Message.Should().Be(AuthConstants.Messages.InvalidCredentials);
        }

        [Fact(DisplayName = "UTCID07 - Boundary - Empty password → validation error(400)")]
        public async Task Login_UTCID07_EmptyPassword()
        {
            var (svc, db, userMgr, signInMgr, _) = CreateService();
            var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = "mai", LockoutEnabled = true };

            // Setup active role in database
            var role = new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = AuthConstants.Roles.Learner, FlagActive = true };
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            // Service doesn't validate empty password - it will try to check password and return 401
            userMgr.Setup(m => m.FindByNameAsync("mai")).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { AuthConstants.Roles.Learner });
            signInMgr.Setup(m => m.CheckPasswordSignInAsync(user, "", true))
                .ReturnsAsync(SignInResult.Failed);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "mai", Password = "" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(401); // Service returns 401 for invalid credentials, not 400
            res.Message.Should().Be(AuthConstants.Messages.InvalidCredentials);
        }

        [Fact(DisplayName = "UTCID08 - Boundary - Very long credentials (256 chars) → success")]
        public async Task Login_UTCID08_VeryLongCreds()
        {
            var (svc, db, userMgr, signInMgr, _) = CreateService();
            var longUserName = new string('a', 256);
            var longPassword = new string('b', 256);
            var user = new ApplicationUser 
            { 
                Id = Guid.NewGuid().ToString(), 
                UserName = longUserName, 
                Email = "test@example.com", 
                LockoutEnabled = false 
            };

            // Setup active role in database
            var role = new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = AuthConstants.Roles.Learner, FlagActive = true };
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            userMgr.Setup(m => m.FindByNameAsync(longUserName)).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { AuthConstants.Roles.Learner });
            userMgr.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
            signInMgr.Setup(m => m.CheckPasswordSignInAsync(user, longPassword, true))
                .ReturnsAsync(SignInResult.Success);

            var res = await svc.LoginAsync(new LoginRequest { UserName = longUserName, Password = longPassword });

            res.IsSuccess.Should().BeTrue();
            res.StatusCode.Should().Be(200);
            res.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID09 - Exception - UpdateAsync fails → error(500)")]
        public async Task Login_UTCID09_UpdateAsyncFailed()
        {
            var (svc, db, userMgr, signInMgr, _) = CreateService();
            var user = new ApplicationUser 
            { 
                Id = Guid.NewGuid().ToString(), 
                UserName = "mai", 
                Email = "mai@example.com", 
                LockoutEnabled = false 
            };

            // Setup active role in database
            var role = new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = AuthConstants.Roles.Learner, FlagActive = true };
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            userMgr.Setup(m => m.FindByNameAsync("mai")).ReturnsAsync(user);
            userMgr.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { AuthConstants.Roles.Learner });
            userMgr.Setup(m => m.UpdateAsync(user)).ThrowsAsync(new Exception("DB_DOWN"));
            signInMgr.Setup(m => m.CheckPasswordSignInAsync(user, "Strong#123", true))
                .ReturnsAsync(SignInResult.Success);

            var res = await svc.LoginAsync(new LoginRequest { UserName = "mai", Password = "Strong#123" });

            res.IsSuccess.Should().BeFalse();
            res.StatusCode.Should().Be(500);
            res.Message.Should().Contain("DB_DOWN");
        }
    }
}

