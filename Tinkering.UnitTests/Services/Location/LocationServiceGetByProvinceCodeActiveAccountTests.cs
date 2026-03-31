using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Location
{
    /// <summary>
    /// UT-GetByProvinceCodeActive: LocationService.GetByProvinceCodeActiveAsync tests
    /// </summary>
    public class LocationServiceGetByProvinceCodeActiveAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Normal: Returns wards by province code")]
        public async Task GetByProvinceCodeActive_UTCID01_Success()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            var provinceCode = "01";
            var wards = new List<Domain.Models.Mst_Ward>
            {
                new() { Code = "001", Name = "Phường 1", ProvinceCode = provinceCode },
                new() { Code = "002", Name = "Phường 2", ProvinceCode = provinceCode }
            };

            mocks.LocationRepository.Setup(r => r.GetAllWardByIdAsync(provinceCode, It.IsAny<CancellationToken>()))
                .ReturnsAsync(wards);
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.MstWardDtos>>(wards))
                .Returns(wards.Select(w => new Application.Models.DTO.MstWardDtos
                {
                    Code = w.Code,
                    Name = w.Name
                }).ToList());

            // Act
            var response = await mocks.Service.GetByProvinceCodeActiveAsync(provinceCode, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().HaveCount(2);
        }

        [Fact(DisplayName = "UTCID02 - Normal: Empty wards → returns empty")]
        public async Task GetByProvinceCodeActive_UTCID02_EmptyWards()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            mocks.LocationRepository.Setup(r => r.GetAllWardByIdAsync("01", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Domain.Models.Mst_Ward>());
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.MstWardDtos>>(It.IsAny<List<Domain.Models.Mst_Ward>>()))
                .Returns(new List<Application.Models.DTO.MstWardDtos>());

            // Act
            var response = await mocks.Service.GetByProvinceCodeActiveAsync("01", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID03 - Boundary: Empty province code → still processes")]
        public async Task GetByProvinceCodeActive_UTCID03_BoundaryEmptyCode()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            mocks.LocationRepository.Setup(r => r.GetAllWardByIdAsync("", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Domain.Models.Mst_Ward>());
            mocks.Mapper.Setup(m => m.Map<List<Application.Models.DTO.MstWardDtos>>(It.IsAny<List<Domain.Models.Mst_Ward>>()))
                .Returns(new List<Application.Models.DTO.MstWardDtos>());

            // Act
            var response = await mocks.Service.GetByProvinceCodeActiveAsync("", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID04 - Exception: Database failure → 500")]
        public async Task GetByProvinceCodeActive_UTCID04_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = LocationServiceTestHelper.Create();
            mocks.LocationRepository.Setup(r => r.GetAllWardByIdAsync("01", It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var response = await mocks.Service.GetByProvinceCodeActiveAsync("01", CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("error");
        }
    }
}

