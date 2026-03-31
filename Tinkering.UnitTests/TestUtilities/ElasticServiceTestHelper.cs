using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Nest;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class ElasticServiceTestHelper
    {
        public ElasticService Service { get; set; } = null!;
        public Mock<IConfiguration> Configuration { get; set; } = null!;
        public Mock<ILogger<ElasticService>> Logger { get; set; } = null!;
        public Mock<IMstCourseRepository> CourseRepository { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseEnrollment>> CourseEnrollmentRepository { get; set; } = null!;
        public Mock<IElasticQueueService> ElasticQueueService { get; set; } = null!;
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; } = null!;

        public static ElasticServiceTestHelper Create()
        {
            var configuration = new Mock<IConfiguration>();
            
            // Setup default Elasticsearch configuration values
            configuration.Setup(c => c["Elasticsearch:Url"]).Returns("http://localhost:9200");
            configuration.Setup(c => c["Elasticsearch:IndexName"]).Returns("courses");
            configuration.Setup(c => c["Elasticsearch:UserBehaviorIndexName"]).Returns("user_behavior");
            configuration.Setup(c => c["Elasticsearch:Username"]).Returns((string?)null);
            configuration.Setup(c => c["Elasticsearch:Password"]).Returns((string?)null);

            var logger = new Mock<ILogger<ElasticService>>();
            var courseRepository = new Mock<IMstCourseRepository>();
            var courseEnrollmentRepository = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            var elasticQueueService = new Mock<IElasticQueueService>();
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null!, null!, null!, null!, null!, null!, null!, null!);

            var service = new ElasticService(
                configuration.Object,
                logger.Object,
                courseRepository.Object,
                courseEnrollmentRepository.Object,
                elasticQueueService.Object,
                userManager.Object);

            return new ElasticServiceTestHelper
            {
                Service = service,
                Configuration = configuration,
                Logger = logger,
                CourseRepository = courseRepository,
                CourseEnrollmentRepository = courseEnrollmentRepository,
                ElasticQueueService = elasticQueueService,
                UserManager = userManager
            };
        }
    }
}
