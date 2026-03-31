using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Moq;
using System.Net.Http;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class StuCourseCertificateServiceTestHelper
    {
        public StuCourseCertificateService Service { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CourseCertificate>> CertificateRepo { get; set; } = null!;
        public Mock<IMstCourseRepository> CourseRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_CourseModule>> CourseModuleRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Lesson>> LessonRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartTheory>> LessonPartTheoryRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartVideo>> LessonPartVideoRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartQuiz>> LessonPartQuizRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartCode>> LessonPartCodeRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_TheoryCompletion>> TheoryCompletionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_VideoProgress>> VideoProgressRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_QuizResult>> QuizResultRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CodeSubmission>> CodeSubmissionRepo { get; set; } = null!;
        public Mock<IFileService> FileService { get; set; } = null!;
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; } = null!;
        public Mock<IHttpClientFactory> HttpClientFactory { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;

        public static StuCourseCertificateServiceTestHelper Create()
        {
            var certificateRepo = new Mock<IBaseRepository<Stu_CourseCertificate>>();
            var courseRepo = new Mock<IMstCourseRepository>();
            var courseModuleRepo = new Mock<IBaseRepository<Mst_CourseModule>>();
            var lessonRepo = new Mock<IBaseRepository<Mst_Lesson>>();
            var lessonPartRepo = new Mock<IBaseRepository<Cor_LessonPart>>();
            var lessonPartTheoryRepo = new Mock<IBaseRepository<Cor_LessonPartTheory>>();
            var lessonPartVideoRepo = new Mock<IBaseRepository<Cor_LessonPartVideo>>();
            var lessonPartQuizRepo = new Mock<IBaseRepository<Cor_LessonPartQuiz>>();
            var lessonPartCodeRepo = new Mock<IBaseRepository<Cor_LessonPartCode>>();
            var theoryCompletionRepo = new Mock<IBaseRepository<Stu_TheoryCompletion>>();
            var videoProgressRepo = new Mock<IBaseRepository<Stu_VideoProgress>>();
            var quizResultRepo = new Mock<IBaseRepository<Stu_QuizResult>>();
            var codeSubmissionRepo = new Mock<IBaseRepository<Stu_CodeSubmission>>();
            var fileService = new Mock<IFileService>();
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null!, null!, null!, null!, null!, null!, null!, null!);
            var httpClientFactory = new Mock<IHttpClientFactory>();
            var mapper = new Mock<IMapper>();

            var service = new StuCourseCertificateService(
                certificateRepo.Object,
                courseRepo.Object,
                courseModuleRepo.Object,
                lessonRepo.Object,
                lessonPartRepo.Object,
                lessonPartTheoryRepo.Object,
                lessonPartVideoRepo.Object,
                lessonPartQuizRepo.Object,
                lessonPartCodeRepo.Object,
                theoryCompletionRepo.Object,
                videoProgressRepo.Object,
                quizResultRepo.Object,
                codeSubmissionRepo.Object,
                fileService.Object,
                userManager.Object,
                httpClientFactory.Object,
                mapper.Object);

            return new StuCourseCertificateServiceTestHelper
            {
                Service = service,
                CertificateRepo = certificateRepo,
                CourseRepo = courseRepo,
                CourseModuleRepo = courseModuleRepo,
                LessonRepo = lessonRepo,
                LessonPartRepo = lessonPartRepo,
                LessonPartTheoryRepo = lessonPartTheoryRepo,
                LessonPartVideoRepo = lessonPartVideoRepo,
                LessonPartQuizRepo = lessonPartQuizRepo,
                LessonPartCodeRepo = lessonPartCodeRepo,
                TheoryCompletionRepo = theoryCompletionRepo,
                VideoProgressRepo = videoProgressRepo,
                QuizResultRepo = quizResultRepo,
                CodeSubmissionRepo = codeSubmissionRepo,
                FileService = fileService,
                UserManager = userManager,
                HttpClientFactory = httpClientFactory,
                Mapper = mapper
            };
        }
    }
}
