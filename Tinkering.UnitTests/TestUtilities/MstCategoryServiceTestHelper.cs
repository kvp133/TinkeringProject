using AutoMapper;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class MstCategoryServiceTestHelper
    {
        public MstCategoryService Service { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Category>> Repo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;

        public static MstCategoryServiceTestHelper Create()
        {
            var repo = new Mock<IBaseRepository<Mst_Category>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var service = new MstCategoryService(repo.Object, mapper.Object, currentUser.Object);

            return new MstCategoryServiceTestHelper
            {
                Service = service,
                Repo = repo,
                Mapper = mapper,
                CurrentUser = currentUser
            };
        }
    }
}

