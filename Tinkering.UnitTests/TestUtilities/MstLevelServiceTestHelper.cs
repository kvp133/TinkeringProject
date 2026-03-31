using AutoMapper;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class MstLevelServiceTestHelper
    {
        public MstLevelService Service { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Level>> Repo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;

        public static MstLevelServiceTestHelper Create()
        {
            var repo = new Mock<IBaseRepository<Mst_Level>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var service = new MstLevelService(repo.Object, mapper.Object, currentUser.Object);

            return new MstLevelServiceTestHelper
            {
                Service = service,
                Repo = repo,
                Mapper = mapper,
                CurrentUser = currentUser
            };
        }
    }
}

