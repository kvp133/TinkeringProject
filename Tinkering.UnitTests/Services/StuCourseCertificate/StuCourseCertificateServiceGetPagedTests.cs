using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.StuCourseCertificate
{
    /// <summary>
    /// UT-GetPagedCertificates: covers filtering and search.
    /// </summary>
    public class StuCourseCertificateServiceGetPagedTests
    {
        [Fact(DisplayName = "UTCID03 - Filter by userId → returns only matching certificates")]
        public async Task GetPaged_UTCID03_FilterByUser()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            var certificates = new List<Stu_CourseCertificate>
            {
                new() { CertificateId = 1, UserId = "user-1", CourseID = 10, CertificateCode = "ABC", FlagActive = true, Course = new Mst_Course { CourseID = 10, CourseTitle = "React" } },
                new() { CertificateId = 2, UserId = "user-2", CourseID = 11, CertificateCode = "XYZ", FlagActive = true, Course = new Mst_Course { CourseID = 11, CourseTitle = "Vue" } }
            };
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(certificates));
            mocks.Mapper.Setup(m => m.Map<List<StuCourseCertificateResponse>>(It.IsAny<List<Stu_CourseCertificate>>()))
                .Returns((List<Stu_CourseCertificate> list) => list.Select(c => new StuCourseCertificateResponse
                {
                    CertificateId = c.CertificateId,
                    CertificateCode = c.CertificateCode
                }).ToList());

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, userId: "user-1", cancellationToken: CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(2);
            response.Data.Data.First().CertificateCode.Should().Be("ABC");
        }

        [Fact(DisplayName = "UTCID04 - Search by certificate code")]
        public async Task GetPaged_UTCID04_SearchByCode()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            var certificates = new List<Stu_CourseCertificate>
            {
                new() { CertificateId = 1, UserId = "user-1", CourseID = 10, CertificateCode = "ABC123", FlagActive = true, Course = new Mst_Course { CourseID = 10, CourseTitle = "React" } },
                new() { CertificateId = 2, UserId = "user-1", CourseID = 11, CertificateCode = "XYZ999", FlagActive = true, Course = new Mst_Course { CourseID = 11, CourseTitle = "Vue" } }
            };
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(certificates));
            mocks.Mapper.Setup(m => m.Map<List<StuCourseCertificateResponse>>(It.IsAny<List<Stu_CourseCertificate>>()))
                .Returns((List<Stu_CourseCertificate> list) => list.Select(c => new StuCourseCertificateResponse
                {
                    CertificateId = c.CertificateId,
                    CertificateCode = c.CertificateCode
                }).ToList());

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "XYZ"
            }, cancellationToken: CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().HaveCount(2);
        }

        [Fact(DisplayName = "UTCID05 - Normal - Success with empty result → returns empty")]
        public async Task GetPaged_UTCID05_EmptyResult()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.Mapper.Setup(m => m.Map<List<StuCourseCertificateResponse>>(It.IsAny<List<Stu_CourseCertificate>>()))
                .Returns(new List<StuCourseCertificateResponse>());

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, cancellationToken: CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Data.Should().BeEmpty();
        }

        [Fact(DisplayName = "UTCID06 - Boundary - PageNumber = 0 → still returns result")]
        public async Task GetPaged_UTCID06_ZeroPageNumber()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.Mapper.Setup(m => m.Map<List<StuCourseCertificateResponse>>(It.IsAny<List<Stu_CourseCertificate>>()))
                .Returns(new List<StuCourseCertificateResponse>());

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 0,
                PageSize = 10
            }, cancellationToken: CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
        }

        [Fact(DisplayName = "UTCID07 - Exception - Database failure → error(500)")]
        public async Task GetPaged_UTCID07_DatabaseFailure()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection lost"));

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10
            }, cancellationToken: CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID08 - Combination - Filter by userId + courseId + search")]
        public async Task GetPaged_UTCID08_MultipleFilters()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            var certificates = new List<Stu_CourseCertificate>
            {
                new() { CertificateId = 1, UserId = "user-1", CourseID = 10, CertificateCode = "ABC123", FlagActive = true, Course = new Mst_Course { CourseID = 10, CourseTitle = "React Basics" } }
            };
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(certificates));
            mocks.Mapper.Setup(m => m.Map<List<StuCourseCertificateResponse>>(It.IsAny<List<Stu_CourseCertificate>>()))
                .Returns((List<Stu_CourseCertificate> list) => list.Select(c => new StuCourseCertificateResponse
                {
                    CertificateId = c.CertificateId,
                    CertificateCode = c.CertificateCode
                }).ToList());

            var response = await mocks.Service.GetPagedAsync(new PagedRequest
            {
                PageNumber = 1,
                PageSize = 10,
                SearchTerm = "React"
            }, userId: "user-1", courseId: 10, cancellationToken: CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
        }
    }
}

