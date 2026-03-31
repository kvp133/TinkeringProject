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
    public class PayOrderServiceTestHelper
    {
        public PayOrderService Service { get; set; } = null!;
        public Mock<IBaseRepository<Pay_Order>> OrderRepo { get; set; } = null!;
        public Mock<IBaseRepository<Pay_Transaction>> TransactionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseEnrollment>> EnrollmentRepo { get; set; } = null!;
        public Mock<IMstCourseRepository> CourseRepo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;
        public Mock<IPayOSService> PayOSService { get; set; } = null!;
        public Mock<IPayOrderNotificationService> NotificationService { get; set; } = null!;
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; } = null!;
        public Mock<IVideoRepository> VideoRepo { get; set; } = null!;
        public Mock<IVideoService> VideoService { get; set; } = null!;
        public Mock<IEmailService> EmailService { get; set; } = null!;
        public Mock<IBaseRepository<Mst_CourseModule>> CourseModuleRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Lesson>> LessonRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartVideo>> LessonPartVideoRepo { get; set; } = null!;
        public Mock<IElasticService> ElasticService { get; set; } = null!;

        public static PayOrderServiceTestHelper Create()
        {
            var orderRepo = new Mock<IBaseRepository<Pay_Order>>();
            var transactionRepo = new Mock<IBaseRepository<Pay_Transaction>>();
            var enrollmentRepo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            var courseRepo = new Mock<IMstCourseRepository>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();
            var payOSService = new Mock<IPayOSService>();
            var notificationService = new Mock<IPayOrderNotificationService>();
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null!, null!, null!, null!, null!, null!, null!, null!);
            var videoRepo = new Mock<IVideoRepository>();
            var videoService = new Mock<IVideoService>();
            var emailService = new Mock<IEmailService>();
            var courseModuleRepo = new Mock<IBaseRepository<Mst_CourseModule>>();
            var lessonRepo = new Mock<IBaseRepository<Mst_Lesson>>();
            var lessonPartRepo = new Mock<IBaseRepository<Cor_LessonPart>>();
            var lessonPartVideoRepo = new Mock<IBaseRepository<Cor_LessonPartVideo>>();
            var elasticService = new Mock<IElasticService>();

            var service = new PayOrderService(
                orderRepo.Object,
                transactionRepo.Object,
                enrollmentRepo.Object,
                courseRepo.Object,
                mapper.Object,
                currentUser.Object,
                payOSService.Object,
                notificationService.Object,
                userManager.Object,
                videoRepo.Object,
                videoService.Object,
                emailService.Object,
                courseModuleRepo.Object,
                lessonRepo.Object,
                lessonPartRepo.Object,
                lessonPartVideoRepo.Object,
                elasticService.Object);

            return new PayOrderServiceTestHelper
            {
                Service = service,
                OrderRepo = orderRepo,
                TransactionRepo = transactionRepo,
                EnrollmentRepo = enrollmentRepo,
                CourseRepo = courseRepo,
                Mapper = mapper,
                CurrentUser = currentUser,
                PayOSService = payOSService,
                NotificationService = notificationService,
                UserManager = userManager,
                VideoRepo = videoRepo,
                VideoService = videoService,
                EmailService = emailService,
                CourseModuleRepo = courseModuleRepo,
                LessonRepo = lessonRepo,
                LessonPartRepo = lessonPartRepo,
                LessonPartVideoRepo = lessonPartVideoRepo,
                ElasticService = elasticService
            };
        }
    }
}
