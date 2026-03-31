using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Services;

namespace Tinkering.UnitTests.TestUtilities
{
    public class PayOSServiceTestHelper
    {
        public PayOSService Service { get; set; } = null!;
        public Mock<IConfiguration> Configuration { get; set; } = null!;

        public static PayOSServiceTestHelper Create()
        {
            var configuration = new Mock<IConfiguration>();
            
            // Setup default configuration values for PayOS
            var configSection = new Mock<IConfigurationSection>();
            configSection.Setup(x => x.Value).Returns("test-value");
            
            configuration.Setup(c => c["PayOS:ClientId"]).Returns("test-client-id");
            configuration.Setup(c => c["PayOS:ApiKey"]).Returns("test-api-key");
            configuration.Setup(c => c["PayOS:ChecksumKey"]).Returns("test-checksum-key");

            var service = new PayOSService(configuration.Object);

            return new PayOSServiceTestHelper
            {
                Service = service,
                Configuration = configuration
            };
        }
    }
}
