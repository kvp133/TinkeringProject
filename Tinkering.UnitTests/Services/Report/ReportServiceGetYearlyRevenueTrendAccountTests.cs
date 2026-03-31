using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetYearlyRevenueTrend: ReportService.GetYearlyRevenueTrendAsync tests (full matrix).
    /// </summary>
    public class ReportServiceGetYearlyRevenueTrendAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Success - Default 5-year range with orders")]
        public async Task GetYearlyRevenueTrend_UTCID01_SuccessDefaultRange()
        {
            var mocks = ReportServiceTestHelper.Create();
            var now = DateTime.UtcNow.Year;
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>
                {
                new() { OrderId = 1, TotalAmount = 100, CreateDTime = new DateTime(now, 1, 1), Status = "Paid" },
                new() { OrderId = 2, TotalAmount = 200, CreateDTime = new DateTime(now - 1, 1, 1), Status = "Paid" }
                }));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Points.Should().HaveCount(5);
            response.Data.Points.Sum(p => p.TotalRevenue).Should().Be(300);
        }

        [Fact(DisplayName = "UTCID02 - Normal - No orders → zeros")]
        public async Task GetYearlyRevenueTrend_UTCID02_NoOrders()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Points.Should().HaveCount(5);
            response.Data.Points.All(p => p.TotalRevenue == 0).Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID03 - Normal - Custom valid range")]
        public async Task GetYearlyRevenueTrend_UTCID03_CustomRange()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(2019, 2021, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.FromYear.Should().Be(2019);
            response.Data.ToYear.Should().Be(2021);
            response.Data.Points.Should().HaveCount(3);
        }

        [Fact(DisplayName = "UTCID04 - Boundary - Swapped years auto-correct")]
        public async Task GetYearlyRevenueTrend_UTCID04_SwappedYears()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(2022, 2020, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.FromYear.Should().Be(2020);
            response.Data.ToYear.Should().Be(2022);
        }

        [Fact(DisplayName = "UTCID05 - Boundary - Exceeds max range → 400")]
        public async Task GetYearlyRevenueTrend_UTCID05_ExceedsRange()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(1990, 2020, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("20 năm");
        }

        [Fact(DisplayName = "UTCID06 - Boundary - fromYear < 2000 → adjusted")]
        public async Task GetYearlyRevenueTrend_UTCID06_FromYearTooLow()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(1995, 2001, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.FromYear.Should().Be(2000);
        }

        [Fact(DisplayName = "UTCID07 - Boundary - toYear > currentYear+1 → adjusted")]
        public async Task GetYearlyRevenueTrend_UTCID07_ToYearTooHigh()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));

            var currentYear = DateTime.UtcNow.Year;
            var response = await mocks.Service.GetYearlyRevenueTrendAsync(currentYear, currentYear + 5, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.ToYear.Should().Be(currentYear + 1);
        }

        [Fact(DisplayName = "UTCID08 - Exception - PayOrderRepo throws → 500")]
        public async Task GetYearlyRevenueTrend_UTCID08_DbException()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection failed"));

            var response = await mocks.Service.GetYearlyRevenueTrendAsync(null, null, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("doanh thu theo năm");
        }
    }
}

