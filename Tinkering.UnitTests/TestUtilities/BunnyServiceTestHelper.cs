using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Tinkering.Application.Services;

namespace Tinkering.UnitTests.TestUtilities
{
    public class BunnyServiceTestHelper
    {
        public BunnyService Service { get; set; } = null!;
        public Mock<IConfiguration> Configuration { get; set; } = null!;
        public Mock<ILogger<BunnyService>> Logger { get; set; } = null!;
        public HttpClient HttpClient { get; set; } = null!;

        public static BunnyServiceTestHelper Create()
        {
            var configuration = new Mock<IConfiguration>();
            configuration.Setup(c => c["Bunny:LibraryId"]).Returns("test-library-id");
            configuration.Setup(c => c["Bunny:ApiKey"]).Returns("test-api-key");
            configuration.Setup(c => c["Bunny:TokenSecurityKey"]).Returns("test-security-key");
            configuration.Setup(c => c["Bunny:StreamHostname"]).Returns("test-hostname");

            var logger = new Mock<ILogger<BunnyService>>();
            var httpClient = new HttpClient();

            var service = new BunnyService(httpClient, configuration.Object, logger.Object);

            return new BunnyServiceTestHelper
            {
                Service = service,
                Configuration = configuration,
                Logger = logger,
                HttpClient = httpClient
            };
        }
    }
}

