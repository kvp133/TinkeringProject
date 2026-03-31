using AutoMapper;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class StuCourseEnrollmentServiceTestHelper
    {
        public StuCourseEnrollmentService Service { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseEnrollment>> EnrollmentRepo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;

        public static StuCourseEnrollmentServiceTestHelper Create()
        {
            var enrollmentRepo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();

            var service = new StuCourseEnrollmentService(
                enrollmentRepo.Object,
                mapper.Object,
                currentUser.Object);

            return new StuCourseEnrollmentServiceTestHelper
            {
                Service = service,
                EnrollmentRepo = enrollmentRepo,
                Mapper = mapper,
                CurrentUser = currentUser
            };
        }
    }
}

