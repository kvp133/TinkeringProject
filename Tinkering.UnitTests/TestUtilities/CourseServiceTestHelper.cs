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
    public class CourseServiceTestHelper
    {
        public MstCourseService Service { get; set; }
        public Mock<IMstCourseRepository> CourseRepo { get; set; }
        public Mock<ICurrentUserService> CurrentUser { get; set; }
        
        // Additional mocks that may be needed
        public Mock<IBaseRepository<Mst_Level>> RepoLevel { get; set; }
        public Mock<IBaseRepository<Mst_Category>> RepoCategory { get; set; }
        public Mock<IBaseRepository<Mst_CourseModule>> RepoCourseModule { get; set; }
        public Mock<IBaseRepository<Mst_Lesson>> RepoLesson { get; set; }
        public Mock<IBaseRepository<Cor_LessonPart>> RepoLessonPart { get; set; }
        public Mock<IBaseRepository<Cor_LessonPartVideo>> RepoLessonPartVideo { get; set; }
        public Mock<IBaseRepository<Cor_LessonPartTheory>> RepoLessonPartTheory { get; set; }
        public Mock<IBaseRepository<Cor_LessonPartCode>> RepoLessonPartCode { get; set; }
        public Mock<IBaseRepository<Cor_LessonPartCodeTestCase>> RepoLessonPartCodeTestCase { get; set; }
        public Mock<IBaseRepository<Cor_LessonPartQuiz>> RepoLessonPartQuiz { get; set; }
        public Mock<IBaseRepository<Cor_LessonPartQuizOption>> RepoLessonPartQuizOption { get; set; }
        public Mock<IBaseRepository<Sys_File>> RepoSysFile { get; set; }
        public Mock<IBaseRepository<Mst_Video>> RepoVideo { get; set; }
        public Mock<IBaseRepository<Mst_Language>> RepoLanguage { get; set; }
        public Mock<IFileService> FileService { get; set; }
        public Mock<IBunnyService> BunnyService { get; set; }
        public Mock<IMapper> Mapper { get; set; }
        public Mock<UserManager<ApplicationUser>> UserManager { get; set; }
        public Mock<IBaseRepository<Stu_CourseEnrollment>> RepoCourseEnrollment { get; set; }
        public Mock<IBaseRepository<Stu_VideoProgress>> RepoStuVideoProgress { get; set; }
        public Mock<IBaseRepository<Stu_TheoryCompletion>> RepoStuTheoryCompletion { get; set; }
        public Mock<IBaseRepository<Stu_QuizResult>> RepoStuQuizResult { get; set; }
        public Mock<IBaseRepository<Stu_CodeSubmission>> RepoStuCodeSubmission { get; set; }
        public Mock<IBaseRepository<Cor_CourseReference>> RepoCourseReference { get; set; }
        public Mock<IBaseRepository<Stu_CourseRating>> RepoCourseRating { get; set; }
        public Mock<IElasticService> ElasticService { get; set; }
        public Mock<IElasticQueueService>? ElasticQueueService { get; set; }
        
        // Convenience properties with shorter names
        public Mock<IBaseRepository<Stu_CourseEnrollment>> EnrollmentRepo => RepoCourseEnrollment;
        public Mock<IBaseRepository<Stu_CourseRating>> RatingRepo => RepoCourseRating;
        public Mock<IBaseRepository<Mst_Level>> LevelRepo => RepoLevel;
        public Mock<IBaseRepository<Mst_Category>> CategoryRepo => RepoCategory;
        public Mock<IBaseRepository<Mst_Lesson>> LessonRepo => RepoLesson;
        public Mock<IBaseRepository<Cor_LessonPart>> LessonPartRepo => RepoLessonPart;
        public Mock<IBaseRepository<Cor_CourseReference>> CourseReferenceRepo => RepoCourseReference;
        public Mock<IBaseRepository<Mst_CourseModule>> ModuleRepo => RepoCourseModule;
        public Mock<IBaseRepository<Sys_File>> SysFileRepo => RepoSysFile;
        public Mock<IBaseRepository<Mst_Video>> VideoRepo => RepoVideo;
        public Mock<IBaseRepository<Mst_Language>> LanguageRepo => RepoLanguage;

        public static CourseServiceTestHelper Create()
        {
            var courseRepo = new Mock<IMstCourseRepository>();
            var repoLevel = new Mock<IBaseRepository<Mst_Level>>();
            var repoCategory = new Mock<IBaseRepository<Mst_Category>>();
            var repoCourseModule = new Mock<IBaseRepository<Mst_CourseModule>>();
            var repoLesson = new Mock<IBaseRepository<Mst_Lesson>>();
            var repoLessonPart = new Mock<IBaseRepository<Cor_LessonPart>>();
            var repoLessonPartVideo = new Mock<IBaseRepository<Cor_LessonPartVideo>>();
            var repoLessonPartTheory = new Mock<IBaseRepository<Cor_LessonPartTheory>>();
            var repoLessonPartCode = new Mock<IBaseRepository<Cor_LessonPartCode>>();
            var repoLessonPartCodeTestCase = new Mock<IBaseRepository<Cor_LessonPartCodeTestCase>>();
            var repoLessonPartQuiz = new Mock<IBaseRepository<Cor_LessonPartQuiz>>();
            var repoLessonPartQuizOption = new Mock<IBaseRepository<Cor_LessonPartQuizOption>>();
            var repoSysFile = new Mock<IBaseRepository<Sys_File>>();
            var repoVideo = new Mock<IBaseRepository<Mst_Video>>();
            var repoLanguage = new Mock<IBaseRepository<Mst_Language>>();
            var fileService = new Mock<IFileService>();
            var bunnyService = new Mock<IBunnyService>();
            var mapper = new Mock<IMapper>();
            var currentUser = new Mock<ICurrentUserService>();
            
            var userManager = new Mock<UserManager<ApplicationUser>>(
                new Mock<IUserStore<ApplicationUser>>().Object,
                null, null, null, null, null, null, null, null);
            
            var repoCourseEnrollment = new Mock<IBaseRepository<Stu_CourseEnrollment>>();
            var repoStuVideoProgress = new Mock<IBaseRepository<Stu_VideoProgress>>();
            var repoStuTheoryCompletion = new Mock<IBaseRepository<Stu_TheoryCompletion>>();
            var repoStuQuizResult = new Mock<IBaseRepository<Stu_QuizResult>>();
            var repoStuCodeSubmission = new Mock<IBaseRepository<Stu_CodeSubmission>>();
            var repoCourseReference = new Mock<IBaseRepository<Cor_CourseReference>>();
            var repoCourseRating = new Mock<IBaseRepository<Stu_CourseRating>>();
            var elasticService = new Mock<IElasticService>();
            var elasticQueueService = new Mock<IElasticQueueService>();

            var service = new MstCourseService(
                courseRepo.Object,
                repoLevel.Object,
                repoCategory.Object,
                repoCourseModule.Object,
                repoLesson.Object,
                repoLessonPart.Object,
                repoLessonPartVideo.Object,
                repoLessonPartTheory.Object,
                repoLessonPartCode.Object,
                repoLessonPartCodeTestCase.Object,
                repoLessonPartQuiz.Object,
                repoLessonPartQuizOption.Object,
                repoSysFile.Object,
                repoVideo.Object,
                repoLanguage.Object,
                fileService.Object,
                bunnyService.Object,
                mapper.Object,
                currentUser.Object,
                userManager.Object,
                repoCourseEnrollment.Object,
                repoStuVideoProgress.Object,
                repoStuTheoryCompletion.Object,
                repoStuQuizResult.Object,
                repoStuCodeSubmission.Object,
                repoCourseReference.Object,
                repoCourseRating.Object,
                elasticService.Object,
                elasticQueueService.Object);

            return new CourseServiceTestHelper
            {
                Service = service,
                CourseRepo = courseRepo,
                CurrentUser = currentUser,
                RepoLevel = repoLevel,
                RepoCategory = repoCategory,
                RepoCourseModule = repoCourseModule,
                RepoLesson = repoLesson,
                RepoLessonPart = repoLessonPart,
                RepoLessonPartVideo = repoLessonPartVideo,
                RepoLessonPartTheory = repoLessonPartTheory,
                RepoLessonPartCode = repoLessonPartCode,
                RepoLessonPartCodeTestCase = repoLessonPartCodeTestCase,
                RepoLessonPartQuiz = repoLessonPartQuiz,
                RepoLessonPartQuizOption = repoLessonPartQuizOption,
                RepoSysFile = repoSysFile,
                RepoVideo = repoVideo,
                RepoLanguage = repoLanguage,
                FileService = fileService,
                BunnyService = bunnyService,
                Mapper = mapper,
                UserManager = userManager,
                RepoCourseEnrollment = repoCourseEnrollment,
                RepoStuVideoProgress = repoStuVideoProgress,
                RepoStuTheoryCompletion = repoStuTheoryCompletion,
                RepoStuQuizResult = repoStuQuizResult,
                RepoStuCodeSubmission = repoStuCodeSubmission,
                RepoCourseReference = repoCourseReference,
                RepoCourseRating = repoCourseRating,
                ElasticService = elasticService,
                ElasticQueueService = elasticQueueService
            };
        }
    }
}

