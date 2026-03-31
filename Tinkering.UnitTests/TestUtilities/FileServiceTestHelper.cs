using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Services;
using Tinkering.Infrastructure;

namespace Tinkering.UnitTests.TestUtilities
{
    public class FileServiceTestHelper
    {
        public FileService Service { get; set; } = null!;
        public ApplicationContextDB DbContext { get; set; } = null!;
        public Mock<IWebHostEnvironment> Environment { get; set; } = null!;

        public static FileServiceTestHelper Create()
        {
            // Use in-memory database for testing
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(databaseName: $"FileServiceTest_{System.Guid.NewGuid()}")
                .Options;
            
            var dbContext = new ApplicationContextDB(options);
            var environment = new Mock<IWebHostEnvironment>();
            
            // Setup default ContentRootPath for tests
            environment.Setup(e => e.ContentRootPath).Returns(Path.GetTempPath());

            var service = new FileService(dbContext, environment.Object);

            return new FileServiceTestHelper
            {
                Service = service,
                DbContext = dbContext,
                Environment = environment
            };
        }
    }
}
