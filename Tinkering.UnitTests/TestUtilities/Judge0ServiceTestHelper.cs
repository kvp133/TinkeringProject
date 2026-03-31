using Microsoft.Extensions.Configuration;
using Moq;
using System.Net.Http;
using Tinkering.Application.Services;

namespace Tinkering.UnitTests.TestUtilities
{
    public class Judge0ServiceTestHelper
    {
        public Judge0Service Service { get; set; } = null!;
        public Mock<IHttpClientFactory> HttpClientFactory { get; set; } = null!;
        public Mock<IConfiguration> Configuration { get; set; } = null!;

        public static Judge0ServiceTestHelper Create()
        {
            var httpClientFactory = new Mock<IHttpClientFactory>();
            var configuration = new Mock<IConfiguration>();

            // Setup default Judge0 configuration values
            configuration.Setup(c => c["Judge0:BaseUrl"]).Returns("https://judge0.example");
            configuration.Setup(c => c["Judge0:AuthToken"]).Returns("test-token");
            configuration.Setup(c => c["Judge0:AuthUser"]).Returns("test-user");

            var service = new Judge0Service(httpClientFactory.Object, configuration.Object);

            return new Judge0ServiceTestHelper
            {
                Service = service,
                HttpClientFactory = httpClientFactory,
                Configuration = configuration
            };
        }
    }
}

