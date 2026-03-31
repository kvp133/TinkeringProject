using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class VideoServiceTestHelper
    {
        public VideoService Service { get; set; }
        public Mock<IVideoRepository> VideoRepo { get; set; }
        public Mock<IVideoPermissionRepository> PermissionRepo { get; set; }
        public Mock<IWebHostEnvironment> Environment { get; set; }
        public Mock<ILogger<VideoService>> Logger { get; set; }
        public ApplicationContextDB DbContext { get; set; }
        public Mock<IBunnyService> BunnyService { get; set; }
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; }

        public static VideoServiceTestHelper Create()
        {
            // Use in-memory database - ApplicationContextDB is concrete class, cannot be fully mocked
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase($"VideoServiceTest_{System.Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;
            var dbContext = new ApplicationContextDB(options);
            
            var videoRepo = new Mock<IVideoRepository>();
            var permissionRepo = new Mock<IVideoPermissionRepository>();
            var environment = new Mock<IWebHostEnvironment>();
            var logger = new Mock<ILogger<VideoService>>();
            var bunnyService = new Mock<IBunnyService>();
            
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null, null, null, null, null, null, null, null);

            var service = new VideoService(
                videoRepo.Object,
                permissionRepo.Object,
                environment.Object,
                logger.Object,
                dbContext,
                bunnyService.Object,
                userManager.Object);

            return new VideoServiceTestHelper
            {
                Service = service,
                VideoRepo = videoRepo,
                PermissionRepo = permissionRepo,
                Environment = environment,
                Logger = logger,
                DbContext = dbContext,
                BunnyService = bunnyService,
                UserManager = userManager
            };
        }
    }
}

