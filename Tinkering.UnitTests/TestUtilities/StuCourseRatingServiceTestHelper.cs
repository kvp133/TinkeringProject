using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class StuCourseRatingServiceTestHelper
    {
        public StuCourseRatingService Service { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseRating>> RatingRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseEnrollment>> EnrollmentRepo { get; set; } = null!;
        public Mock<IMstCourseRepository> CourseRepo { get; set; } = null!;
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;

        public static StuCourseRatingServiceTestHelper Create()
        {
            var ratingRepo = new Mock<IBaseRepository<Stu_CourseRating>>();
            var enrollmentRepo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            var courseRepo = new Mock<IMstCourseRepository>();
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null!, null!, null!, null!, null!, null!, null!, null!);
            var currentUser = new Mock<ICurrentUserService>();
            var mapper = new Mock<IMapper>();

            var service = new StuCourseRatingService(
                ratingRepo.Object,
                enrollmentRepo.Object,
                courseRepo.Object,
                userManager.Object,
                currentUser.Object,
                mapper.Object);

            return new StuCourseRatingServiceTestHelper
            {
                Service = service,
                RatingRepo = ratingRepo,
                EnrollmentRepo = enrollmentRepo,
                CourseRepo = courseRepo,
                UserManager = userManager,
                CurrentUser = currentUser,
                Mapper = mapper
            };
        }
    }
}
