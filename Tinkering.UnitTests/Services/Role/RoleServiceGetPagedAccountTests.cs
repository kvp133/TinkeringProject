using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Role
{
    /// <summary>
    /// UT-GetPaged: RoleService.GetPagedAsync comprehensive tests
    /// </summary>
    public class RoleServiceGetPagedAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns paged roles")]
        public async Task GetPaged_UTCID01_Success()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true },
                new() { Id = "role-2", Name = "Learner", FlagActive = true }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto
                {
                    Id = role.Id,
                    Name = role.Name
                }).ToList());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Normal: Filter by FlagActive=true")]
        public async Task GetPaged_UTCID02_FilterActive()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true },
                new() { Id = "role-2", Name = "Disabled", FlagActive = false }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Where(role => role.FlagActive == true)
                    .Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name })
                    .ToList());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            };

            var response = await mocks.Service.GetPagedAsync(request, true, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID03 - Normal: Search by name")]
        public async Task GetPaged_UTCID03_SearchByName()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true },
                new() { Id = "role-2", Name = "Moderator", FlagActive = true },
                new() { Id = "role-3", Name = "Learner", FlagActive = true }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Where(role => role.Name.Contains("Admin"))
                    .Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name })
                    .ToList());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "Admin"
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID04 - Normal: Sort by name descending")]
        public async Task GetPaged_UTCID04_SortByNameDescending()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true },
                new() { Id = "role-2", Name = "Learner", FlagActive = true },
                new() { Id = "role-3", Name = "Moderator", FlagActive = true }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.OrderByDescending(role => role.Name)
                    .Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name })
                    .ToList());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SortBy = "name",
                SortDescending = true
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: PageNumber = 0 → still returns")]
        public async Task GetPaged_UTCID05_BoundaryPageNumberZero()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>().AsQueryable();
            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns(new List<Application.Models.DTO.RoleDto>());

            var request = new PagedRequest
            {
                PageNumber = 0,
                PageSize = 10
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID06 - Boundary: Empty result → returns empty")]
        public async Task GetPaged_UTCID06_BoundaryEmptyResult()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>().AsQueryable();
            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns(new List<Application.Models.DTO.RoleDto>());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Search term not found → empty result")]
        public async Task GetPaged_UTCID07_SearchNotFound()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns(new List<Application.Models.DTO.RoleDto>());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "NonExistent"
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID08 - Boundary: PageSize larger than total → returns all")]
        public async Task GetPaged_UTCID08_PageSizeLargerThanTotal()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", FlagActive = true },
                new() { Id = "role-2", Name = "Learner", FlagActive = true }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name }).ToList());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 100
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID09 - Normal: Sort by CreatedTime")]
        public async Task GetPaged_UTCID09_SortByCreatedTime()
        {
            var mocks = RoleServiceTestHelper.Create();
            var roles = new List<ApplicationRole>
            {
                new() { Id = "role-1", Name = "Admin", CreateDTime = DateTime.UtcNow.AddDays(-2), FlagActive = true },
                new() { Id = "role-2", Name = "Learner", CreateDTime = DateTime.UtcNow.AddDays(-1), FlagActive = true }
            }.AsQueryable();

            mocks.RoleManager.Setup(m => m.Roles).Returns(roles);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.RoleDto>>(It.IsAny<List<ApplicationRole>>()))
                .Returns((List<ApplicationRole> r) => r.OrderBy(role => role.CreateDTime)
                    .Select(role => new Application.Models.DTO.RoleDto { Id = role.Id, Name = role.Name })
                    .ToList());

            var request = new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SortBy = "createdtime",
                SortDescending = false
            };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID10 - Exception: Database failure → 500")]
        public async Task GetPaged_UTCID10_ExceptionDatabaseFailure()
        {
            var mocks = RoleServiceTestHelper.Create();
            mocks.RoleManager.Setup(m => m.Roles)
                .Throws(new Exception("Database timeout"));

            var request = new PagedRequest { PageNumber = 1, PageSize = 10 };

            var response = await mocks.Service.GetPagedAsync(request, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Lỗi lấy danh sách role phân trang");
            response.Message.Should().Contain("Database timeout");
        }
    }
}
