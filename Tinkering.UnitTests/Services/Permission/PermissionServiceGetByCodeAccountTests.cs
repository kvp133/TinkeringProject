using System;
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
    /// UT-GetByCode: PermissionService.GetByCodeAsync tests
    /// </summary>
    public class PermissionServiceGetByCodeAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns permission by code")]
        public async Task GetByCode_UTCID01_Success()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            var permissionCode = "perm-view-course";
            var permission = new Sys_Permission
            {
                PermissionCode = permissionCode,
                PermissionName = "View Course",
                FlagActive = true
            };

            mocks.Repo.Setup(r => r.GetByIdAsync(permissionCode, It.IsAny<CancellationToken>()))
                .ReturnsAsync(permission);
            mocks.Mapper.Setup(m => m.Map<Application.Models.DTO.PermissionDto>(permission))
                .Returns(new Application.Models.DTO.PermissionDto
                {
                    PermissionCode = permissionCode,
                    PermissionName = "View Course"
                });

            // Act
            var response = await mocks.Service.GetByCodeAsync(permissionCode, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.PermissionCode.Should().Be(permissionCode);
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Permission not found → 404")]
        public async Task GetByCode_UTCID02_NotFound()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetByIdAsync("non-existent", It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sys_Permission?)null);

            // Act
            var response = await mocks.Service.GetByCodeAsync("non-existent", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Không tìm thấy");
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty code → 400")]
        public async Task GetByCode_UTCID03_BoundaryEmptyCode()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();

            // Act
            var response = await mocks.Service.GetByCodeAsync("", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("không được để trống");
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Null code → 400")]
        public async Task GetByCode_UTCID04_BoundaryNullCode()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();

            // Act
            var response = await mocks.Service.GetByCodeAsync(null!, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Whitespace code → 400")]
        public async Task GetByCode_UTCID05_BoundaryWhitespaceCode()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();

            // Act
            var response = await mocks.Service.GetByCodeAsync("   ", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID06 - Exception: Database failure → 500")]
        public async Task GetByCode_UTCID06_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = PermissionServiceTestHelper.Create();
            mocks.Repo.Setup(r => r.GetByIdAsync("perm-1", It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database timeout"));

            // Act
            var response = await mocks.Service.GetByCodeAsync("perm-1", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }
    }
}

