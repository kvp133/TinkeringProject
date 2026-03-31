using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class RoleServiceTestHelper
    {
        public RoleService Service { get; set; } = null!;
        public Mock<RoleManager<ApplicationRole>> RoleManager { get; set; } = null!;
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; } = null!;
        public Mock<IRolePermissionRepository> RolePermissionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Sys_Permission>> PermissionRepo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;

        public static RoleServiceTestHelper Create()
        {
            var roleManager = new Mock<RoleManager<ApplicationRole>>(
                new Mock<IRoleStore<ApplicationRole>>().Object,
                null!, null!, null!, null!);
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null!, null!, null!, null!, null!, null!, null!, null!);
            var rolePermissionRepo = new Mock<IRolePermissionRepository>();
            var permissionRepo = new Mock<IBaseRepository<Sys_Permission>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var service = new RoleService(
                roleManager.Object,
                userManager.Object,
                rolePermissionRepo.Object,
                permissionRepo.Object,
                mapper.Object,
                currentUser.Object);

            return new RoleServiceTestHelper
            {
                Service = service,
                RoleManager = roleManager,
                UserManager = userManager,
                RolePermissionRepo = rolePermissionRepo,
                PermissionRepo = permissionRepo,
                Mapper = mapper,
                CurrentUser = currentUser
            };
        }
    }
}
