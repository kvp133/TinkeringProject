using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetMonthlyRevenue: ReportService.GetMonthlyRevenueByYearAsync tests
    /// </summary>
    public class ReportServiceGetMonthlyRevenueAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Boundary: Year = 0 (current year) → success")]
        public async Task GetMonthlyRevenue_UTCID01_BoundaryYearZero()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(0, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Boundary: Year negative → uses current year")]
        public async Task GetMonthlyRevenue_UTCID02_BoundaryYearNegative()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(-1, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID03 - Normal: Valid year 2024 → success")]
        public async Task GetMonthlyRevenue_UTCID03_ValidYear()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(2024, CancellationToken.None);

            // Assert
            response.Data!.Year.Should().Be(2024);
        }

        [Fact(DisplayName = "UTCID04 - Boundary: Very old year (1900)")]
        public async Task GetMonthlyRevenue_UTCID04_BoundaryOldYear()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(1900, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID05 - Boundary: Future year (2100)")]
        public async Task GetMonthlyRevenue_UTCID05_BoundaryFutureYear()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()).AsQueryable());

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(2100, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();

        }

        [Fact(DisplayName = "UTCID06 - Exception: Database failure → 500")]
        public async Task GetMonthlyRevenue_UTCID06_ExceptionDatabaseFailure()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection lost"));

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(2024, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("lost");
        }

        [Fact(DisplayName = "UTCID07 - Exception: Query timeout → 500")]
        public async Task GetMonthlyRevenue_UTCID07_ExceptionQueryTimeout()
        {
            // Arrange
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Throws(new TimeoutException("Query execution timeout"));

            // Act
            var response = await mocks.Service.GetMonthlyRevenueByYearAsync(2024, CancellationToken.None);

            // Assert
            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("timeout");
        }
    }
}

