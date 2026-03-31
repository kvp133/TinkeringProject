using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class ReportServiceTestHelper
    {
        public ReportService Service { get; set; } = null!;
        public Mock<IMstCourseRepository> CourseRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_CourseModule>> CourseModuleRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Lesson>> LessonRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseEnrollment>> EnrollmentRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartVideo>> LessonPartVideoRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartTheory>> LessonPartTheoryRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartQuiz>> LessonPartQuizRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartCode>> LessonPartCodeRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_VideoProgress>> VideoProgressRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_TheoryCompletion>> TheoryCompletionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_QuizResult>> QuizResultRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CodeSubmission>> CodeSubmissionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Pay_Order>> PayOrderRepo { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;
        public ApplicationContextDB DbContext { get; set; } = null!;
        public Mock<IActiveUserService> ActiveUserService { get; set; } = null!;

        public static ReportServiceTestHelper Create()
        {
            var courseRepo = new Mock<IMstCourseRepository>();
            var courseModuleRepo = new Mock<IBaseRepository<Mst_CourseModule>>();
            var lessonRepo = new Mock<IBaseRepository<Mst_Lesson>>();
            var lessonPartRepo = new Mock<IBaseRepository<Cor_LessonPart>>();
            var enrollmentRepo = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            var lessonPartVideoRepo = new Mock<IBaseRepository<Cor_LessonPartVideo>>();
            var lessonPartTheoryRepo = new Mock<IBaseRepository<Cor_LessonPartTheory>>();
            var lessonPartQuizRepo = new Mock<IBaseRepository<Cor_LessonPartQuiz>>();
            var lessonPartCodeRepo = new Mock<IBaseRepository<Cor_LessonPartCode>>();
            var videoProgressRepo = new Mock<IBaseRepository<Stu_VideoProgress>>();
            var theoryCompletionRepo = new Mock<IBaseRepository<Stu_TheoryCompletion>>();
            var quizResultRepo = new Mock<IBaseRepository<Stu_QuizResult>>();
            var codeSubmissionRepo = new Mock<IBaseRepository<Stu_CodeSubmission>>();
            var payOrderRepo = new Mock<IBaseRepository<Pay_Order>>();
            var currentUser = new Mock<ICurrentUserService>();
            // Use in-memory database - ApplicationContextDB is concrete class, cannot be fully mocked
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase($"ReportServiceTest_{System.Guid.NewGuid()}")
                .Options;
            var dbContext = new ApplicationContextDB(options);
            var activeUserService = new Mock<IActiveUserService>();

            var service = new ReportService(
                courseRepo.Object,
                courseModuleRepo.Object,
                lessonRepo.Object,
                lessonPartRepo.Object,
                enrollmentRepo.Object,
                lessonPartVideoRepo.Object,
                lessonPartTheoryRepo.Object,
                lessonPartQuizRepo.Object,
                lessonPartCodeRepo.Object,
                videoProgressRepo.Object,
                theoryCompletionRepo.Object,
                quizResultRepo.Object,
                codeSubmissionRepo.Object,
                payOrderRepo.Object,
                currentUser.Object,
                dbContext,
                activeUserService.Object);

            return new ReportServiceTestHelper
            {
                Service = service,
                CourseRepo = courseRepo,
                CourseModuleRepo = courseModuleRepo,
                LessonRepo = lessonRepo,
                LessonPartRepo = lessonPartRepo,
                EnrollmentRepo = enrollmentRepo,
                LessonPartVideoRepo = lessonPartVideoRepo,
                LessonPartTheoryRepo = lessonPartTheoryRepo,
                LessonPartQuizRepo = lessonPartQuizRepo,
                LessonPartCodeRepo = lessonPartCodeRepo,
                VideoProgressRepo = videoProgressRepo,
                TheoryCompletionRepo = theoryCompletionRepo,
                QuizResultRepo = quizResultRepo,
                CodeSubmissionRepo = codeSubmissionRepo,
                PayOrderRepo = payOrderRepo,
                CurrentUser = currentUser,
                DbContext = dbContext,
                ActiveUserService = activeUserService
            };
        }
    }
}
