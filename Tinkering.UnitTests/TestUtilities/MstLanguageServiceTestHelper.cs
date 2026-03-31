using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class MstLanguageServiceTestHelper
    {
        public MstLanguageService Service { get; set; } = null!;
        public MstLanguageRepository LanguageRepository { get; set; } = null!;
        public Mock<IJudge0Service> Judge0Service { get; set; } = null!;
        public Mock<ILogger<MstLanguageService>> Logger { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public ApplicationContextDB DbContext { get; set; } = null!;

        public static MstLanguageServiceTestHelper Create()
        {
            // Use in-memory database - MstLanguageRepository is concrete class, needs real DbContext
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(databaseName: $"MstLanguageServiceTest_{System.Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;
            var dbContext = new ApplicationContextDB(options);
            
            var languageRepository = new MstLanguageRepository(dbContext);
            var judge0Service = new Mock<IJudge0Service>();
            var logger = new Mock<ILogger<MstLanguageService>>();
            var mapper = new Mock<IMapper>();

            var service = new MstLanguageService(
                languageRepository,
                judge0Service.Object,
                logger.Object,
                mapper.Object);

            return new MstLanguageServiceTestHelper
            {
                Service = service,
                LanguageRepository = languageRepository,
                Judge0Service = judge0Service,
                Logger = logger,
                Mapper = mapper,
                DbContext = dbContext
            };
        }
    }
}

