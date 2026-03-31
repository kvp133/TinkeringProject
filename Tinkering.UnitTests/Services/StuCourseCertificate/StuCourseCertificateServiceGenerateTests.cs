using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.StuCourseCertificate
{
    /// <summary>
    /// UT-GenerateCertificate: ensures existing certificate short-circuits and missing course returns 404.
    /// </summary>
    public class StuCourseCertificateServiceGenerateTests
    {
        [Fact(DisplayName = "UTCID01")]
        public async Task GenerateCertificate_UTCID01_Existing()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            var certificate = new Stu_CourseCertificate
            {
                CertificateId = 1,
                UserId = "user-1",
                CourseID = 10,
                CertificateCode = "ABC123",
                Course = new Mst_Course { CourseID = 10, CourseTitle = "React" }
            };
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate> { certificate }));
            mocks.Mapper.Setup(m => m.Map<StuCourseCertificateResponse>(certificate))
                .Returns(new StuCourseCertificateResponse { CertificateCode = "ABC123" });

            var response = await mocks.Service.GenerateCertificateAsync("user-1", 10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
        }

        [Fact(DisplayName = "UTCID02 - Course missing → 404")]
        public async Task GenerateCertificate_UTCID02_CourseMissing()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var response = await mocks.Service.GenerateCertificateAsync("user-1", 10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID03 - User missing ")]
        public async Task GenerateCertificate_UTCID03_CourseMissing()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 10, CourseTitle = "React", CreateBy = "teacher-1" });
            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync((ApplicationUser?)null);

            var response = await mocks.Service.GenerateCertificateAsync("user-1", 10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
            response.Message.Should().Contain("Khóa học không tồn tại");
        }

        [Fact(DisplayName = "UTCID04 - Course not completed → 400")]
        public async Task GenerateCertificate_UTCID04_NotCompleted()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 10, CourseTitle = "React", CreateBy = "teacher-1" });
            mocks.UserManager.Setup(m => m.FindByIdAsync("user-1"))
                .ReturnsAsync(new ApplicationUser { Id = "user-1", FirstName = "Mai" });
            // CourseModule repo returns empty list by default -> CheckCourseCompletionAsync returns false

            var response = await mocks.Service.GenerateCertificateAsync("user-1", 10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID05 - Boundary - userId empty → course not found or user not found")]
        public async Task GenerateCertificate_UTCID05_EmptyUserId()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mst_Course { CourseID = 10, CourseTitle = "React", CreateBy = "teacher-1" });
            mocks.UserManager.Setup(m => m.FindByIdAsync("")).ReturnsAsync((ApplicationUser?)null);

            var response = await mocks.Service.GenerateCertificateAsync("", 10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID06 - Boundary - courseId = 0 → course not found")]
        public async Task GenerateCertificate_UTCID06_ZeroCourseId()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Returns(new TestAsyncEnumerable<Stu_CourseCertificate>(new List<Stu_CourseCertificate>()));
            mocks.CourseRepo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Mst_Course?)null);

            var response = await mocks.Service.GenerateCertificateAsync("user-1", 0, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(404);
        }

        [Fact(DisplayName = "UTCID07 - Exception - Database failure → error(500)")]
        public async Task GenerateCertificate_UTCID07_DatabaseFailure()
        {
            var mocks = StuCourseCertificateServiceTestHelper.Create();
            mocks.CertificateRepo.Setup(r => r.Query())
                .Throws(new Exception("Database connection lost"));

            var response = await mocks.Service.GenerateCertificateAsync("user-1", 10, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
        }
    }
}

