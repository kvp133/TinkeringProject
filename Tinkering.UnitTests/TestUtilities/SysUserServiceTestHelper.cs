using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;

namespace Tinkering.UnitTests.TestUtilities
{
    public class SysUserServiceTestHelper
    {
        public SysUserService Service { get; set; }
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; }
        public Mock<RoleManager<ApplicationRole>> RoleManager { get; set; }
        public ApplicationContextDB Db { get; set; }
        public Mock<IFileService> FileService { get; set; }
        public Mock<IEmailService> EmailService { get; set; }

        public static SysUserServiceTestHelper Create()
        {
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var db = new ApplicationContextDB(options);

            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null, null, null, null, null, null, null, null);
            
            // Setup UserManager.Users property to return the in-memory database Users
            // This ensures EF Core async operations work correctly
            userManager.SetupGet(m => m.Users).Returns(db.Users);

            var roleManager = new Mock<RoleManager<ApplicationRole>>(
                new Mock<IRoleStore<ApplicationRole>>().Object,
                null, null, null, null);

            var fileService = new Mock<IFileService>();
            var emailService = new Mock<IEmailService>();

            var service = new SysUserService(
                userManager.Object,
                roleManager.Object,
                db,
                fileService.Object,
                emailService.Object);

            return new SysUserServiceTestHelper
            {
                Service = service,
                UserManager = userManager,
                RoleManager = roleManager,
                Db = db,
                FileService = fileService,
                EmailService = emailService
            };
        }
    }
}
