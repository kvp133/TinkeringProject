using System;
using System.Collections.Generic;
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
    /// UT-GetAllPermissions: PermissionService.GetAllPermissionsAsync tests
    /// </summary>
    public class PermissionServiceGetAllPermissionsAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns all permissions")]
        public async Task GetAllPermissions_UTCID01_Success()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            var permissions = new List<Sys_Permission>
            {
                new() { PermissionCode = "perm-1", PermissionName = "View Course", FlagActive = true },
                new() { PermissionCode = "perm-2", PermissionName = "Edit Course", FlagActive = true }
            };

            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(permissions);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.PermissionDto>>(permissions))
                .Returns(permissions.Select(p => new Application.Models.DTO.PermissionDto
                {
                    PermissionCode = p.PermissionCode,
                    PermissionName = p.PermissionName
                }).ToList());

            // Act
            var response = await mocks.Service.GetAllPermissionsAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().HaveCount(2);
        }

        [Fact(DisplayName = "UTCID02 - Normal: Empty list → returns empty")]
        public async Task GetAllPermissions_UTCID02_EmptyList()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Sys_Permission>());
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.PermissionDto>>(It.IsAny<List<Sys_Permission>>()))
                .Returns(new List<Application.Models.DTO.PermissionDto>());

            // Act
            var response = await mocks.Service.GetAllPermissionsAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → 500")]
        public async Task GetAllPermissions_UTCID03_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection timeout"));

            // Act
            var response = await mocks.Service.GetAllPermissionsAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }
    }
}

