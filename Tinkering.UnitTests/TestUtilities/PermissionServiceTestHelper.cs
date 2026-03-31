using AutoMapper;
using Moq;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class PermissionServiceTestHelper
    {
        public PermissionService Service { get; set; } = null!;
        public Mock<IBaseRepository<Sys_Permission>> Repo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;

        public static PermissionServiceTestHelper Create()
        {
            var repo = new Mock<IBaseRepository<Sys_Permission>>();
            var mapper = new Mock<IMapper>();

            var service = new PermissionService(repo.Object, mapper.Object);

            return new PermissionServiceTestHelper
            {
                Service = service,
                Repo = repo,
                Mapper = mapper
            };
        }
    }
}
