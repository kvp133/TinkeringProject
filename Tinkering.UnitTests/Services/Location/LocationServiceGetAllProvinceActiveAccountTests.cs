using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Location
{
    /// <summary>
    /// UT-GetAllProvinceActive: LocationService.GetAllProvinceActiveAsync tests
    /// </summary>
    public class LocationServiceGetAllProvinceActiveAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns all active provinces")]
        public async Task GetAllProvinceActive_UTCID01_Success()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            var provinces = new List<Domain.Models.Mst_Province>
            {
                new() { Code = "01", Name = "Hà Nội" },
                new() { Code = "02", Name = "Hồ Chí Minh" }
            };

            mocks.LocationRepository.Setup(r => r.GetAllProvinceAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(provinces);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.MstProviceDtos>>(provinces))
                .Returns(provinces.Select(p => new Application.Models.DTO.MstProviceDtos
                {
                    Code = p.Code,
                    Name = p.Name
                }).ToList());

            // Act
            var response = await mocks.Service.GetAllProvinceActiveAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().HaveCount(2);
        }

        [Fact(DisplayName = "UTCID02 - Normal: Empty list → returns empty")]
        public async Task GetAllProvinceActive_UTCID02_EmptyList()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            mocks.LocationRepository.Setup(r => r.GetAllProvinceAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Domain.Models.Mst_Province>());
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.MstProviceDtos>>(It.IsAny<List<Domain.Models.Mst_Province>>()))
                .Returns(new List<Application.Models.DTO.MstProviceDtos>());

            // Act
            var response = await mocks.Service.GetAllProvinceActiveAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Exception: Database failure → 500")]
        public async Task GetAllProvinceActive_UTCID03_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            mocks.LocationRepository.Setup(r => r.GetAllProvinceAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection timeout"));

            // Act
            var response = await mocks.Service.GetAllProvinceActiveAsync(CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }
    }
}

