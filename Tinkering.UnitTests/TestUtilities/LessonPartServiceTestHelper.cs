using AutoMapper;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.UnitTests.TestUtilities
{
    public class LessonPartServiceTestHelper
    {
        public CorLessonPartService Service { get; set; } = null!;
        public Mock<IBaseRepository<Stu_CodeSubmission>> CodeSubmissionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_QuizResult>> QuizResultRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_TheoryCompletion>> TheoryCompletionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_VideoProgress>> VideoProgressRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartTheory>> LessonPartTheoryRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartVideo>> LessonPartVideoRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Lesson>> LessonRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Course>> CourseRepo { get; set; } = null!; // Course repository mock
        public Mock<IBaseRepository<Cor_LessonPartQuiz>> LessonPartQuizRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartQuizOption>> LessonPartQuizOptionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Stu_QuizResultOption>> QuizResultOptionRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartCode>> LessonPartCodeRepo { get; set; } = null!;
        public Mock<IBaseRepository<Cor_LessonPartCodeTestCase>> LessonPartCodeTestCaseRepo { get; set; } = null!;
        public Mock<IBaseRepository<Mst_Language>> LanguageRepo { get; set; } = null!;
        public Mock<IMapper> Mapper { get; set; } = null!;
        public Mock<ICurrentUserService> CurrentUser { get; set; } = null!;
        public Mock<IStuCourseEnrollmentService> EnrollmentService { get; set; } = null!;
        public Mock<IJudge0Service> Judge0Service { get; set; } = null!;
        public Mock<IFileService> FileService { get; set; } = null!;

        // Convenience properties with shorter names
        public Mock<IBaseRepository<Cor_LessonPartTheory>> TheoryRepo => LessonPartTheoryRepo;


        public static LessonPartServiceTestHelper Create()
        {
            var codeSubmissionRepo = new Mock<IBaseRepository<Stu_CodeSubmission>>();
            var quizResultRepo = new Mock<IBaseRepository<Stu_QuizResult>>();
            var theoryCompletionRepo = new Mock<IBaseRepository<Stu_TheoryCompletion>>();
            var videoProgressRepo = new Mock<IBaseRepository<Stu_VideoProgress>>();
            var lessonPartRepo = new Mock<IBaseRepository<Cor_LessonPart>>();
            var lessonPartTheoryRepo = new Mock<IBaseRepository<Cor_LessonPartTheory>>();
            var lessonPartVideoRepo = new Mock<IBaseRepository<Cor_LessonPartVideo>>();
            var lessonRepo = new Mock<IBaseRepository<Mst_Lesson>>();
            var moduleRepo = new Mock<IBaseRepository<Mst_CourseModule>>();
            var courseRepo = new Mock<IBaseRepository<Mst_Course>>();
            var lessonPartQuizRepo = new Mock<IBaseRepository<Cor_LessonPartQuiz>>();
            var lessonPartQuizOptionRepo = new Mock<IBaseRepository<Cor_LessonPartQuizOption>>();
            var quizResultOptionRepo = new Mock<IBaseRepository<Stu_QuizResultOption>>();
            var lessonPartCodeRepo = new Mock<IBaseRepository<Cor_LessonPartCode>>();
            var lessonPartCodeTestCaseRepo = new Mock<IBaseRepository<Cor_LessonPartCodeTestCase>>();
            var languageRepo = new Mock<IBaseRepository<Mst_Language>>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();
            var enrollmentService = new Mock<IStuCourseEnrollmentService>();
            var judge0Service = new Mock<IJudge0Service>();
            var fileService = new Mock<IFileService>();

            var service = new CorLessonPartService(
                codeSubmissionRepo.Object,
                quizResultRepo.Object,
                theoryCompletionRepo.Object,
                videoProgressRepo.Object,
                lessonPartRepo.Object,
                lessonPartTheoryRepo.Object,
                lessonPartVideoRepo.Object,
                lessonRepo.Object,
                moduleRepo.Object,
                lessonPartQuizRepo.Object,
                lessonPartQuizOptionRepo.Object,
                quizResultOptionRepo.Object,
                lessonPartCodeRepo.Object,
                lessonPartCodeTestCaseRepo.Object,
                languageRepo.Object,
                mapper.Object,
                currentUser.Object,
                enrollmentService.Object,
                judge0Service.Object,
                fileService.Object);

            return new LessonPartServiceTestHelper
            {
                Service = service,
                CodeSubmissionRepo = codeSubmissionRepo,
                QuizResultRepo = quizResultRepo,
                TheoryCompletionRepo = theoryCompletionRepo,
                VideoProgressRepo = videoProgressRepo,
                LessonPartRepo = lessonPartRepo,
                LessonPartTheoryRepo = lessonPartTheoryRepo,
                LessonPartVideoRepo = lessonPartVideoRepo,
                LessonRepo = lessonRepo,
                ModuleRepo = moduleRepo,
                CourseRepo = courseRepo,
                LessonPartQuizRepo = lessonPartQuizRepo,
                LessonPartQuizOptionRepo = lessonPartQuizOptionRepo,
                QuizResultOptionRepo = quizResultOptionRepo,
                LessonPartCodeRepo = lessonPartCodeRepo,
                LessonPartCodeTestCaseRepo = lessonPartCodeTestCaseRepo,
                LanguageRepo = languageRepo,
                Mapper = mapper,
                CurrentUser = currentUser,
                EnrollmentService = enrollmentService,
                Judge0Service = judge0Service,
                FileService = fileService
            };
        }
    }
}
