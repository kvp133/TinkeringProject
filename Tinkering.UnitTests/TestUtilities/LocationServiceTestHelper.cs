using AutoMapper;
using Moq;
using Tinkering.Application.Services;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class LocationServiceTestHelper
    {
        public LocationService Service { get; set; } = null!;
        public Mock<ILocationRepository> LocationRepository { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;

        public static LocationServiceTestHelper Create()
        {
            var locationRepository = new Mock<ILocationRepository>();
            var mapper = new Mock<IMapper>();

            var service = new LocationService(mapper.Object, locationRepository.Object);

            return new LocationServiceTestHelper
            {
                Service = service,
                LocationRepository = locationRepository,
                Mapper = mapper
            };
        }
    }
}
