using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Report;

/// <summary>
/// UT-GetTopCoursesReport: ReportService.GetTopCoursesReportAsync tests (full matrix).
/// </summary>
public class ReportServiceGetTopCoursesReportAccountTests
{
    [Fact(DisplayName = "UTCID01 - Success - type=revenue")]
    public async Task GetTopCoursesReport_UTCID01_RevenueSuccess()
    {
        var mocks = ReportServiceTestHelper.Create();
        mocks.PayOrderRepo.Setup(r => r.Query())
            .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>
            {
                new() { OrderId = 1, CourseID = 10, TotalAmount = 200, Status = "Paid", CreateDTime = DateTime.UtcNow },
                new() { OrderId = 2, CourseID = 11, TotalAmount = 100, Status = "Paid", CreateDTime = DateTime.UtcNow }
            }));

        var response = await mocks.Service.GetTopCoursesReportAsync("revenue", 10, CancellationToken.None);

        response.IsSuccess.Should().BeTrue();
        response.StatusCode.Should().Be(200);
        response.Data.Should().NotBeNull();
    }

    [Fact(DisplayName = "UTCID02 - Success - type=enrollment")]
    public async Task GetTopCoursesReport_UTCID02_EnrollmentSuccess()
    {
        var mocks = ReportServiceTestHelper.Create();
        mocks.EnrollmentRepo.Setup(r => r.Query())
            .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>
            {
                new() { CourseID = 10, FlagActive = true },
                new() { CourseID = 10, FlagActive = true },
                new() { CourseID = 11, FlagActive = true }
            }));

        var response = await mocks.Service.GetTopCoursesReportAsync("enrollment", 10, CancellationToken.None);

        response.IsSuccess.Should().BeTrue();
        response.StatusCode.Should().Be(200);
        response.Data.Should().NotBeNull();
    }

    [Fact(DisplayName = "UTCID03 - Boundary - Empty type → 400")]
    public async Task GetTopCoursesReport_UTCID03_EmptyType()
    {
        var mocks = ReportServiceTestHelper.Create();
        var response = await mocks.Service.GetTopCoursesReportAsync(string.Empty, 10, CancellationToken.None);

        response.IsSuccess.Should().BeFalse();
        response.StatusCode.Should().Be(400);
        response.Message.Should().Contain("bắt buộc");
    }

    [Fact(DisplayName = "UTCID04 - Abnormal - Invalid type → 400")]
    public async Task GetTopCoursesReport_UTCID04_InvalidType()
    {
        var mocks = ReportServiceTestHelper.Create();
        var response = await mocks.Service.GetTopCoursesReportAsync("invalid", 10, CancellationToken.None);

        response.IsSuccess.Should().BeFalse();
        response.StatusCode.Should().Be(400);
        response.Message.Should().Contain("không hợp lệ");
    }

    [Fact(DisplayName = "UTCID05 - Boundary - topCount <= 0 → 400")]
    public async Task GetTopCoursesReport_UTCID05_TopCountNonPositive()
    {
        var mocks = ReportServiceTestHelper.Create();
        var response = await mocks.Service.GetTopCoursesReportAsync("revenue", 0, CancellationToken.None);

        response.IsSuccess.Should().BeFalse();
        response.StatusCode.Should().Be(400);
    }

    [Fact(DisplayName = "UTCID06 - Boundary - topCount exceeds max → 400")]
    public async Task GetTopCoursesReport_UTCID06_TopCountExceedsMax()
    {
        var mocks = ReportServiceTestHelper.Create();
        var response = await mocks.Service.GetTopCoursesReportAsync("revenue", 101, CancellationToken.None);

        response.IsSuccess.Should().BeFalse();
        response.StatusCode.Should().Be(400);
    }

    [Fact(DisplayName = "UTCID07 - Normal - No courses/orders → empty list")]
    public async Task GetTopCoursesReport_UTCID07_NoData()
    {
        var mocks = ReportServiceTestHelper.Create();
        mocks.PayOrderRepo.Setup(r => r.Query())
            .Returns(new TestAsyncEnumerable<Pay_Order>(new List<Pay_Order>()));
        mocks.EnrollmentRepo.Setup(r => r.Query())
            .Returns(new TestAsyncEnumerable<Stu_CourseEnrollment>(new List<Stu_CourseEnrollment>()));

        var response = await mocks.Service.GetTopCoursesReportAsync("revenue", 10, CancellationToken.None);

        response.IsSuccess.Should().BeTrue();
        response.StatusCode.Should().Be(200);
        response.Data.Should().NotBeNull();
        response.Data!.Items.Should().BeEmpty();
    }

    [Fact(DisplayName = "UTCID08 - Exception - Repo throws → 500")]
    public async Task GetTopCoursesReport_UTCID08_RepoException()
    {
        var mocks = ReportServiceTestHelper.Create();
        mocks.PayOrderRepo.Setup(r => r.Query())
            .Throws(new Exception("Database error"));

        var response = await mocks.Service.GetTopCoursesReportAsync("revenue", 10, CancellationToken.None);

        response.IsSuccess.Should().BeFalse();
        response.StatusCode.Should().Be(500);
        response.Message.Should().Contain("top khóa học");
    }
}

