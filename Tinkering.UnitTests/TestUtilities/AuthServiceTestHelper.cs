using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;

namespace Tinkering.UnitTests.TestUtilities
{
    public class AuthServiceTestHelper
    {
        public AuthService Service { get; set; } = null!;
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; } = null!;
        public Mock<SignInManager<ApplicationUser>> SignInManager { get; set; } = null!;
        public Mock<IJwtService> JwtService { get; set; } = null!;
        public ApplicationContextDB DbContext { get; set; } = null!;
        public Mock<IEmailService> EmailService { get; set; } = null!;
        public Mock<IConfiguration> Configuration { get; set; } = null!;

        public static AuthServiceTestHelper Create()
        {
            // Use in-memory database - ApplicationContextDB is concrete class, cannot be fully mocked
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(databaseName: $"AuthServiceTest_{System.Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;
            var dbContext = new ApplicationContextDB(options);

            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null!, null!, null!, null!, null!, null!, null!, null!);
            
            // Setup UserManager.Users property to return the in-memory database Users
            userManager.SetupGet(m => m.Users).Returns(dbContext.Users);

            var signInManager = new Mock<SignInManager<ApplicationUser>>(
                userManager.Object,
                new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object,
                new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>().Object,
                null!, null!, null!, null!);

            var jwtService = new Mock<IJwtService>();
            var emailService = new Mock<IEmailService>();
            var configuration = new Mock<IConfiguration>();

            var service = new AuthService(
                userManager.Object,
                signInManager.Object,
                jwtService.Object,
                dbContext,
                emailService.Object,
                configuration.Object);

            return new AuthServiceTestHelper
            {
                Service = service,
                UserManager = userManager,
                SignInManager = signInManager,
                JwtService = jwtService,
                DbContext = dbContext,
                EmailService = emailService,
                Configuration = configuration
            };
        }
    }
}

