using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report
{
    /// <summary>
    /// UT-GetCategoryPieReport: ReportService.GetCategoryPieReportAsync tests (full matrix).
    /// </summary>
    public class ReportServiceGetCategoryPieReportAccountTests
    {
        [Fact(DisplayName = "UTCID01 - Success - type=revenue")]
        public async Task GetCategoryPieReport_UTCID01_RevenueSuccess()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>
                {
                new() { OrderId = 1, CourseID = 10, TotalAmount = 300, Status = "Paid", CreateDTime = DateTime.UtcNow, Course = new Mst_Course { CourseID = 10, CourseTitle = "C1", CategoryID = 1, FlagActive = true } },
                new() { OrderId = 2, CourseID = 11, TotalAmount = 100, Status = "Paid", CreateDTime = DateTime.UtcNow, Course = new Mst_Course { CourseID = 11, CourseTitle = "C2", CategoryID = 2, FlagActive = true } }
                }));

            var response = await mocks.Service.GetCategoryPieReportAsync("revenue", CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Items.Should().HaveCount(2);
        }

        [Fact(DisplayName = "UTCID02 - Success - type=enrollment")]
        public async Task GetCategoryPieReport_UTCID02_EnrollmentSuccess()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
                {
                    new() { CourseID = 10, FlagActive = true, Course = new Mst_Course { CourseID = 10, CategoryID = 1, FlagActive = true } },
                    new() { CourseID = 11, FlagActive = true, Course = new Mst_Course { CourseID = 11, CategoryID = 1, FlagActive = true } }
                }));

            var response = await mocks.Service.GetCategoryPieReportAsync("enrollment", CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Items.Should().HaveCount(1);
        }

        [Fact(DisplayName = "UTCID03 - Boundary - Empty type → 400")]
        public async Task GetCategoryPieReport_UTCID03_EmptyType()
        {
            var mocks = ReportServiceTestHelper.Create();
            var response = await mocks.Service.GetCategoryPieReportAsync(string.Empty, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Invalid type → 400")]
        public async Task GetCategoryPieReport_UTCID04_InvalidType()
        {
            var mocks = ReportServiceTestHelper.Create();
            var response = await mocks.Service.GetCategoryPieReportAsync("invalid", CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
        }

        [Fact(DisplayName = "UTCID05 - Normal - No data → empty list")]
        public async Task GetCategoryPieReport_UTCID05_NoData()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));
            mocks.EnrollmentRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));

            var response = await mocks.Service.GetCategoryPieReportAsync("revenue", CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.StatusCode.Should().Be(200);
            response.Data.Should().NotBeNull();
            response.Data!.Items.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID06 - Exception - Repo throws → 500")]
        public async Task GetCategoryPieReport_UTCID06_RepoException()
        {
            var mocks = ReportServiceTestHelper.Create();
            mocks.PayOrderRepo.Setup(r => r.Query())
                .Throws(new Exception("Database error"));

            var response = await mocks.Service.GetCategoryPieReportAsync("revenue", CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }
    }
}

