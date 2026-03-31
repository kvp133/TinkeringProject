using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Permission
{
    /// <summary>
    /// UT-GetActivePermissions: PermissionService.GetActivePermissionsAsync tests
    /// </summary>
    public class PermissionServiceGetActivePermissionsAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns only active permissions")]
        public async Task GetActivePermissions_UTCID01_Success()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            var permissions = new List<Sys_Permission>
            {
                new() { PermissionCode = "perm-1", PermissionName = "View Course", FlagActive = true },
                new() { PermissionCode = "perm-2", PermissionName = "Edit Course", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.FindAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Sys_Permission, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(permissions);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.PermissionDto>>(permissions))
                .Returns(permissions.Select(p => new Application.Models.DTO.PermissionDto
                {
                    PermissionCode = p.PermissionCode,
                    PermissionName = p.PermissionName
                }).ToList());

            // Act
            var response = await mocks.Service.GetActivePermissionsAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().HaveCount(2);
            response.Data.All(p => p.PermissionCode.StartsWith("perm-")).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID02 - Normal: Empty active permissions → returns empty")]
        public async Task GetActivePermissions_UTCID02_EmptyActive()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.FindAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Sys_Permission, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Sys_Permission>());
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.PermissionDto>>(It.IsAny<List<Sys_Permission>>()))
                .Returns(new List<Application.Models.DTO.PermissionDto>());

            // Act
            var response = await mocks.Service.GetActivePermissionsAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → 500")]
        public async Task GetActivePermissions_UTCID03_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.FindAsync(
                    It.IsAny<System.Linq.Expressions.Expression<System.Func<Sys_Permission, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var response = await mocks.Service.GetActivePermissionsAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("error");
        }
    }
}

