using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Interfaces;
using System.Text.Json;
using Tinkering.Utils;
using Tinkering.Domain.Models.Common;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;
using System.Linq.Expressions;
using System.Linq;

namespace Tinkering.Application.Services
{
    public class MstCourseService : IMstCourseService
    {
        private readonly IMstCourseRepository _repo;
        private readonly IBaseRepository<Mst_Level> _repoLevel;
        private readonly IBaseRepository<Mst_Category> _repoCategory;
        private readonly IBaseRepository<Mst_CourseModule> _repoCourseModule;
        private readonly IBaseRepository<Mst_Lesson> _repoLesson;
        private readonly IBaseRepository<Cor_LessonPart> _repoLessonPart;
        private readonly IBaseRepository<Cor_LessonPartVideo> _repoLessonPartVideo;
        private readonly IBaseRepository<Cor_LessonPartTheory> _repoLessonPartTheory;
        private readonly IBaseRepository<Cor_LessonPartCode> _repoLessonPartCode;
        private readonly IBaseRepository<Cor_LessonPartCodeTestCase> _repoLessonPartCodeTestCase;
        private readonly IBaseRepository<Cor_LessonPartQuiz> _repoLessonPartQuiz;
        private readonly IBaseRepository<Cor_LessonPartQuizOption> _repoLessonPartQuizOption;
        private readonly IBaseRepository<Sys_File> _repoSysFile;
        private readonly IBaseRepository<Mst_Video> _repoVideo;
        private readonly IBaseRepository<Mst_Language> _repoLanguage;
        private readonly IFileService _fileService;
        private readonly IBunnyService _bunnyService;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBaseRepository<Stu_CourseEnrollment> _repoCourseEnrollment;
        private readonly IBaseRepository<Stu_VideoProgress> _repoStuVideoProgress;
        private readonly IBaseRepository<Stu_TheoryCompletion> _repoStuTheoryCompletion;
        private readonly IBaseRepository<Stu_QuizResult> _repoStuQuizResult;
        private readonly IBaseRepository<Stu_CodeSubmission> _repoStuCodeSubmission;
        private readonly IBaseRepository<Cor_CourseReference> _repoCourseReference;
        private readonly IBaseRepository<Stu_CourseRating> _repoCourseRating;
        private readonly IElasticService _elasticService;
        private readonly IElasticQueueService? _elasticQueueService;
        private const double CompletionThreshold = 99.99d;

        public MstCourseService(
            IMstCourseRepository repo,
            IBaseRepository<Mst_Level> repoLevel,
            IBaseRepository<Mst_Category> repoCategory,
            IBaseRepository<Mst_CourseModule> repoCourseModule,
            IBaseRepository<Mst_Lesson> repoLesson,
            IBaseRepository<Cor_LessonPart> repoLessonPart,
            IBaseRepository<Cor_LessonPartVideo> repoLessonPartVideo,
            IBaseRepository<Cor_LessonPartTheory> repoLessonPartTheory,
            IBaseRepository<Cor_LessonPartCode> repoLessonPartCode,
            IBaseRepository<Cor_LessonPartCodeTestCase> repoLessonPartCodeTestCase,
            IBaseRepository<Cor_LessonPartQuiz> repoLessonPartQuiz,
            IBaseRepository<Cor_LessonPartQuizOption> repoLessonPartQuizOption,
            IBaseRepository<Sys_File> repoSysFile,
            IBaseRepository<Mst_Video> repoVideo,
            IBaseRepository<Mst_Language> repoLanguage,
            IFileService fileService,
            IBunnyService bunnyService,
            IMapper mapper,
            ICurrentUserService currentUser,
            UserManager<ApplicationUser> userManager,
            IBaseRepository<Stu_CourseEnrollment> repoCourseEnrollment,
            IBaseRepository<Stu_VideoProgress> repoStuVideoProgress,
            IBaseRepository<Stu_TheoryCompletion> repoStuTheoryCompletion,
            IBaseRepository<Stu_QuizResult> repoStuQuizResult,
            IBaseRepository<Stu_CodeSubmission> repoStuCodeSubmission,
            IBaseRepository<Cor_CourseReference> repoCourseReference,
            IBaseRepository<Stu_CourseRating> repoCourseRating,
            IElasticService elasticService,
            IElasticQueueService? elasticQueueService = null)
        {
            _repo = repo;
            _repoLevel = repoLevel;
            _repoCategory = repoCategory;
            _repoCourseModule = repoCourseModule;
            _repoLesson = repoLesson;
            _repoLessonPart = repoLessonPart;
            _repoLessonPartVideo = repoLessonPartVideo;
            _repoLessonPartTheory = repoLessonPartTheory;
            _repoLessonPartCode = repoLessonPartCode;
            _repoLessonPartCodeTestCase = repoLessonPartCodeTestCase;
            _repoLessonPartQuiz = repoLessonPartQuiz;
            _repoLessonPartQuizOption = repoLessonPartQuizOption;
            _repoSysFile = repoSysFile;
            _repoVideo = repoVideo;
            _repoLanguage = repoLanguage;
            _fileService = fileService;
            _bunnyService = bunnyService;
            _mapper = mapper;
            _currentUser = currentUser;
            _userManager = userManager;
            _repoCourseEnrollment = repoCourseEnrollment;
            _repoStuVideoProgress = repoStuVideoProgress;
            _repoStuTheoryCompletion = repoStuTheoryCompletion;
            _repoStuQuizResult = repoStuQuizResult;
            _repoStuCodeSubmission = repoStuCodeSubmission;
            _repoCourseReference = repoCourseReference;
            _repoCourseRating = repoCourseRating;
            _elasticService = elasticService;
            _elasticQueueService = elasticQueueService;
        }
        public async Task<ApiResponse<CourseInfoResponse>> SaveCourseInfoAsync(SaveCourseInfoRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _repo.BeginTransactionAsync(cancellationToken);

                var errors = new List<string>();

                // Kiểm tra các trường bắt buộc
                if (string.IsNullOrWhiteSpace(request.CourseTitle))
                {
                    errors.Add("Tên khóa học không được để trống");
                }

                if (string.IsNullOrWhiteSpace(request.Slug))
                {
                    errors.Add("Slug không được để trống");
                }

                if (request.CategoryID <= 0)
                {
                    errors.Add("Category ID không hợp lệ");

                }

                if (request.LevelID <= 0)
                {
                    errors.Add("Level ID không hợp lệ");
                }

                var hasDirectImageUrl = !string.IsNullOrWhiteSpace(request.ImageUrl);
                var hasImageFileId = request.ImageFileId > 0;
                if (!hasDirectImageUrl && !hasImageFileId)
                {
                    errors.Add("Phải cung cấp ImageUrl hoặc ImageFileId");
                }

                // Kiểm tra định dạng Slug (chỉ chữ thường, số và dấu gạch ngang)
                if (!string.IsNullOrWhiteSpace(request.Slug) && !System.Text.RegularExpressions.Regex.IsMatch(request.Slug, @"^[a-z0-9-]+$"))
                {
                    errors.Add("Slug chỉ được chứa chữ thường, số và dấu gạch ngang");
                }

                // Kiểm tra độ dài chuỗi
                if (!string.IsNullOrWhiteSpace(request.CourseTitle) && request.CourseTitle.Length > 200)
                {
                    errors.Add("Tên khóa học không được vượt quá 200 ký tự");
                }

                if (!string.IsNullOrWhiteSpace(request.Slug) && request.Slug.Length > 100)
                {
                    errors.Add("Slug không được vượt quá 100 ký tự");
                }

                if (!string.IsNullOrWhiteSpace(request.Summary) && request.Summary.Length > 500)
                {
                    errors.Add("Tóm tắt không được vượt quá 500 ký tự");
                }

                if (!string.IsNullOrWhiteSpace(request.Description) && request.Description.Length > 2000)
                {
                    errors.Add("Mô tả không được vượt quá 2000 ký tự");
                }

                if (!string.IsNullOrWhiteSpace(request.Hook) && request.Hook.Length > 300)
                {
                    errors.Add("Hook không được vượt quá 300 ký tự");
                }

                // Kiểm tra Level có tồn tại
                if (request.LevelID > 0 && !await _repoLevel.AnyAsync(x => x.LevelID == request.LevelID, cancellationToken))
                {
                    errors.Add("Level không tồn tại");
                }

                // Kiểm tra Category có tồn tại
                if (request.CategoryID > 0 && !await _repoCategory.AnyAsync(x => x.CategoryID == request.CategoryID, cancellationToken))
                {
                    errors.Add("Category không tồn tại");
                }

                // Kiểm tra ImageFileId có tồn tại
                Sys_File? imageFile = null;
                if (!hasDirectImageUrl && hasImageFileId)
                {
                    imageFile = await _repoSysFile.GetByIdAsync(request.ImageFileId, cancellationToken);
                    if (imageFile == null)
                    {
                        errors.Add("File ảnh không tồn tại");
                    }
                }

                // Nếu có lỗi validation, trả về chúng
                if (errors.Count > 0)
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<CourseInfoResponse>.Error(errors, 400);
                }

                Mst_Course course;
                long courseId;

                if (request.CourseId.HasValue)
                {
                    // Cập nhật khóa học hiện có
                    var existingCourse = await _repo.GetByIdAsync(request.CourseId.Value, cancellationToken);
                    if (existingCourse == null)
                    {
                        await _repo.RollbackTransactionAsync(cancellationToken);
                        return ApiResponse<CourseInfoResponse>.Error("Khóa học không tồn tại", 400);
                    }
                    course = existingCourse;

                    // Kiểm tra khóa học có ở trạng thái Draft không
                    if (course.Status != Mst_Course.CourseStatus.Draft && course.Status != Mst_Course.CourseStatus.Rejected)
                    {
                        await _repo.RollbackTransactionAsync(cancellationToken);
                        return ApiResponse<CourseInfoResponse>.Error("Chỉ có thể chỉnh sửa khóa học ở trạng thái Draft hoặc Rejected", 400);
                    }

                    // Kiểm tra Slug duy nhất (loại trừ khóa học hiện tại)
                    if (await _repo.AnyAsync(x => x.Slug == request.Slug && x.CourseID != request.CourseId.Value, cancellationToken))
                    {
                        await _repo.RollbackTransactionAsync(cancellationToken);
                        return ApiResponse<CourseInfoResponse>.Error("Slug đã tồn tại", 400);
                    }

                    // Cập nhật khóa học
                    course.CourseTitle = request.CourseTitle;
                    // Không cập nhật giá ở đây, giá sẽ được set ở hàm publish
                    course.Summary = request.Summary;
                    course.Description = request.Description;
                    course.Duration = request.Duration;
                    course.CategoryID = request.CategoryID;
                    course.LevelID = request.LevelID;
                    course.LayoutType = request.LayoutType;
                    course.SkillJson = request.SkillJson;
                    course.Hook = request.Hook;
                    course.Slug = request.Slug;
                    course.ImageUrl = hasDirectImageUrl
                        ? request.ImageUrl!
                        : (imageFile!.Url ?? "https://devapi.tinkering.vn/" + imageFile.StoragePath);
                    course.LogUpdBy = _currentUser.GetUserId() ?? "System";
                    course.LogUpdDTime = DateTime.UtcNow;

                    await _repo.UpdateAsync(course, cancellationToken);
                    courseId = course.CourseID;
                }
                else
                {
                    // Tạo khóa học mới
                    // Kiểm tra Slug duy nhất
                    if (await _repo.AnyAsync(x => x.Slug == request.Slug, cancellationToken))
                    {
                        await _repo.RollbackTransactionAsync(cancellationToken);
                        return ApiResponse<CourseInfoResponse>.Error("Slug đã tồn tại", 400);
                    }

                    course = new Mst_Course
                    {
                        CourseTitle = request.CourseTitle,
                        // Không set giá ở đây, giá sẽ được set ở hàm publish
                        StockPrice = 0,
                        SalePrice = 0,
                        Summary = request.Summary,
                        Description = request.Description,
                        Duration = request.Duration,
                        CategoryID = request.CategoryID,
                        LevelID = request.LevelID,
                        LayoutType = request.LayoutType,
                        SkillJson = request.SkillJson,
                        Hook = request.Hook,
                        Slug = request.Slug,
                        ImageUrl = hasDirectImageUrl
                            ? request.ImageUrl!
                            : (imageFile!.Url ?? "https://devapi.tinkering.vn/" + imageFile.StoragePath),
                        Status = Mst_Course.CourseStatus.Draft,
                        CreateBy = _currentUser.GetUserId() ?? "System",
                        CreateDTime = DateTime.UtcNow,
                        FlagActive = true
                    };

                    var createdCourse = await _repo.AddAsync(course, cancellationToken);
                    courseId = createdCourse.CourseID;
                }

                await _repo.CommitTransactionAsync(cancellationToken);

                // Tạo response với thông tin khóa học
                // Reload với navigation để tránh gọi repository thêm
                var courseWithNav = await (await _repo.Query())
                    .Include(x => x.Category)
                    .Include(x => x.Level)
                    .FirstOrDefaultAsync(x => x.CourseID == courseId, cancellationToken);

                // Index course vào Elasticsearch (chạy bất đồng bộ, không chờ kết quả)
                IndexCourseToElasticsearchAsync(courseWithNav!, cancellationToken);

                var response = new CourseInfoResponse
                {
                    CourseId = courseId,
                    CourseTitle = courseWithNav!.CourseTitle,
                    StockPrice = courseWithNav.StockPrice,
                    SalePrice = courseWithNav.SalePrice,
                    Summary = courseWithNav.Summary,
                    Description = courseWithNav.Description,
                    Duration = courseWithNav.Duration,
                    CategoryID = courseWithNav.CategoryID,
                    CategoryName = courseWithNav.Category?.CategoryName ?? string.Empty,
                    LevelID = courseWithNav.LevelID,
                    LevelName = courseWithNav.Level?.LevelName ?? string.Empty,
                    LayoutType = courseWithNav.LayoutType ?? string.Empty,
                    SkillJson = courseWithNav.SkillJson,
                    Hook = courseWithNav.Hook,
                    Slug = courseWithNav.Slug,
                    ImageUrl = courseWithNav.ImageUrl,
                    Status = (CourseStatusDto)courseWithNav.Status,
                    CreateDTime = courseWithNav.CreateDTime,
                    CreateBy = courseWithNav.CreateBy
                };

                return ApiResponse<CourseInfoResponse>.Success(response, request.CourseId.HasValue ? "Cập nhật thông tin khóa học thành công" : "Tạo khóa học thành công");
            }
            catch (Exception ex)
            {
                await _repo.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<CourseInfoResponse>.Error($"Lỗi lưu thông tin khóa học: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<SaveModulesLessonsResponse>> SaveCourseModulesLessonsAsync(SaveCourseModulesLessonsRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _repo.BeginTransactionAsync(cancellationToken);

                var errors = new List<string>();

                // Kiểm tra khóa học có tồn tại và ở trạng thái Draft
                var course = await _repo.GetByIdAsync(request.CourseId, cancellationToken);
                if (course == null)
                {
                    errors.Add("Khóa học không tồn tại");
                }
                else if (course.Status != Mst_Course.CourseStatus.Draft && course.Status != Mst_Course.CourseStatus.Rejected)
                {
                    errors.Add("Chỉ có thể chỉnh sửa khóa học ở trạng thái Draft hoặc Rejected");
                }

                // Kiểm tra dữ liệu modules
                if (request.CourseModules == null || request.CourseModules.Count == 0)
                {
                    errors.Add("Phải có ít nhất 1 module");
                }

                // Kiểm tra dữ liệu lessons
                if (request.Lessons == null || request.Lessons.Count == 0)
                {
                    errors.Add("Phải có ít nhất 1 lesson");
                }

                if (request.CourseModules != null && request.Lessons != null)
                {
                var courseModules = request.CourseModules;
                var lessons = request.Lessons;

                // Kiểm tra các ID tạm thời là duy nhất và không rỗng
                var tempModuleIds = courseModules.Select(m => m.TempModuleId).ToList();
                if (tempModuleIds.Any(string.IsNullOrWhiteSpace))
                {
                        errors.Add("Tất cả module phải có TempModuleId");
                }
                if (tempModuleIds.Count != tempModuleIds.Distinct().Count())
                {
                        errors.Add("TempModuleId không được trùng lặp");
                }

                var tempLessonIds = lessons.Select(l => l.TempLessonId).ToList();
                if (tempLessonIds.Any(string.IsNullOrWhiteSpace))
                {
                        errors.Add("Tất cả lesson phải có TempLessonId");
                }
                if (tempLessonIds.Count != tempLessonIds.Distinct().Count())
                {
                        errors.Add("TempLessonId không được trùng lặp");
                }

                // Kiểm tra thứ tự trùng lặp trong modules
                var moduleOrderIndices = courseModules.Select(m => m.OrderIdx).ToList();
                if (moduleOrderIndices.Count != moduleOrderIndices.Distinct().Count())
                {
                        errors.Add("Thứ tự module không được trùng lặp");
                }

                foreach (var module in courseModules)
                {
                    if (string.IsNullOrWhiteSpace(module.CourseModuleTitle))
                    {
                            errors.Add("Tên module không được để trống");
                    }
                        if (!string.IsNullOrWhiteSpace(module.CourseModuleTitle) && module.CourseModuleTitle.Length > 200)
                    {
                            errors.Add("Tên module không được vượt quá 200 ký tự");
                    }
                    if (module.OrderIdx < 0)
                    {
                            errors.Add("Thứ tự module không được âm");
                        }
                    }

                // Kiểm tra thứ tự trùng lặp trong lessons trong mỗi module
                var lessonsByModule = lessons.GroupBy(l => l.TempModuleId);
                foreach (var moduleLessons in lessonsByModule)
                {
                    var orderIndices = moduleLessons.Select(l => l.OrderIdx).ToList();
                    if (orderIndices.Count != orderIndices.Distinct().Count())
                    {
                            errors.Add($"Thứ tự lesson trong module {moduleLessons.Key} không được trùng lặp");
                    }
                }

                // Kiểm tra tất cả TempModuleIds trong lessons tham chiếu đến modules tồn tại
                var lessonTempModuleIds = lessons.Select(l => l.TempModuleId).Distinct().ToList();
                foreach (var tempModuleId in lessonTempModuleIds)
                {
                    if (!tempModuleIds.Contains(tempModuleId))
                    {
                            errors.Add($"TempModuleId {tempModuleId} trong lesson không tồn tại");
                    }
                }

                foreach (var lesson in lessons)
                {
                    if (string.IsNullOrWhiteSpace(lesson.LessonTitle))
                    {
                            errors.Add("Tên lesson không được để trống");
                    }
                        if (!string.IsNullOrWhiteSpace(lesson.LessonTitle) && lesson.LessonTitle.Length > 200)
                    {
                            errors.Add("Tên lesson không được vượt quá 200 ký tự");
                    }
                    if (lesson.OrderIdx < 0)
                    {
                            errors.Add("Thứ tự lesson không được âm");
                    }
                    if (string.IsNullOrWhiteSpace(lesson.TempModuleId))
                    {
                            errors.Add("TempModuleId không được để trống");
                        }
                        if (!string.IsNullOrWhiteSpace(lesson.Description) && lesson.Description.Length > 1000)
                        {
                            errors.Add("Mô tả lesson không được vượt quá 1000 ký tự");
                        }
                    }
                }

                // Nếu có lỗi validation, trả về chúng
                if (errors.Count > 0)
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<SaveModulesLessonsResponse>.Error(errors, 400);
                }

                // Upsert modules và lessons (cập nhật khi có Id, thêm mới khi thiếu)
                var existingModules = await _repoCourseModule.FindAsync(x => x.CourseID == request.CourseId, cancellationToken);
                var existingModuleById = existingModules.ToDictionary(m => m.CourseModuleID, m => m);

                var tempModuleIdToRealId = new Dictionary<string, long>();
                var moduleResponses = new List<ModuleResponseItem>();
                var keepModuleIds = new HashSet<long>();

                foreach (var moduleRequest in request.CourseModules!)
                {
                    Mst_CourseModule targetModule;
                    if (moduleRequest.CourseModuleId.HasValue && existingModuleById.TryGetValue(moduleRequest.CourseModuleId.Value, out var existingModule))
                    {
                        existingModule.OrderIdx = moduleRequest.OrderIdx;
                        existingModule.CourseModuleTitle = moduleRequest.CourseModuleTitle;
                        existingModule.LogUpdBy = _currentUser.GetUserId() ?? "System";
                        existingModule.LogUpdDTime = DateTime.UtcNow;
                        targetModule = await _repoCourseModule.UpdateAsync(existingModule, cancellationToken);
                    }
                    else
                    {
                        var newModule = new Mst_CourseModule
                        {
                            CourseID = request.CourseId,
                            OrderIdx = moduleRequest.OrderIdx,
                            CourseModuleTitle = moduleRequest.CourseModuleTitle,
                            CreateBy = _currentUser.GetUserId() ?? "System",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        targetModule = await _repoCourseModule.AddAsync(newModule, cancellationToken);
                    }

                    keepModuleIds.Add(targetModule.CourseModuleID);
                    tempModuleIdToRealId[moduleRequest.TempModuleId] = targetModule.CourseModuleID;
                    moduleResponses.Add(new ModuleResponseItem
                    {
                        CourseModuleId = targetModule.CourseModuleID,
                        OrderIdx = targetModule.OrderIdx,
                        CourseModuleTitle = targetModule.CourseModuleTitle
                    });
                }

                // Xóa các modules không có trong request
                foreach (var module in existingModules)
                {
                    if (!keepModuleIds.Contains(module.CourseModuleID))
                    {
                        var moduleLessons = await _repoLesson.FindAsync(x => x.ModuleID == module.CourseModuleID, cancellationToken);
                        foreach (var lesson in moduleLessons)
                        {
                            await _repoLesson.RemoveAsync(lesson, cancellationToken);
                        }
                        await _repoCourseModule.RemoveAsync(module, cancellationToken);
                    }
                }

                // Upsert Lessons
                var moduleIds = keepModuleIds.ToList();
                var existingLessons = await _repoLesson.FindAsync(x => moduleIds.Contains(x.ModuleID), cancellationToken);
                var existingLessonById = existingLessons.ToDictionary(l => l.LessonID, l => l);

                var tempLessonIdToRealId = new Dictionary<string, long>();
                var lessonResponses = new List<LessonResponseItem>();
                var keepLessonIds = new HashSet<long>();

                foreach (var lessonRequest in request.Lessons!)
                {
                    var realModuleId = tempModuleIdToRealId[lessonRequest.TempModuleId];
                    Mst_Lesson targetLesson;
                    if (lessonRequest.LessonId.HasValue && existingLessonById.TryGetValue(lessonRequest.LessonId.Value, out var existingLesson))
                    {
                        existingLesson.ModuleID = realModuleId;
                        existingLesson.OrderIdx = lessonRequest.OrderIdx;
                        existingLesson.Description = lessonRequest.Description;
                        existingLesson.LayoutType = lessonRequest.LayoutType;
                        existingLesson.LessonTitle = lessonRequest.LessonTitle;
                        existingLesson.LogUpdBy = _currentUser.GetUserId() ?? "System";
                        existingLesson.LogUpdDTime = DateTime.UtcNow;
                        targetLesson = await _repoLesson.UpdateAsync(existingLesson, cancellationToken);
                    }
                    else
                    {
                        var newLesson = new Mst_Lesson
                        {
                            ModuleID = realModuleId,
                            OrderIdx = lessonRequest.OrderIdx,
                            Description = lessonRequest.Description,
                            LayoutType = lessonRequest.LayoutType,
                            LessonTitle = lessonRequest.LessonTitle,
                            CreateBy = _currentUser.GetUserId() ?? "System",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        targetLesson = await _repoLesson.AddAsync(newLesson, cancellationToken);
                    }

                    keepLessonIds.Add(targetLesson.LessonID);
                    tempLessonIdToRealId[lessonRequest.TempLessonId] = targetLesson.LessonID;
                    lessonResponses.Add(new LessonResponseItem
                    {
                        LessonId = targetLesson.LessonID,
                        ModuleId = targetLesson.ModuleID,
                        OrderIdx = targetLesson.OrderIdx,
                        LessonTitle = targetLesson.LessonTitle,
                        LayoutType = targetLesson.LayoutType
                    });
                }

                // Xóa các lessons không có trong request
                foreach (var lesson in existingLessons)
                {
                    if (!keepLessonIds.Contains(lesson.LessonID))
                    {
                        await _repoLesson.RemoveAsync(lesson, cancellationToken);
                    }
                }

                await _repo.CommitTransactionAsync(cancellationToken);
                var response = new SaveModulesLessonsResponse
                {
                    CourseId = request.CourseId,
                    Modules = moduleResponses,
                    Lessons = lessonResponses
                };
                return ApiResponse<SaveModulesLessonsResponse>.Success(response, "Lưu module và lesson thành công");
            }
            catch (Exception ex)
            {
                await _repo.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<SaveModulesLessonsResponse>.Error($"Lỗi lưu module và lesson: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<SaveLessonPartsResponse>> SaveLessonPartsAsync(SaveLessonPartsRequest request, CancellationToken cancellationToken = default)
        {
            var errors = new List<string>();

            // Kiểm tra khóa học có tồn tại và ở trạng thái Draft
            var course = await _repo.GetByIdAsync(request.CourseId, cancellationToken);
            if (course == null)
            {
                errors.Add("Khóa học không tồn tại");
            }
            else if (course.Status != Mst_Course.CourseStatus.Draft && course.Status != Mst_Course.CourseStatus.Rejected)
            {
                errors.Add("Chỉ có thể chỉnh sửa khóa học ở trạng thái Draft hoặc Rejected");
            }

            // Lấy tất cả lessons của khóa học này để kiểm tra LessonIds
            var courseModules = await _repoCourseModule.FindAsync(x => x.CourseID == request.CourseId, cancellationToken);
            var courseModuleIds = courseModules.Select(m => m.CourseModuleID).ToList();
            var courseLessons = await _repoLesson.FindAsync(x => courseModuleIds.Contains(x.ModuleID), cancellationToken);
            var validLessonIds = courseLessons.Select(l => l.LessonID).ToHashSet();

            // Kiểm tra lesson part videos
            foreach (var videoRequest in request.LessonPartVideos)
            {
                if (videoRequest.LessonId <= 0)
                {
                    errors.Add("LessonId không hợp lệ");
                }
                else if (!validLessonIds.Contains(videoRequest.LessonId))
                {
                    errors.Add($"LessonId {videoRequest.LessonId} trong video không tồn tại");
                }
                if (videoRequest.VideoId <= 0)
                {
                    errors.Add("Video ID không hợp lệ");
                }
                if (string.IsNullOrWhiteSpace(videoRequest.Title))
                {
                    errors.Add("Tiêu đề phần học không được để trống (video)");
                }
            }

            // Kiểm tra lesson part theories
            foreach (var theoryRequest in request.LessonPartTheories)
            {
                if (theoryRequest.LessonId <= 0)
                {
                    errors.Add("LessonId không hợp lệ");
                }
                else if (!validLessonIds.Contains(theoryRequest.LessonId))
                {
                    errors.Add($"LessonId {theoryRequest.LessonId} trong theory không tồn tại");
                }
                if (theoryRequest.FileId <= 0)
                {
                    errors.Add("File ID không hợp lệ");
                }
                if (string.IsNullOrWhiteSpace(theoryRequest.Title))
                {
                    errors.Add("Tiêu đề tài liệu không được để trống");
                }
            }

            // Kiểm tra tất cả VideoIds có tồn tại
            var videoIds = request.LessonPartVideos.Select(v => v.VideoId).Distinct().ToList();
            foreach (var videoId in videoIds)
            {
                var video = await _repoVideo.GetByIdAsync(videoId, cancellationToken);
                if (video == null)
                {
                    errors.Add($"Video với ID {videoId} không tồn tại");
                }
            }

            // Kiểm tra tất cả FileIds có tồn tại
            var fileIds = request.LessonPartTheories.Select(t => t.FileId).Distinct().ToList();
            foreach (var fileId in fileIds)
            {
                var file = await _repoSysFile.GetByIdAsync(fileId, cancellationToken);
                if (file == null)
                {
                    errors.Add($"File với ID {fileId} không tồn tại");
                }
            }

            // Kiểm tra lesson part code groups: LessonPartCodeGroups
            foreach (var codeGroup in request.LessonPartCodeGroups)
            {
                if (string.IsNullOrWhiteSpace(codeGroup.Title))
                {
                    errors.Add("Tiêu đề phần học không được để trống (code group)");
                }
                if (codeGroup.LessonId <= 0)
                {
                    errors.Add("LessonId không hợp lệ trong code group");
                }
                if (codeGroup.Codes == null || !codeGroup.Codes.Any())
                {
                    errors.Add($"Code group '{codeGroup.Title}' phải có ít nhất 1 code");
                }
                else
                {
                    // Kiểm tra LanguageCode không trùng lặp trong cùng group
                    var languageCodes = codeGroup.Codes.Select(c => c.LanguageCode).ToList();
                    if (languageCodes.Count != languageCodes.Distinct().Count())
                    {
                        errors.Add($"Language code trong code group '{codeGroup.Title}' không được trùng lặp");
                    }
                    
                    // Kiểm tra tất cả LanguageCodes có tồn tại
                    foreach (var languageCode in languageCodes.Distinct())
                    {
                        var languageExists = await _repoLanguage.AnyAsync(l => l.LanguageCode == languageCode, cancellationToken);
                        if (!languageExists)
                        {
                            errors.Add($"Language code '{languageCode}' không tồn tại trong hệ thống");
                        }
                    }
                }
                
                // Kiểm tra OrderIdx của các test cases không được trùng lặp
                if (codeGroup.TestCases != null && codeGroup.TestCases.Any())
                {
                    var testCaseOrderIndices = codeGroup.TestCases.Select(t => t.OrderIdx).ToList();
                    if (testCaseOrderIndices.Count != testCaseOrderIndices.Distinct().Count())
                    {
                        errors.Add($"Thứ tự test case trong code group '{codeGroup.Title}' không được trùng lặp");
                    }
                }
            }

            // Kiểm tra lesson part quizzes: LessonPartQuizGroups
            foreach (var quizGroup in request.LessonPartQuizGroups)
            {
                if (string.IsNullOrWhiteSpace(quizGroup.Title))
                {
                    errors.Add("Tiêu đề phần học không được để trống (quiz group)");
                }
                if (quizGroup.LessonId <= 0)
                {
                    errors.Add("LessonId không hợp lệ trong quiz group");
                }
                if (quizGroup.Questions == null || !quizGroup.Questions.Any())
                {
                    errors.Add($"Quiz group '{quizGroup.Title}' phải có ít nhất 1 câu hỏi");
                }
                else
                {
                    // Kiểm tra OrderIdx của các câu hỏi trong quiz group không được trùng lặp
                    var questionOrderIndices = quizGroup.Questions.Select(q => q.OrderIdx).ToList();
                    if (questionOrderIndices.Count != questionOrderIndices.Distinct().Count())
                    {
                        errors.Add($"Thứ tự câu hỏi trong quiz group '{quizGroup.Title}' không được trùng lặp");
                    }
                    
                    foreach (var question in quizGroup.Questions)
                    {
                        if (string.IsNullOrWhiteSpace(question.QuestionText))
                        {
                            errors.Add($"Câu hỏi trong quiz group '{quizGroup.Title}' không được để trống");
                        }
                        if (string.IsNullOrWhiteSpace(question.TempQuizId))
                        {
                            errors.Add($"TempQuizId không được để trống cho câu hỏi trong quiz group '{quizGroup.Title}'");
                        }
                        
                        // Kiểm tra options cho câu hỏi này
                        if (question.Options != null && question.Options.Any())
                        {
                            var orderIndices = question.Options.Select(o => o.OrderIdx).ToList();
                            if (orderIndices.Count != orderIndices.Distinct().Count())
                            {
                                errors.Add($"Thứ tự quiz option trong câu hỏi '{question.TempQuizId}' không được trùng lặp");
                            }
                        }
                    }
                }
            }

            // If there are validation errors, return them
            if (errors.Count > 0)
            {
                return ApiResponse<SaveLessonPartsResponse>.Error(errors, 400);
            }

            // Một transaction cho tất cả các thao tác (xóa + thêm)
            await _repo.BeginTransactionAsync(cancellationToken);
            
            // Khai báo các biến response
            var videoResponses = new List<LessonPartVideoResponse>();
            var theoryResponses = new List<LessonPartTheoryResponse>();
            var codeResponses = new List<LessonPartCodeResponse>();
            var codeTestCaseResponses = new List<LessonPartCodeTestCaseResponse>();
            var quizResponses = new List<LessonPartQuizResponse>();
            var quizOptionResponses = new List<LessonPartQuizOptionResponse>();

            try
            {
                    // Xóa lesson parts của những Lesson được truyền vào trong request
                    // Database sẽ tự động cascade delete tất cả các child entities:
                    // Cor_LessonPart → Cor_LessonPartCode (via FK CASCADE)
                    // Cor_LessonPart → Cor_LessonPartCodeTestCase (via FK CASCADE)
                    // Cor_LessonPart → Cor_LessonPartQuiz → Cor_LessonPartQuizOption (via FK CASCADE)
                    // Cor_LessonPart → Cor_LessonPartVideo (via FK CASCADE)
                    // Cor_LessonPart → Cor_LessonPartTheory (via FK CASCADE)
                    
                    // Lấy tất cả LessonId từ request (chỉ những Lesson được truyền vào)
                    var lessonIdsFromRequest = new HashSet<long>();
                    lessonIdsFromRequest.UnionWith(request.LessonPartVideos.Select(v => v.LessonId));
                    lessonIdsFromRequest.UnionWith(request.LessonPartTheories.Select(t => t.LessonId));
                    lessonIdsFromRequest.UnionWith(request.LessonPartCodeGroups.Select(c => c.LessonId));
                    lessonIdsFromRequest.UnionWith(request.LessonPartQuizGroups.Select(q => q.LessonId));

                    // Chỉ xóa LessonPart của những Lesson được truyền vào
                    if (lessonIdsFromRequest.Any())
                    {
                        var existingLessonParts = await _repoLessonPart.FindAsync(x => lessonIdsFromRequest.Contains(x.LessonId), cancellationToken);

                        if (existingLessonParts.Any())
                        {
                            // TỐI ƯU: Xóa Cor_LessonPart trực tiếp - PostgreSQL sẽ xử lý cascade delete hiệu quả
                            await _repoLessonPart.RemoveRangeAsync(existingLessonParts, cancellationToken);
                            // Lưu thay đổi để đảm bảo deletion được commit trước khi insert dữ liệu mới
                            await _repo.SaveChangesAsync(cancellationToken);
                        }
                    }
                        

                    // Tạo Lesson Part Videos (Thêm tất cả)
                    foreach (var videoRequest in request.LessonPartVideos)
                    {
                        var lessonPart = new Cor_LessonPart
                        {
                            LessonId = videoRequest.LessonId,
                            Title = videoRequest.Title,
                            OrderIdx = videoRequest.OrderIdx,
                            Type = Cor_LessonPart.LessonPartType.Video,
                            Status = Cor_LessonPart.LessonPartStatus.Pending,
                            CreateBy = _currentUser.GetUserId() ?? "System",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        var createdLessonPart = await _repoLessonPart.AddAsync(lessonPart, cancellationToken);

                        var lessonPartVideo = new Cor_LessonPartVideo
                        {
                            LessonPartId = createdLessonPart.LessonPartId,
                            VideoId = videoRequest.VideoId,
                            AllowSeek = videoRequest.AllowSeek,
                            RequireCompleteWatch = videoRequest.RequireCompleteWatch,
                            CreateBy = _currentUser.GetUserId() ?? "System",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        await _repoLessonPartVideo.AddAsync(lessonPartVideo, cancellationToken);

                        videoResponses.Add(new LessonPartVideoResponse
                        {
                            LessonPartId = createdLessonPart.LessonPartId,
                            LessonId = videoRequest.LessonId,
                            VideoId = videoRequest.VideoId,
                            OrderIdx = createdLessonPart.OrderIdx
                        });
                    }

                    // Tạo Lesson Part Theories (Thêm tất cả)
                    foreach (var theoryRequest in request.LessonPartTheories)
                    {
                        var lessonPart = new Cor_LessonPart
                        {
                            LessonId = theoryRequest.LessonId,
                            OrderIdx = theoryRequest.OrderIdx,
                            Title = theoryRequest.Title,
                            Type = Cor_LessonPart.LessonPartType.Theory,
                            Status = Cor_LessonPart.LessonPartStatus.Pending,
                            CreateBy = _currentUser.GetUserId() ?? "System",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        var createdLessonPart = await _repoLessonPart.AddAsync(lessonPart, cancellationToken);

                        var lessonPartTheory = new Cor_LessonPartTheory
                        {
                            LessonPartId = createdLessonPart.LessonPartId,
                            Title = string.Empty, // Title hiện tại được lưu trong Cor_LessonPart
                            FileId = theoryRequest.FileId,
                            CreateBy = _currentUser.GetUserId() ?? "System",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        await _repoLessonPartTheory.AddAsync(lessonPartTheory, cancellationToken);

                        theoryResponses.Add(new LessonPartTheoryResponse
                        {
                            LessonPartId = createdLessonPart.LessonPartId,
                            LessonId = theoryRequest.LessonId,
                            LessonPartTheoryId = lessonPartTheory.LessonPartTheoryId,
                            Title = createdLessonPart.Title,
                            FileId = theoryRequest.FileId,
                            OrderIdx = createdLessonPart.OrderIdx
                        });
                    }

                    // Xử lý lesson part code groups: LessonPartCodeGroups
                    // Mỗi group đại diện cho một LessonPart (Type=Code) với nhiều codes và test cases
                    if (request.LessonPartCodeGroups.Any())
                    {
                        foreach (var codeGroup in request.LessonPartCodeGroups)
                        {
                            // Kiểm tra LessonId
                            if (!validLessonIds.Contains(codeGroup.LessonId))
                            {
                                errors.Add($"LessonId {codeGroup.LessonId} trong code group không tồn tại");
                                continue;
                            }
                            
                            // Tạo LessonPart cho code group này
                            var codeLessonPart = new Cor_LessonPart
                            {
                                LessonId = codeGroup.LessonId,
                                Title = codeGroup.Title,
                                OrderIdx = codeGroup.OrderIdx,
                                Type = Cor_LessonPart.LessonPartType.Code,
                                Status = Cor_LessonPart.LessonPartStatus.Pending,
                                CreateBy = _currentUser.GetUserId() ?? "System",
                                CreateDTime = DateTime.UtcNow,
                                FlagActive = true
                            };
                            
                            var createdLessonPart = await _repoLessonPart.AddAsync(codeLessonPart, cancellationToken);
                            var lessonPartId = createdLessonPart.LessonPartId;
                            
                            // Tạo tất cả codes cho LessonPart này
                            // Tất cả codes trong cùng LessonPart sẽ share cùng LessonPartCodeId
                            var codesToAdd = new List<Cor_LessonPartCode>();
                            
                            // Tạo code đầu tiên để lấy LessonPartCodeId được generate
                            if (codeGroup.Codes.Any())
                            {
                                var firstCodeRequest = codeGroup.Codes[0];
                                var firstCode = new Cor_LessonPartCode
                                {
                                    LessonPartId = lessonPartId,
                                    Description = firstCodeRequest.Description,
                                    LanguageCode = firstCodeRequest.LanguageCode,
                                    StarterCode = firstCodeRequest.StarterCode,
                                    SolutionTemplate = firstCodeRequest.SolutionTemplate,
                                    TimeLimitMs = firstCodeRequest.TimeLimitMs,
                                    MemoryLimitMb = firstCodeRequest.MemoryLimitMb,
                                    CreateBy = _currentUser.GetUserId() ?? "System",
                                    CreateDTime = DateTime.UtcNow,
                                    FlagActive = true
                                };
                                
                                // Tạo code đầu tiên để lấy LessonPartCodeId
                                var createdFirstCode = await _repoLessonPartCode.AddAsync(firstCode, cancellationToken);
                                await _repo.SaveChangesAsync(cancellationToken);
                                
                                var sharedLessonPartCodeId = createdFirstCode.LessonPartCodeId;
                                
                                // Thêm code đầu tiên vào response
                                codeResponses.Add(new LessonPartCodeResponse
                                {
                                    LessonPartId = lessonPartId,
                                    LessonId = codeGroup.LessonId,
                                    LessonPartCodeId = sharedLessonPartCodeId,
                                    LanguageCode = createdFirstCode.LanguageCode,
                                    OrderIdx = codeGroup.OrderIdx
                                });
                                
                                // Tạo các codes còn lại với cùng LessonPartCodeId
                                for (int i = 1; i < codeGroup.Codes.Count; i++)
                                {
                                    var codeRequest = codeGroup.Codes[i];
                                    var code = new Cor_LessonPartCode
                                    {
                                        LessonPartCodeId = sharedLessonPartCodeId, // Share cùng LessonPartCodeId
                                        LessonPartId = lessonPartId,
                                        Description = codeRequest.Description,
                                        LanguageCode = codeRequest.LanguageCode,
                                        StarterCode = codeRequest.StarterCode,
                                        SolutionTemplate = codeRequest.SolutionTemplate,
                                        TimeLimitMs = codeRequest.TimeLimitMs,
                                        MemoryLimitMb = codeRequest.MemoryLimitMb,
                                        CreateBy = _currentUser.GetUserId() ?? "System",
                                        CreateDTime = DateTime.UtcNow,
                                        FlagActive = true
                                    };
                                    codesToAdd.Add(code);
                                }
                                
                                // Thêm các codes còn lại
                                if (codesToAdd.Any())
                                {
                                    await _repoLessonPartCode.AddRangeAsync(codesToAdd, cancellationToken);
                                    
                                    try
                                    {
                                        await _repo.SaveChangesAsync(cancellationToken);
                                    }
                                    catch (DbUpdateException ex)
                                    {
                                        await _repo.RollbackTransactionAsync(cancellationToken);
                                        var innerMessage = ex.InnerException?.Message ?? "";
                                        return ApiResponse<SaveLessonPartsResponse>.Error(
                                            $"Lỗi khi save codes cho LessonPart {lessonPartId}: {ex.Message}. Inner: {innerMessage}",
                                            500);
                                    }
                                    
                                    // Thêm các codes còn lại vào response
                                    foreach (var code in codesToAdd)
                                    {
                                        codeResponses.Add(new LessonPartCodeResponse
                                        {
                                            LessonPartId = lessonPartId,
                                            LessonId = codeGroup.LessonId,
                                            LessonPartCodeId = sharedLessonPartCodeId,
                                            LanguageCode = code.LanguageCode,
                                            OrderIdx = codeGroup.OrderIdx
                                        });
                                    }
                                }
                            }
                            
                            // Tạo tất cả test cases cho LessonPart này
                            var testCasesToAdd = new List<Cor_LessonPartCodeTestCase>();
                            foreach (var testCaseRequest in codeGroup.TestCases)
                            {
                                var testCase = new Cor_LessonPartCodeTestCase
                                {
                                    LessonPartId = lessonPartId,
                                    Input = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(testCaseRequest.Input)),
                                    ExpectedOutput = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(testCaseRequest.ExpectedOutput)),
                                    IsSample = testCaseRequest.IsSample,
                                    OrderIdx = testCaseRequest.OrderIdx,
                                    CreateBy = _currentUser.GetUserId() ?? "System",
                                    CreateDTime = DateTime.UtcNow,
                                    FlagActive = true
                                };
                                testCasesToAdd.Add(testCase);
                            }
                            
                            // Thêm tất cả test cases cùng lúc
                            if (testCasesToAdd.Any())
                            {
                                await _repoLessonPartCodeTestCase.AddRangeAsync(testCasesToAdd, cancellationToken);
                                
                                try
                                {
                                    await _repo.SaveChangesAsync(cancellationToken);
                                }
                                catch (DbUpdateException ex)
                                {
                                    await _repo.RollbackTransactionAsync(cancellationToken);
                                    var innerMessage = ex.InnerException?.Message ?? "";
                                    return ApiResponse<SaveLessonPartsResponse>.Error(
                                        $"Lỗi khi save {testCasesToAdd.Count} test cases cho LessonPart {lessonPartId}: {ex.Message}. Inner: {innerMessage}",
                                        500);
                                }
                                
                                // Query để lấy IDs của test cases vừa tạo
                                var savedTestCases = await _repoLessonPartCodeTestCase.FindAsync(
                                    tc => tc.LessonPartId == lessonPartId,
                                    cancellationToken);
                                
                                // Thêm vào response
                                foreach (var savedTestCase in savedTestCases.OrderBy(tc => tc.OrderIdx))
                                {
                                    codeTestCaseResponses.Add(new LessonPartCodeTestCaseResponse
                                    {
                                        LessonPartCodeTestCaseId = savedTestCase.TestCaseId,
                                        LessonPartId = lessonPartId,
                                        OrderIdx = savedTestCase.OrderIdx
                                    });
                                }
                            }
                        }
                    }

                    // Xử lý lesson part quizzes: LessonPartQuizGroups
                    // Mỗi group đại diện cho một LessonPart (Type=Quiz) với nhiều câu hỏi
                    if (request.LessonPartQuizGroups.Any())
                    {
                        var tempQuizIdToRealId = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                        
                        foreach (var quizGroup in request.LessonPartQuizGroups)
                        {
                            // Kiểm tra LessonId
                            if (!validLessonIds.Contains(quizGroup.LessonId))
                            {
                                errors.Add($"LessonId {quizGroup.LessonId} trong quiz group không tồn tại");
                                continue;
                            }
                            
                            // Tạo LessonPart cho quiz group này
                            var quizLessonPart = new Cor_LessonPart
                            {
                                LessonId = quizGroup.LessonId,
                                Title = quizGroup.Title,
                                OrderIdx = quizGroup.OrderIdx,
                                Type = Cor_LessonPart.LessonPartType.Quiz,
                                Status = Cor_LessonPart.LessonPartStatus.Pending,
                                CreateBy = _currentUser.GetUserId() ?? "System",
                                CreateDTime = DateTime.UtcNow,
                                FlagActive = true
                            };
                            
                            var createdLessonPart = await _repoLessonPart.AddAsync(quizLessonPart, cancellationToken);
                            var lessonPartId = createdLessonPart.LessonPartId;
                            
                            // Tạo tất cả câu hỏi cho LessonPart này
                            var questionsToAdd = new List<Cor_LessonPartQuiz>();
                            foreach (var questionRequest in quizGroup.Questions)
                            {
                                var question = new Cor_LessonPartQuiz
                                {
                                    LessonPartId = lessonPartId,
                                    QuestionText = questionRequest.QuestionText,
                                    Explanation = questionRequest.Explanation,
                                    AllowMultiple = questionRequest.AllowMultiple,
                                    OrderIdx = questionRequest.OrderIdx,
                                    CreateBy = _currentUser.GetUserId() ?? "System",
                                    CreateDTime = DateTime.UtcNow,
                                    FlagActive = true
                                };
                                questionsToAdd.Add(question);
                            }
                            
                            // Thêm tất cả câu hỏi cùng lúc
                            if (questionsToAdd.Any())
                            {
                                // Kiểm tra không có QuestionText trùng lặp trong cùng LessonPart trước khi insert
                                var duplicateCheck = questionsToAdd
                                    .GroupBy(q => new { q.LessonPartId, q.QuestionText })
                                    .Where(g => g.Count() > 1)
                                    .FirstOrDefault();
                                if (duplicateCheck != null)
                                {
                                    await _repo.RollbackTransactionAsync(cancellationToken);
                                    return ApiResponse<SaveLessonPartsResponse>.Error(
                                        $"Có quiz trùng lặp trong cùng LessonPart: LessonPartId={duplicateCheck.Key.LessonPartId}, QuestionText='{duplicateCheck.Key.QuestionText}'", 
                                        400);
                                }
                                
                                // Thêm tất cả câu hỏi vào context
                                await _repoLessonPartQuiz.AddRangeAsync(questionsToAdd, cancellationToken);
                                
                                // Lưu và bắt các exception
                                try
                                {
                                    await _repo.SaveChangesAsync(cancellationToken);
                                }
                                catch (DbUpdateException ex)
                                {
                                    await _repo.RollbackTransactionAsync(cancellationToken);
                                    var innerMessage = ex.InnerException?.Message ?? "";
                                    var questionTexts = string.Join(", ", questionsToAdd.Select(q => $"'{q.QuestionText.Substring(0, Math.Min(30, q.QuestionText.Length))}'"));
                                    return ApiResponse<SaveLessonPartsResponse>.Error(
                                        $"Lỗi khi save {questionsToAdd.Count} questions cho LessonPart {lessonPartId}: {ex.Message}. Inner: {innerMessage}. " +
                                        $"Questions: [{questionTexts}]", 
                                        500);
                                }
                                catch (Exception ex)
                                {
                                    await _repo.RollbackTransactionAsync(cancellationToken);
                                    var questionTexts = string.Join(", ", questionsToAdd.Select(q => $"'{q.QuestionText.Substring(0, Math.Min(30, q.QuestionText.Length))}'"));
                                    return ApiResponse<SaveLessonPartsResponse>.Error(
                                        $"Lỗi không mong đợi khi save questions cho LessonPart {lessonPartId}: {ex.Message}. " +
                                        $"Questions: [{questionTexts}]", 
                                        500);
                                }
                                
                                // Sau SaveChangesAsync, EF Core sẽ populate IDs vào entity objects
                                // Query để lấy IDs - query theo LessonPartId (chỉ lấy questions mới sau khi xóa)
                                var savedQuestions = await _repoLessonPartQuiz.FindAsync(
                                    q => q.LessonPartId == lessonPartId,
                                    cancellationToken);
                                
                                var savedQuestionsOrdered = savedQuestions.OrderBy(q => q.LessonPartQuizId).ToList();
                                
                                // Kiểm tra đã lấy đủ tất cả questions
                                if (savedQuestionsOrdered.Count != questionsToAdd.Count)
                                {
                                    await _repo.RollbackTransactionAsync(cancellationToken);
                                    var insertedTexts = string.Join(", ", questionsToAdd.Select(q => $"'{q.QuestionText.Substring(0, Math.Min(30, q.QuestionText.Length))}'"));
                                    var savedTexts = string.Join(", ", savedQuestionsOrdered.Select(q => $"ID={q.LessonPartQuizId}, Text='{q.QuestionText.Substring(0, Math.Min(30, q.QuestionText.Length))}'"));
                                    return ApiResponse<SaveLessonPartsResponse>.Error(
                                        $"Số lượng questions query được ({savedQuestionsOrdered.Count}) không khớp với số lượng insert ({questionsToAdd.Count}) cho LessonPart {lessonPartId}. " +
                                        $"Tried to insert: [{insertedTexts}]. " +
                                        $"Saved questions: [{savedTexts}]", 
                                        500);
                                }
                                
                                // Match questions theo thứ tự - vì insert theo thứ tự và query trả về theo ID order
                                // Match theo position (đáng tin cậy nhất)
                                for (int i = 0; i < questionsToAdd.Count && i < savedQuestionsOrdered.Count; i++)
                                {
                                    var question = questionsToAdd[i];
                                    var questionRequest = quizGroup.Questions[i];
                                    var savedQuestion = savedQuestionsOrdered[i];
                                    
                                    // Populate ID từ saved question
                                    question.LessonPartQuizId = savedQuestion.LessonPartQuizId;
                                    
                                    // Map TempQuizId sang real ID
                                    if (!string.IsNullOrWhiteSpace(questionRequest.TempQuizId))
                                    {
                                        tempQuizIdToRealId[questionRequest.TempQuizId] = savedQuestion.LessonPartQuizId;
                                    }
                                    
                                    // Thêm vào response
                                    quizResponses.Add(new LessonPartQuizResponse
                                    {
                                        LessonPartId = lessonPartId,
                                        LessonId = quizGroup.LessonId,
                                        LessonPartQuizId = savedQuestion.LessonPartQuizId,
                                        QuestionText = savedQuestion.QuestionText,
                                        AllowMultiple = savedQuestion.AllowMultiple,
                                        OrderIdx = savedQuestion.OrderIdx
                                    });
                                }
                                
                                // Kiểm tra tất cả questions đều có IDs trước khi tiếp tục
                                var questionsWithoutId = questionsToAdd.Where(q => q.LessonPartQuizId <= 0).ToList();
                                if (questionsWithoutId.Any())
                                {
                                    await _repo.RollbackTransactionAsync(cancellationToken);
                                    var failedQuestions = string.Join(", ", questionsWithoutId.Select(q => $"'{q.QuestionText}'"));
                                    return ApiResponse<SaveLessonPartsResponse>.Error(
                                        $"Có {questionsWithoutId.Count} câu hỏi không có ID sau khi save: {failedQuestions}", 
                                        500);
                                }
                                
                                // Tạo options cho mỗi câu hỏi
                                for (int i = 0; i < quizGroup.Questions.Count; i++)
                                {
                                    var questionRequest = quizGroup.Questions[i];
                                    var questionId = questionsToAdd[i].LessonPartQuizId;
                                    
                                    if (questionId > 0 && questionRequest.Options != null && questionRequest.Options.Any())
                                    {
                                        var optionsToAdd = new List<Cor_LessonPartQuizOption>();
                                        foreach (var optionRequest in questionRequest.Options)
                                        {
                                            var option = new Cor_LessonPartQuizOption
                                            {
                                                LessonPartQuizId = questionId,
                                                OptionText = optionRequest.OptionText,
                                                IsCorrect = optionRequest.IsCorrect,
                                                OrderIdx = optionRequest.OrderIdx,
                                                CreateBy = _currentUser.GetUserId() ?? "System",
                                                CreateDTime = DateTime.UtcNow,
                                                FlagActive = true
                                            };
                                            optionsToAdd.Add(option);
                                        }
                                        
                                        if (optionsToAdd.Any())
                                        {
                                            await _repoLessonPartQuizOption.AddRangeAsync(optionsToAdd, cancellationToken);
                                        }
                                    }
                                }
                                
                                // Lưu tất cả options
                                await _repo.SaveChangesAsync(cancellationToken);
                                
                                // Thêm options vào response
                                foreach (var questionRequest in quizGroup.Questions)
                                {
                                    var questionId = tempQuizIdToRealId.ContainsKey(questionRequest.TempQuizId) 
                                        ? tempQuizIdToRealId[questionRequest.TempQuizId] 
                                        : 0;
                                    
                                    if (questionId > 0 && questionRequest.Options != null)
                                    {
                                        var savedOptions = await _repoLessonPartQuizOption.FindAsync(
                                            o => o.LessonPartQuizId == questionId,
                                            cancellationToken);
                                        
                                        foreach (var savedOption in savedOptions.OrderBy(o => o.OrderIdx))
                                        {
                                            quizOptionResponses.Add(new LessonPartQuizOptionResponse
                                            {
                                                LessonPartQuizOptionId = savedOption.OptionId,
                                                LessonPartQuizId = savedOption.LessonPartQuizId,
                                                OrderIdx = savedOption.OrderIdx,
                                                IsCorrect = savedOption.IsCorrect
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // Kiểm tra có lỗi nào từ quá trình xử lý không
                    if (errors.Count > 0)
                    {
                        await _repo.RollbackTransactionAsync(cancellationToken);
                        return ApiResponse<SaveLessonPartsResponse>.Error(errors, 400);
                    }

                    // Commit transaction sau khi tất cả các thao tác (delete + insert) thành công
                    await _repo.CommitTransactionAsync(cancellationToken);

                    var response = new SaveLessonPartsResponse
                    {
                        CourseId = request.CourseId,
                        Videos = videoResponses,
                        Theories = theoryResponses,
                        Codes = codeResponses,
                        CodeTestCases = codeTestCaseResponses,
                        Quizzes = quizResponses,
                        QuizOptions = quizOptionResponses
                    };
                    return ApiResponse<SaveLessonPartsResponse>.Success(response, "Lưu lesson parts thành công");
                }
                catch (Exception ex)
                {
                    // Rollback transaction khi có lỗi
                    try
                    {
                        await _repo.RollbackTransactionAsync(cancellationToken);
                    }
                    catch
                    {
                        // Bỏ qua lỗi rollback nếu transaction đã được commit/rollback
                    }
                    return ApiResponse<SaveLessonPartsResponse>.Error($"Lỗi lưu lesson parts: {ex.Message}", 500);
                }
        }

        public async Task<ApiResponse<bool>> CheckSlugUniqueAsync(string slug, long? excludeCourseId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // Kiểm tra định dạng slug
                if (string.IsNullOrWhiteSpace(slug))
                {
                    return ApiResponse<bool>.Error("Slug không được để trống", 400);
                }

                // Kiểm tra định dạng Slug (chỉ chữ thường, số và dấu gạch ngang)
                if (!System.Text.RegularExpressions.Regex.IsMatch(slug, @"^[a-z0-9-]+$"))
                {
                    return ApiResponse<bool>.Error("Slug chỉ được chứa chữ thường, số và dấu gạch ngang", 400);
                }

                if (slug.Length > 100)
                {
                    return ApiResponse<bool>.Error("Slug không được vượt quá 100 ký tự", 400);
                }

                // Kiểm tra Slug có tồn tại không
                bool slugExists;
                if (excludeCourseId.HasValue)
                {
                    // Khi cập nhật, loại trừ khóa học hiện tại khỏi kiểm tra
                    slugExists = await _repo.AnyAsync(x => x.Slug == slug && x.CourseID != excludeCourseId.Value, cancellationToken);
                }
                else
                {
                    // Khi tạo khóa học mới
                    slugExists = await _repo.AnyAsync(x => x.Slug == slug, cancellationToken);
                }

                if (slugExists)
                {
                    return ApiResponse<bool>.Error("Slug đã tồn tại", 400);
                }

                return ApiResponse<bool>.Success(true, "Slug có thể sử dụng");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error($"Lỗi kiểm tra slug: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<CourseInfoResponse>> GetCourseInfoAsync(long courseId, CancellationToken cancellationToken = default)
        {
            var course = await (await _repo.Query())
                .Include(x => x.Category)
                .Include(x => x.Level)
                .FirstOrDefaultAsync(x => x.CourseID == courseId, cancellationToken);
            if (course == null)
            {
                return ApiResponse<CourseInfoResponse>.Error("Khóa học không tồn tại", 404);
            }
            var currentUserId = _currentUser.GetUserId();
            
            // Nếu là Guest (chưa đăng nhập) thì chỉ xem được các khóa học ở trạng thái Published
            if (string.IsNullOrEmpty(currentUserId))
            {
                if (course.Status != Mst_Course.CourseStatus.Published)
                {
                    return ApiResponse<CourseInfoResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }
            
            // Nếu course ở trạng thái Draft hoặc Pending thì chỉ giáo viên tạo course đó mới xem được (trừ Manager/Moderator)
            var isDraftOrPending = course.Status == Mst_Course.CourseStatus.Draft || course.Status == Mst_Course.CourseStatus.Pending;

            if (isDraftOrPending)
            {
                // Nếu không phải là Manager hay Moderator (cứ không có quyền này là hạn chế), và không phải giáo viên tạo course, thì không cho xem
                // Guest users đã được xử lý ở trên, nên ở đây currentUserId không thể null
                var user = await _userManager.FindByIdAsync(currentUserId!);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    var isManager = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) || roles.Contains("Manager");
                    var isModerator = roles.Contains("Moderator");
                    if (!isManager && !isModerator && course.CreateBy != currentUserId)
                    {
                        return ApiResponse<CourseInfoResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                    }
                }
                else if (course.CreateBy != currentUserId)
                {
                    return ApiResponse<CourseInfoResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }
            var response = new CourseInfoResponse
            {
                CourseId = course.CourseID,
                CourseTitle = course.CourseTitle,
                StockPrice = course.StockPrice,
                SalePrice = course.SalePrice,
                Summary = course.Summary,
                Description = course.Description,
                Duration = course.Duration,
                CategoryID = course.CategoryID,
                CategoryName = course.Category?.CategoryName ?? string.Empty,
                LevelID = course.LevelID,
                LevelName = course.Level?.LevelName ?? string.Empty,
                LayoutType = course.LayoutType ?? string.Empty,
                SkillJson = course.SkillJson,
                Hook = course.Hook,
                Slug = course.Slug,
                ImageUrl = course.ImageUrl,
                Status = (CourseStatusDto)course.Status,
                CreateDTime = course.CreateDTime,
                CreateBy = course.CreateBy
            };
            return ApiResponse<CourseInfoResponse>.Success(response);
        }

        public async Task<ApiResponse<CourseInfoWithEnrollmentResponse>> GetCourseInfoBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return ApiResponse<CourseInfoWithEnrollmentResponse>.Error("Slug không được để trống", 400);
            }

            var course = await (await _repo.Query())
                .Include(x => x.Category)
                .Include(x => x.Level)
                .FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);
            if (course == null)
            {
                return ApiResponse<CourseInfoWithEnrollmentResponse>.Error("Khóa học không tồn tại", 404);
            }
            var userId = _currentUser.GetUserId();
            var user = await _userManager.FindByIdAsync(userId);
            bool isEnrolled = false;
            if (user != null)
            {
                isEnrolled = await _repoCourseEnrollment.AnyAsync(x => x.UserId == userId && x.CourseID == course.CourseID, cancellationToken);
            }

            // Nếu là Guest (chưa đăng nhập) thì chỉ xem được các khóa học ở trạng thái Published
            if (string.IsNullOrEmpty(userId))
            {
                if (course.Status != Mst_Course.CourseStatus.Published)
                {
                    return ApiResponse<CourseInfoWithEnrollmentResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }

            var currentUserId = _currentUser.GetUserId();
            
            // Nếu là Guest (chưa đăng nhập) thì chỉ xem được các khóa học ở trạng thái Published
            if (string.IsNullOrEmpty(currentUserId))
            {
                if (course.Status != Mst_Course.CourseStatus.Published)
                {
                    return ApiResponse<CourseInfoWithEnrollmentResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }
            
            // Nếu course ở trạng thái Draft hoặc Pending thì chỉ giáo viên tạo course đó mới xem được (trừ Manager/Moderator)
            var isDraftOrPending = course.Status == Mst_Course.CourseStatus.Draft || course.Status == Mst_Course.CourseStatus.Pending;

            if (isDraftOrPending)
            {
                // Nếu không phải là Manager hay Moderator (cứ không có quyền này là hạn chế), và không phải giáo viên tạo course, thì không cho xem
                // Guest users đã được xử lý ở trên, nên ở đây currentUserId không thể null
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    var isManager = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) || roles.Contains("Manager");
                    var isModerator = roles.Contains("Moderator");
                    if (!isManager && !isModerator && course.CreateBy != currentUserId)
                    {
                        return ApiResponse<CourseInfoWithEnrollmentResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                    }
                }
                else if (course.CreateBy != currentUserId)
                {
                    return ApiResponse<CourseInfoWithEnrollmentResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }
            
            // Lấy tên người dùng cho các trường By - sử dụng một query duy nhất để tránh DbContext concurrency issues
            var userIds = new HashSet<string>();
            if (!string.IsNullOrEmpty(course.CreateBy)) userIds.Add(course.CreateBy);
            if (!string.IsNullOrEmpty(course.PendingBy)) userIds.Add(course.PendingBy);
            if (!string.IsNullOrEmpty(course.PublishBy)) userIds.Add(course.PublishBy);
            if (!string.IsNullOrEmpty(course.UnpublishBy)) userIds.Add(course.UnpublishBy);
            if (!string.IsNullOrEmpty(course.ApproveBy)) userIds.Add(course.ApproveBy);
            if (!string.IsNullOrEmpty(course.RejectBy)) userIds.Add(course.RejectBy);
            
            var userNameCache = new Dictionary<string, string>();
            if (userIds.Any())
            {
                var users = await _userManager.Users
                    .Where(u => userIds.Contains(u.Id))
                    .Select(u => new { u.Id, u.FirstName, u.LastName, u.UserName })
                    .ToListAsync(cancellationToken);
                
                foreach (var userInfo in users)
                {
                    var fullName = string.Join(" ", new[] { userInfo.FirstName, userInfo.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
                    userNameCache[userInfo.Id] = !string.IsNullOrWhiteSpace(fullName) ? fullName : userInfo.UserName ?? string.Empty;
                }
            }
            
            var ratingsQuery = _repoCourseRating.Query()
                .Where(r => r.CourseID == course.CourseID && r.FlagActive);

            var totalRatings = await ratingsQuery.CountAsync(cancellationToken);
            double averageRating = 0;
            if (totalRatings > 0)
            {
                averageRating = Math.Round(
                    await ratingsQuery.AverageAsync(r => (double)r.Rating, cancellationToken),
                    2);
            }
            var urlImnageInstructor = _userManager.Users.Where(x => x.Id == course.CreateBy).FirstOrDefault();

            var enrollmentCount = _repoCourseEnrollment.Query().Where(x => x.CourseID == course.CourseID && x.FlagActive).Count();


            var response = new CourseInfoWithEnrollmentResponse
            {
                CourseId = course.CourseID,
                CourseTitle = course.CourseTitle,
                StockPrice = course.StockPrice,
                SalePrice = course.SalePrice,
                Summary = course.Summary,
                Description = course.Description,
                Duration = course.Duration,
                CategoryID = course.CategoryID,
                CategoryName = course.Category?.CategoryName ?? string.Empty,
                LevelID = course.LevelID,
                LevelName = course.Level?.LevelName ?? string.Empty,
                LayoutType = course.LayoutType ?? string.Empty,
                SkillJson = course.SkillJson,
                Hook = course.Hook,
                Slug = course.Slug,
                ImageUrl = course.ImageUrl,
                Status = (CourseStatusDto)course.Status,
                CreateDTime = course.CreateDTime,
                CreateBy = course.CreateBy,
                Remark = course.Remark,
                PendingDTime = course.PendingDTime,
                PendingBy = course.PendingBy,
                PublishDTime = course.PublishDTime,
                PublishBy = course.PublishBy,
                UnpublishDTime = course.UnpublishDTime,
                UnpublishBy = course.UnpublishBy,
                ApproveDTime = course.ApproveDTime,
                ApproveBy = course.ApproveBy,
                RejectDTime = course.RejectDTime,
                IsEnrolled = isEnrolled,
                CreateByName = course.CreateBy != null && userNameCache.TryGetValue(course.CreateBy, out var createName) ? createName : string.Empty,
                PendingByName = course.PendingBy != null && userNameCache.TryGetValue(course.PendingBy, out var pendingName) ? pendingName : string.Empty,
                PublishByName = course.PublishBy != null && userNameCache.TryGetValue(course.PublishBy, out var publishName) ? publishName : string.Empty,
                UnpublishByName = course.UnpublishBy != null && userNameCache.TryGetValue(course.UnpublishBy, out var unpublishName) ? unpublishName : string.Empty,
                ApproveByName = course.ApproveBy != null && userNameCache.TryGetValue(course.ApproveBy, out var approveName) ? approveName : string.Empty,
                RejectByName = course.RejectBy != null && userNameCache.TryGetValue(course.RejectBy, out var rejectName) ? rejectName : string.Empty,
                TotalRatings = totalRatings,
                AverageRating = averageRating,
                EnrollmentCount = enrollmentCount,
                AvatarUrl = urlImnageInstructor.AvatarUrl
            };
            return ApiResponse<CourseInfoWithEnrollmentResponse>.Success(response);
        }

        public async Task<ApiResponse<SaveModulesLessonsResponse>> GetModulesLessonsAsync(long courseId, CancellationToken cancellationToken = default)
        {
            var course = await _repo.GetByIdAsync(courseId, cancellationToken);
            if (course == null)
            {
                return ApiResponse<SaveModulesLessonsResponse>.Error("Khóa học không tồn tại", 404);
            }
            var currentUserId = _currentUser.GetUserId();
            // Nếu là Guest (chưa đăng nhập) thì chỉ xem được các khóa học ở trạng thái Published
            if (string.IsNullOrEmpty(currentUserId))
            {
                if (course.Status != Mst_Course.CourseStatus.Published)
                {
                    return ApiResponse<SaveModulesLessonsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }
            
            // Nếu course ở trạng thái Draft hoặc Pending thì chỉ giáo viên tạo course đó mới xem được (trừ Manager/Moderator)
            var isDraftOrPending = course.Status == Mst_Course.CourseStatus.Draft || course.Status == Mst_Course.CourseStatus.Pending;

            if (isDraftOrPending)
            {
                // Nếu không phải là Manager hay Moderator (cứ không có quyền này là hạn chế), và không phải giáo viên tạo course, thì không cho xem
                // Guest users đã được xử lý ở trên, nên ở đây currentUserId không thể null
                var user = await _userManager.FindByIdAsync(currentUserId!);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    var isManager = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) || roles.Contains("Manager");
                    var isModerator = roles.Contains("Moderator");
                    if (!isManager && !isModerator && course.CreateBy != currentUserId)
                    {
                        return ApiResponse<SaveModulesLessonsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                    }
                }
                else if (course.CreateBy != currentUserId)
                {
                    return ApiResponse<SaveModulesLessonsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }

            var modules = await _repoCourseModule.FindAsync(x => x.CourseID == courseId, cancellationToken);
            var moduleIds = modules.Select(m => m.CourseModuleID).ToList();
            var lessons = await _repoLesson.FindAsync(x => moduleIds.Contains(x.ModuleID), cancellationToken);

            var response = new SaveModulesLessonsResponse
            {
                CourseId = courseId,
                Modules = modules.Select(m => new ModuleResponseItem
                {
                    CourseModuleId = m.CourseModuleID,
                    OrderIdx = m.OrderIdx,
                    CourseModuleTitle = m.CourseModuleTitle
                }).OrderBy(m => m.OrderIdx).ToList(),
                Lessons = lessons.Select(l => new LessonResponseItem
                {
                    LessonId = l.LessonID,
                    ModuleId = l.ModuleID,
                    OrderIdx = l.OrderIdx,
                    LessonTitle = l.LessonTitle,
                    LayoutType = l.LayoutType
                }).OrderBy(l => l.ModuleId).ThenBy(l => l.OrderIdx).ToList()
            };

            // Nếu là learner đăng nhập thì tính trạng thái hoàn thành khóa học
            if (!string.IsNullOrEmpty(currentUserId))
            {
                var user = await _userManager.FindByIdAsync(currentUserId);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    var isLearner = roles.Contains("Learner", StringComparer.OrdinalIgnoreCase);
                    
                    if (isLearner)
                    {
                        // Lấy tất cả lesson IDs trong course
                        var lessonIds = lessons.Select(l => l.LessonID).ToList();
                        
                        // Lấy tất cả lesson parts với navigation properties
                        var lessonPartsWithNav = await _repoLessonPart.Query()
                            .Where(x => lessonIds.Contains(x.LessonId))
                            .Include(x => x.Theory)
                            .Include(x => x.Video)
                            .Include(x => x.Quizzes)
                            .Include(x => x.Codes)
                            .ToListAsync(cancellationToken);

                        if (lessonPartsWithNav.Any())
                        {
                            // Lấy các IDs từ navigation properties
                            var theoryIds = lessonPartsWithNav
                                .Where(x => x.Theory != null)
                                .Select(x => x.Theory!.LessonPartTheoryId)
                                .ToList();
                            var videoIds = lessonPartsWithNav
                                .Where(x => x.Video != null)
                                .Select(x => x.Video!.LessonPartVideoId)
                                .ToList();
                            var quizIds = lessonPartsWithNav
                                .Where(x => x.Quizzes != null && x.Quizzes.Any())
                                .SelectMany(x => x.Quizzes!.Select(q => q.LessonPartQuizId))
                                .ToList();
                            var codeIds = lessonPartsWithNav
                                .Where(x => x.Codes != null && x.Codes.Any())
                                .SelectMany(x => x.Codes!.Select(c => c.LessonPartCodeId))
                                .ToList();

                            // Query các completion/progress/result/submission
                            var theoryCompletions = new List<Stu_TheoryCompletion>();
                            var videoProgresses = new List<Stu_VideoProgress>();
                            var quizResults = new List<Stu_QuizResult>();
                            var codeSubmissions = new List<Stu_CodeSubmission>();

                            if (theoryIds.Any())
                            {
                                theoryCompletions = await _repoStuTheoryCompletion.Query()
                                    .Where(x => x.UserId == currentUserId && theoryIds.Contains(x.LessonPartTheoryId))
                                    .ToListAsync(cancellationToken);
                            }

                            if (videoIds.Any())
                            {
                                videoProgresses = await _repoStuVideoProgress.Query()
                                    .Where(x => x.UserId == currentUserId && videoIds.Contains(x.LessonPartVideoId))
                                    .ToListAsync(cancellationToken);
                            }

                            if (quizIds.Any())
                            {
                                quizResults = await _repoStuQuizResult.Query()
                                    .Where(x => x.UserId == currentUserId && quizIds.Contains(x.LessonPartQuizId))
                                    .ToListAsync(cancellationToken);
                            }

                            if (codeIds.Any())
                            {
                                codeSubmissions = await _repoStuCodeSubmission.Query()
                                    .Where(x => x.UserId == currentUserId && codeIds.Contains(x.LessonPartCodeId))
                                    .ToListAsync(cancellationToken);
                            }

                            // Kiểm tra completion status cho từng lesson part và nhóm theo lesson
                            var lessonCompletionMap = new Dictionary<long, bool>();
                            var allCompleted = true;

                            // Nhóm lesson parts theo lessonId
                            var lessonPartsByLesson = lessonPartsWithNav.GroupBy(lp => lp.LessonId).ToList();

                            foreach (var lessonGroup in lessonPartsByLesson)
                            {
                                var lessonId = lessonGroup.Key;
                                var lessonPartsInLesson = lessonGroup.ToList();
                                var lessonCompleted = true;

                                // Kiểm tra completion cho từng lesson part trong lesson
                                foreach (var lessonPart in lessonPartsInLesson)
                                {
                                    bool isPartCompleted = false;

                                    if (lessonPart.Type == Cor_LessonPart.LessonPartType.Theory && lessonPart.Theory != null)
                                    {
                                        var theoryCompletion = theoryCompletions.FirstOrDefault(x => x.LessonPartTheoryId == lessonPart.Theory.LessonPartTheoryId);
                                        isPartCompleted = theoryCompletion != null && theoryCompletion.IsCompleted;
                                    }
                                    else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Video && lessonPart.Video != null)
                                    {
                                        var videoProgress = videoProgresses.FirstOrDefault(x => x.LessonPartVideoId == lessonPart.Video.LessonPartVideoId);
                                        isPartCompleted = videoProgress != null && videoProgress.Completed;
                                    }
                                    else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Quiz && lessonPart.Quizzes != null && lessonPart.Quizzes.Any())
                                    {
                                        // Quiz được coi là completed nếu đạt trên 70%
                                        var allQuizResults = quizResults.Where(x => lessonPart.Quizzes.Select(q => q.LessonPartQuizId).Contains(x.LessonPartQuizId)).ToList();
                                        var totalQuestions = lessonPart.Quizzes.Count();
                                        var correctCount = allQuizResults.Count(x => x.IsCorrect);
                                        var percentage = totalQuestions > 0 ? (double)correctCount / totalQuestions : 0;
                                        isPartCompleted = allQuizResults.Any() && percentage > 0.7;
                                    }
                                    else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Code && lessonPart.Codes != null && lessonPart.Codes.Any())
                                    {
                                        // Code được coi là completed nếu có ít nhất 1 submission thành công cho bất kỳ language nào
                                        var allCodeSubmissions = codeSubmissions.Where(x => lessonPart.Codes.Select(c => c.LessonPartCodeId).Contains(x.LessonPartCodeId)).ToList();
                                        isPartCompleted = allCodeSubmissions.Any(x => x.IsSuccess);
                                    }

                                    if (!isPartCompleted)
                                    {
                                        lessonCompleted = false;
                                        break;
                                    }
                                }

                                lessonCompletionMap[lessonId] = lessonCompleted;
                                if (!lessonCompleted)
                                {
                                    allCompleted = false;
                                }
                            }

                            // Cập nhật IsCompleted cho từng lesson trong response
                            foreach (var lessonItem in response.Lessons)
                            {
                                if (lessonCompletionMap.TryGetValue(lessonItem.LessonId, out var isLessonCompleted))
                                {
                                    lessonItem.IsCompleted = isLessonCompleted;
                                }
                                else
                                {
                                    // Lesson không có lesson parts nào thì coi như chưa hoàn thành
                                    lessonItem.IsCompleted = false;
                                }
                            }

                            // Tính completion cho từng module (module completed khi tất cả lessons trong module đều completed)
                            foreach (var moduleItem in response.Modules)
                            {
                                var lessonsInModule = response.Lessons.Where(l => l.ModuleId == moduleItem.CourseModuleId).ToList();
                                if (lessonsInModule.Any())
                                {
                                    // Module completed khi tất cả lessons trong module đều completed
                                    moduleItem.IsCompleted = lessonsInModule.All(l => l.IsCompleted == true);
                                }
                                else
                                {
                                    // Module không có lesson nào thì coi như chưa hoàn thành
                                    moduleItem.IsCompleted = false;
                                }
                            }

                            response.IsCompleted = allCompleted;
                        }
                        else
                        {
                            // Không có lesson parts nào thì coi như chưa hoàn thành
                            foreach (var lessonItem in response.Lessons)
                            {
                                lessonItem.IsCompleted = false;
                            }
                            
                            // Tất cả modules đều chưa hoàn thành
                            foreach (var moduleItem in response.Modules)
                            {
                                moduleItem.IsCompleted = false;
                            }
                            
                            response.IsCompleted = false;
                        }
                    }
                }
            }

            return ApiResponse<SaveModulesLessonsResponse>.Success(response);
        }

        public async Task<ApiResponse<SaveLessonPartsResponse>> GetLessonPartsAsync(long courseId, CancellationToken cancellationToken = default)
        {
            var course = await _repo.GetByIdAsync(courseId, cancellationToken);
            
            var userId = _currentUser.GetUserId();
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<SaveLessonPartsResponse>.Error("Người dùng không tồn tại", 404);
            }
            var roles = await _userManager.GetRolesAsync(user);
            // Chỉ chủ sở hữu hoặc manager, moderator mới có thể xem được khóa học
            if (!roles.Contains("Manager") && !roles.Contains("Moderator") && course.CreateBy != userId)
            {
                return ApiResponse<SaveLessonPartsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
            }
            if (course == null)
            {
                return ApiResponse<SaveLessonPartsResponse>.Error("Khóa học không tồn tại", 404);
            }

            var currentUserId = _currentUser.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
            {
                if (course.Status != Mst_Course.CourseStatus.Published)
                {
                    return ApiResponse<SaveLessonPartsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }
             // Nếu course ở trạng thái Draft hoặc Pending thì chỉ giáo viên tạo course đó mới xem được (trừ Manager/Moderator)
            var isDraftOrPending = course.Status == Mst_Course.CourseStatus.Draft || course.Status == Mst_Course.CourseStatus.Pending;

            if (isDraftOrPending)
            {
                // Nếu không phải là Manager hay Moderator (cứ không có quyền này là hạn chế), và không phải giáo viên tạo course, thì không cho xem
                // Guest users đã được xử lý ở trên, nên ở đây currentUserId không thể null
                var userCurrent = await _userManager.FindByIdAsync(currentUserId!);
                if (userCurrent != null)
                {
                    var isManager = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) || roles.Contains("Manager");
                    var isModerator = roles.Contains("Moderator");
                    if (!isManager && !isModerator && course.CreateBy != currentUserId)
                    {
                        return ApiResponse<SaveLessonPartsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                    }
                }
                else if (course.CreateBy != currentUserId)
                {
                    return ApiResponse<SaveLessonPartsResponse>.Error("Bạn không có quyền xem khóa học này", 403);
                }
            }

            var modules = await _repoCourseModule.FindAsync(x => x.CourseID == courseId, cancellationToken);
            var moduleIds = modules.Select(m => m.CourseModuleID).ToList();
            var lessons = await _repoLesson.FindAsync(x => moduleIds.Contains(x.ModuleID), cancellationToken);
            var lessonIds = lessons.Select(l => l.LessonID).ToList();

            var lessonParts = await _repoLessonPart.FindAsync(x => lessonIds.Contains(x.LessonId), cancellationToken);
            var partIds = lessonParts.Select(p => p.LessonPartId).ToList();
            var videos = await _repoLessonPartVideo.FindAsync(x => partIds.Contains(x.LessonPartId), cancellationToken);
            var theories = await _repoLessonPartTheory.FindAsync(x => partIds.Contains(x.LessonPartId), cancellationToken);
            var codes = await _repoLessonPartCode.FindAsync(x => partIds.Contains(x.LessonPartId), cancellationToken);
            var testCases = await _repoLessonPartCodeTestCase.FindAsync(x => partIds.Contains(x.LessonPartId), cancellationToken);
            var quizzes = await _repoLessonPartQuiz.FindAsync(x => partIds.Contains(x.LessonPartId), cancellationToken);
            var quizIds = quizzes.Select(q => q.LessonPartQuizId).ToList();
            var options = await _repoLessonPartQuizOption.FindAsync(x => quizIds.Contains(x.LessonPartQuizId), cancellationToken);

            var response = new SaveLessonPartsResponse
            {
                CourseId = courseId,
                Videos = (from v in videos
                          join p in lessonParts on v.LessonPartId equals p.LessonPartId
                          orderby p.LessonId, p.OrderIdx
                          select new LessonPartVideoResponse
                          {
                              LessonPartVideoId = v.LessonPartVideoId,
                              LessonPartId = v.LessonPartId,
                              LessonId = p.LessonId,
                              VideoId = v.VideoId,
                              Title = p.Title,
                              OrderIdx = p.OrderIdx,
                              AllowSeek = v.AllowSeek,
                              RequireCompleteWatch = v.RequireCompleteWatch
                          }).ToList(),
                Theories = (from t in theories
                            join p in lessonParts on t.LessonPartId equals p.LessonPartId
                            orderby p.LessonId, p.OrderIdx
                            select new LessonPartTheoryResponse
                            {
                                LessonPartId = t.LessonPartId,
                                LessonId = p.LessonId,
                                LessonPartTheoryId = t.LessonPartTheoryId,
                                Title = p.Title,
                                FileId = t.FileId,
                                OrderIdx = p.OrderIdx
                            }).ToList(),
                Codes = (from c in codes
                         join p in lessonParts on c.LessonPartId equals p.LessonPartId
                         orderby p.LessonId, p.OrderIdx
                         select new LessonPartCodeResponse
                         {
                             LessonPartId = c.LessonPartId,
                             LessonId = p.LessonId,
                             LessonPartCodeId = c.LessonPartCodeId,
                             LanguageCode = c.LanguageCode,
                             Description = c.Description,
                             StarterCode = c.StarterCode,
                             SolutionTemplate = c.SolutionTemplate,
                             TimeLimitMs = c.TimeLimitMs,
                             MemoryLimitMb = c.MemoryLimitMb,
                             OrderIdx = p.OrderIdx
                         }).ToList(),
                CodeTestCases = testCases.Select(tc => new LessonPartCodeTestCaseResponse
                {
                    LessonPartCodeTestCaseId = tc.TestCaseId,
                    LessonPartId = tc.LessonPartId,
                    Input = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(tc.Input)),
                    ExpectedOutput = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(tc.ExpectedOutput)),
                    IsSample = tc.IsSample,
                    OrderIdx = tc.OrderIdx
                }).ToList(),
                Quizzes = (from q in quizzes
                           join p in lessonParts on q.LessonPartId equals p.LessonPartId
                           orderby p.LessonId, p.OrderIdx, q.OrderIdx
                           select new LessonPartQuizResponse
                           {
                               LessonPartId = q.LessonPartId,
                               LessonId = p.LessonId,
                               LessonPartQuizId = q.LessonPartQuizId,
                               QuestionText = q.QuestionText,
                               Explanation = q.Explanation,
                               AllowMultiple = q.AllowMultiple,
                               OrderIdx = q.OrderIdx
                           }).ToList(),
                QuizOptions = options
                    .OrderBy(o => o.LessonPartQuizId)
                    .ThenBy(o => o.OrderIdx)
                    .Select(o => new LessonPartQuizOptionResponse
                    {
                        LessonPartQuizOptionId = o.OptionId,
                        LessonPartQuizId = o.LessonPartQuizId,
                        OptionText = o.OptionText,
                        IsCorrect = o.IsCorrect,
                        OrderIdx = o.OrderIdx
                    }).ToList()
            };

            return ApiResponse<SaveLessonPartsResponse>.Success(response);
        }

        public async Task<ApiResponse<GetLessonPartsResponse>> GetLessonPartsByLessonAsync(long lessonId, string? languageCode = null, CancellationToken cancellationToken = default)
        {
            var lesson = await _repoLesson.GetByIdAsync(lessonId, cancellationToken);
            if (lesson == null)
            {
                return ApiResponse<GetLessonPartsResponse>.Error("Lesson không tồn tại", 404);
            }

            // Lấy CourseID từ Module của Lesson
            var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
            var courseId = module?.CourseID ?? 0;
            var course = await _repo.GetByIdAsync(courseId, cancellationToken);
            if (course == null)
            {
                return ApiResponse<GetLessonPartsResponse>.Error("Course không tồn tại", 404);
            }
           
            var parts = await _repoLessonPart.Query()
                .Where(x => x.LessonId == lessonId)
                .Include(x => x.Video)
                .Include(x => x.Theory)
                .Include(x => x.Codes)
                .Include(x => x.TestCases)
                .Include(x => x.Quizzes!)
                    .ThenInclude(q => q.Options)
                .OrderBy(x => x.OrderIdx)
                .ToListAsync(cancellationToken);

            // Lấy danh sách ngôn ngữ để mapping LanguageName
            var languages = await _repoLanguage.GetAllAsync(cancellationToken);
            var languageDict = languages.ToDictionary(l => l.LanguageCode, l => l.Name);

            // Videos
            var videoResponses = parts
                .Where(p => p.Video != null && p.Type == Cor_LessonPart.LessonPartType.Video)
                .OrderBy(p => p.OrderIdx)
                .Select(p => new LessonPartVideoItemResponse
                {
                    LessonPartVideoId = p.Video!.LessonPartVideoId,
                    VideoId = p.Video!.VideoId,
                    LessonId = p.LessonId,
                    OrderIdx = p.OrderIdx,
                    Title = p.Title,
                    AllowSeek = p.Video!.AllowSeek,
                    RequireCompleteWatch = p.Video!.RequireCompleteWatch
                }).ToList();

            // Theories
            var theoryResponses = parts
                .Where(p => p.Theory != null && p.Type == Cor_LessonPart.LessonPartType.Theory)
                .OrderBy(p => p.OrderIdx)
                .Select(p => new LessonPartTheoryItemResponse
                {
                    LessonPartTheoryId = p.Theory!.LessonPartTheoryId,
                    FileId = p.Theory!.FileId,
                    LessonId = p.LessonId,
                    OrderIdx = p.OrderIdx,
                    Title = p.Title
                }).ToList();

            // Code Groups
            var codeGroupResponses = parts
                .Where(p => p.Codes != null && p.Codes.Any() && p.Type == Cor_LessonPart.LessonPartType.Code)
                .OrderBy(p => p.OrderIdx)
                .Select(p => new LessonPartCodeGroupResponse
                {
                    LessonPartId = p.LessonPartId,
                    LessonId = p.LessonId,
                    OrderIdx = p.OrderIdx,
                    Title = p.Title,
                    TempLessonPartId = string.Empty, // Frontend có thể tự generate nếu cần
                    Codes = (p.Codes != null 
                        ? p.Codes
                            .Where(c => languageCode == null || c.LanguageCode == languageCode)
                            .OrderBy(c => c.LanguageCode)
                            .Select(c => new LessonPartCodeItemResponse
                            {
                                LessonPartCodeId = c.LessonPartCodeId,
                                Description = c.Description,
                                LanguageCode = c.LanguageCode,
                                LanguageName = languageDict.TryGetValue(c.LanguageCode, out var langName) ? langName : c.LanguageCode,
                                StarterCode = c.StarterCode,
                                SolutionTemplate = c.SolutionTemplate,
                                TimeLimitMs = c.TimeLimitMs,
                                MemoryLimitMb = c.MemoryLimitMb,
                                TempCodeId = string.Empty // Frontend có thể tự generate nếu cần
                            }).ToList()
                        : new List<LessonPartCodeItemResponse>()),
                    TestCases = (p.TestCases != null
                        ? p.TestCases
                            .OrderBy(tc => tc.OrderIdx)
                            .Select(tc => new LessonPartCodeTestCaseItemResponse
                            {
                                LessonPartCodeTestCaseId = tc.TestCaseId,
                                Input = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(tc.Input)),
                                ExpectedOutput = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(tc.ExpectedOutput)),
                                IsSample = tc.IsSample,
                                OrderIdx = tc.OrderIdx
                            }).ToList()
                        : new List<LessonPartCodeTestCaseItemResponse>())
                }).ToList();

            // Quiz Groups
            var quizGroupResponses = parts
                .Where(p => p.Quizzes != null && p.Quizzes.Any() && p.Type == Cor_LessonPart.LessonPartType.Quiz)
                .OrderBy(p => p.OrderIdx)
                .Select(p => new LessonPartQuizGroupResponse
                {
                    LessonPartId = p.LessonPartId,
                    LessonId = p.LessonId,
                    OrderIdx = p.OrderIdx,
                    Title = p.Title,
                    TempLessonPartId = string.Empty, // Frontend có thể tự generate nếu cần
                    Questions = (p.Quizzes != null
                        ? p.Quizzes
                            .OrderBy(q => q.OrderIdx)
                            .Select(q => new LessonPartQuizQuestionItemResponse
                            {
                                LessonPartQuizId = q.LessonPartQuizId,
                                QuestionText = q.QuestionText,
                                Explanation = q.Explanation ?? string.Empty,
                                AllowMultiple = q.AllowMultiple,
                                OrderIdx = q.OrderIdx,
                                TempQuizId = string.Empty, // Frontend có thể tự generate nếu cần
                                Options = (q.Options != null
                                    ? q.Options
                                        .OrderBy(o => o.OrderIdx)
                                        .Select(o => new LessonPartQuizOptionItemResponse
                                        {
                                            LessonPartQuizOptionId = o.OptionId,
                                            TempQuizId = string.Empty, // Frontend có thể tự generate nếu cần
                                            OptionText = o.OptionText,
                                            IsCorrect = o.IsCorrect,
                                            OrderIdx = o.OrderIdx
                                        }).ToList()
                                    : new List<LessonPartQuizOptionItemResponse>())
                            }).ToList()
                        : new List<LessonPartQuizQuestionItemResponse>())
                }).ToList();

            var response = new GetLessonPartsResponse
            {
                CourseId = courseId,
                CourseTitle = course.CourseTitle,
                ModuleId = module.CourseModuleID,
                ModuleTitle = module.CourseModuleTitle,
                LessonId = lessonId,
                LessonTitle = lesson.LessonTitle,
                LessonPartVideos = videoResponses,
                LessonPartTheories = theoryResponses,
                LessonPartCodeGroups = codeGroupResponses,
                LessonPartQuizGroups = quizGroupResponses
            };

            return ApiResponse<GetLessonPartsResponse>.Success(response);
        }

        public async Task<ApiResponse<PagedResult<CourseInfoResponse>>> GetMyCoursesAsync(PagedRequest request, Mst_Course.CourseStatus? status = null, long? categoryId = null, long? levelId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return ApiResponse<PagedResult<CourseInfoResponse>>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                List<Mst_Course> courses;
                int totalCount;

                // Nếu có SearchTerm, sử dụng Elasticsearch
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var searchKeyword = request.SearchTerm.Trim();
                    var (elasticCourseIds, esTotalCount) = await _elasticService.SearchCourseIdsAsync(
                        searchKeyword,
                        request.PageNumber,
                        request.PageSize,
                        cancellationToken);

                    if (elasticCourseIds == null || elasticCourseIds.Count == 0)
                    {
                        return ApiResponse<PagedResult<CourseInfoResponse>>.Success(
                            new PagedResult<CourseInfoResponse>
                            {
                                Data = new List<CourseInfoResponse>(),
                                TotalCount = 0,
                                PageNumber = request.PageNumber,
                                PageSize = request.PageSize
                            },
                            "Không tìm thấy khóa học nào");
                    }

                    // Query từ DB với CourseIds từ Elasticsearch, filter theo userId, status, categoryId, levelId
                    courses = await (await _repo.Query())
                        .Include(c => c.Category)
                        .Include(c => c.Level)
                        .Where(x => elasticCourseIds.Contains(x.CourseID)
                                    && x.CreateBy == userId
                                    && x.FlagActive
                                    && (!status.HasValue || x.Status == status.Value)
                                    && (!categoryId.HasValue || x.CategoryID == categoryId.Value)
                                    && (!levelId.HasValue || x.LevelID == levelId.Value))
                        .ToListAsync(cancellationToken);

                    // Giữ thứ tự từ Elasticsearch (relevance score)
                    var orderMap = elasticCourseIds.Select((id, idx) => new { id, idx }).ToDictionary(x => x.id, x => x.idx);
                    courses = courses.OrderBy(c => orderMap.GetValueOrDefault(c.CourseID, int.MaxValue)).ToList();

                    // Tính totalCount dựa trên filter userId, status, categoryId, levelId
                    totalCount = await (await _repo.Query())
                        .Where(x => elasticCourseIds.Contains(x.CourseID)
                                    && x.CreateBy == userId
                                    && x.FlagActive
                                    && (!status.HasValue || x.Status == status.Value)
                                    && (!categoryId.HasValue || x.CategoryID == categoryId.Value)
                                    && (!levelId.HasValue || x.LevelID == levelId.Value))
                        .CountAsync(cancellationToken);
                }
                else
                {
                    // Không có SearchTerm, sử dụng DB query thông thường
                    var paging = new PagedRequest
                    {
                        PageNumber = request.PageNumber,
                        PageSize = request.PageSize,
                        SearchTerm = request.SearchTerm,
                        SortBy = "createdtime",
                        SortDescending = true
                    };

                    var pagedCourses = await _repo.GetPagedAsync(
                        paging,
                        x => x.CreateBy == userId 
                             && x.FlagActive 
                             && (!status.HasValue || x.Status == status.Value)
                             && (!categoryId.HasValue || x.CategoryID == categoryId.Value)
                             && (!levelId.HasValue || x.LevelID == levelId.Value),
                        cancellationToken);

                    courses = pagedCourses.Data;
                    totalCount = pagedCourses.TotalCount;
                }

                var items = _mapper.Map<List<CourseInfoResponse>>(courses);

                if (items.Any())
                {
                    var courseIds = items.Select(i => i.CourseId).ToList();
                    var enrollmentCounts = await _repoCourseEnrollment.Query()
                        .Where(e => courseIds.Contains(e.CourseID) && e.FlagActive)
                        .GroupBy(e => e.CourseID)
                        .Select(g => new { CourseId = g.Key, Count = g.Count() })
                        .ToListAsync(cancellationToken);

                    var lookup = enrollmentCounts.ToDictionary(x => x.CourseId, x => x.Count);
                    foreach (var item in items)
                    {
                        item.EnrollmentCount = lookup.TryGetValue(item.CourseId, out var count) ? count : 0;
                    }
                }

                var result = new PagedResult<CourseInfoResponse>
                {
                    Data = items,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return ApiResponse<PagedResult<CourseInfoResponse>>.Success(result, "Lấy danh sách khóa học của giáo viên thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<CourseInfoResponse>>.Error($"Lỗi lấy danh sách khóa học: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse> SubmitCourseAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return ApiResponse.Unauthorized("Không xác định được người dùng hiện tại");
                }

                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse.NotFound("Khóa học không tồn tại");
                }

                if (course.CreateBy != userId)
                {
                    return ApiResponse.Forbidden("Chỉ giáo viên tạo khóa học mới được submit");
                }

                if (course.Status != Mst_Course.CourseStatus.Draft && course.Status != Mst_Course.CourseStatus.Rejected)
                {
                    return ApiResponse.BadRequest("Chỉ submit được khi khóa học ở trạng thái Draft hoặc Rejected");
                }

                course.Status = Mst_Course.CourseStatus.Pending;
                course.PendingDTime = DateTime.UtcNow;
                course.PendingBy = userId;
                course.LogUpdBy = userId;
                course.LogUpdDTime = DateTime.UtcNow;
                await _repo.UpdateAsync(course, cancellationToken);
                IndexCourseToElasticsearchAsync(course, cancellationToken);
                return ApiResponse.Success("Submit khóa học thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.InternalServerError($"Lỗi submit khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse> ApproveCourseAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId() ?? "System";
                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse.NotFound("Khóa học không tồn tại");
                }

                if (course.Status != Mst_Course.CourseStatus.Pending)
                {
                    return ApiResponse.BadRequest("Chỉ duyệt Approved khi khóa học đang ở trạng thái Pending");
                }
                course.ApproveDTime = DateTime.UtcNow;
                course.ApproveBy = userId;
                course.Status = Mst_Course.CourseStatus.Approved;
                course.LogUpdBy = userId;
                course.LogUpdDTime = DateTime.UtcNow;
                await _repo.UpdateAsync(course, cancellationToken);
                IndexCourseToElasticsearchAsync(course, cancellationToken);
                return ApiResponse.Success("Duyệt Approved thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.InternalServerError($"Lỗi duyệt Approved: {ex.Message}");
            }
        }

        public async Task<ApiResponse> PublishCourseAsync(long courseId, PublishCourseRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId() ?? "System";
                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse.NotFound("Khóa học không tồn tại");
                }

                if (course.Status != Mst_Course.CourseStatus.Approved && course.Status != Mst_Course.CourseStatus.Unpublished)
                {
                    return ApiResponse.BadRequest("Chỉ publish khi khóa học đang ở trạng thái Approved hoặc Unpublished");
                }

                // Validate giá
                var errors = new List<string>();
                if (request.StockPrice < 0)
                {
                    errors.Add("Giá gốc không được âm");
                }

                if (request.SalePrice < 0)
                {
                    errors.Add("Giá bán không được âm");
                }

                // if (request.SalePrice > request.StockPrice)
                // {
                //     errors.Add("Giá bán không được lớn hơn giá gốc");
                // }

                if (errors.Count > 0)
                {
                    return ApiResponse.BadRequest(string.Join("; ", errors));
                }

                // Set giá và publish
                course.PublishDTime = DateTime.UtcNow;
                course.PublishBy = userId;
                course.StockPrice = request.StockPrice;
                course.SalePrice = request.SalePrice;
                course.Status = Mst_Course.CourseStatus.Published;
                course.LogUpdBy = userId;
                course.LogUpdDTime = DateTime.UtcNow;
                await _repo.UpdateAsync(course, cancellationToken);
                IndexCourseToElasticsearchAsync(course, cancellationToken);
                return ApiResponse.Success("Xuất bản khóa học thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.InternalServerError($"Lỗi publish khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse> UnpublishCourseAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId() ?? "System";
                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse.NotFound("Khóa học không tồn tại");
                }

                if (course.Status != Mst_Course.CourseStatus.Published)
                {
                    return ApiResponse.BadRequest("Chỉ unpublish khi khóa học đang ở trạng thái Published");
                }

                course.UnpublishDTime = DateTime.UtcNow;
                course.UnpublishBy = userId;
                course.Status = Mst_Course.CourseStatus.Unpublished;
                course.LogUpdBy = userId;
                course.LogUpdDTime = DateTime.UtcNow;
                await _repo.UpdateAsync(course, cancellationToken);
                IndexCourseToElasticsearchAsync(course, cancellationToken);
                return ApiResponse.Success("Gỡ xuất bản khóa học thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.InternalServerError($"Lỗi unpublish khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse> RejectCourseAsync(long courseId,string Remark, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId() ?? "System";
                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse.NotFound("Khóa học không tồn tại");
                }
                if (string.IsNullOrWhiteSpace(Remark))
                {
                    return ApiResponse.BadRequest("Lý do từ chối không được để trống");
                }
                if (course.Status != Mst_Course.CourseStatus.Pending && course.Status != Mst_Course.CourseStatus.Approved)
                {
                    return ApiResponse.BadRequest("Chỉ từ chối khi khóa học đang ở trạng thái Pending");
                }
                course.RejectDTime = DateTime.UtcNow;
                course.RejectBy = userId;
                course.Remark = Remark;
                course.Status = Mst_Course.CourseStatus.Rejected    ;
                course.LogUpdBy = userId;
                course.LogUpdDTime = DateTime.UtcNow;
                await _repo.UpdateAsync(course, cancellationToken);
                IndexCourseToElasticsearchAsync(course, cancellationToken);
                return ApiResponse.Success("Từ chối khóa học và chuyển về Reject thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.InternalServerError($"Lỗi từ chối khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse<PagedResult<CourseInfoResponse>>> GetAllNonDraftCoursesAsync(
            PagedRequest request,
            Mst_Course.CourseStatus? status = null,
            long? categoryId = null,
            long? levelId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                List<Mst_Course> courses;
                int totalCount = 0;

                // Nếu có SearchTerm, sử dụng Elasticsearch
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    // Search trong Elasticsearch để lấy list CourseId
                    var searchKeyword = request.SearchTerm.Trim();
                    var (courseIds, esTotalCount) = await _elasticService.SearchCourseIdsAsync(
                        searchKeyword,
                        request.PageNumber,
                        request.PageSize,
                        cancellationToken);

                    if (courseIds == null || courseIds.Count == 0)
                    {
                        return ApiResponse<PagedResult<CourseInfoResponse>>.Success(
                            new PagedResult<CourseInfoResponse>
                            {
                                Data = new List<CourseInfoResponse>(),
                                TotalCount = 0,
                                PageNumber = request.PageNumber,
                                PageSize = request.PageSize
                            },
                            "Không tìm thấy khóa học nào");
                    }

                    // Build predicate filter với CourseIds từ Elasticsearch
                    Expression<Func<Mst_Course, bool>>? predicate = x =>
                        courseIds.Contains(x.CourseID) &&
                        x.Status != Mst_Course.CourseStatus.Draft &&
                        x.FlagActive;

                    // Filter by status
                    if (status.HasValue)
                    {
                        predicate = CombinePredicate(predicate, x => x.Status == status.Value);
                    }

                    // Filter by CategoryID
                    if (categoryId.HasValue && categoryId.Value > 0)
                    {
                        var categoryFilter = categoryId.Value;
                        predicate = CombinePredicate(predicate, x => x.CategoryID == categoryFilter);
                    }

                    // Filter by LevelID
                    if (levelId.HasValue && levelId.Value > 0)
                    {
                        var levelFilter = levelId.Value;
                        predicate = CombinePredicate(predicate, x => x.LevelID == levelFilter);
                    }

                    // Query database với list CourseId
                    var allCourses = await (await _repo.Query())
                        .Include(x => x.Category)
                        .Include(x => x.Level)
                        .Where(predicate)
                        .ToListAsync(cancellationToken);

                    // Sắp xếp lại theo thứ tự từ Elasticsearch (theo relevance score)
                    courses = courseIds
                        .Select(id => allCourses.FirstOrDefault(c => c.CourseID == id))
                        .Where(c => c != null)
                        .Cast<Mst_Course>()
                        .ToList();

                    // totalCount phải tính dựa trên kết quả sau khi filter từ database
                    totalCount = await (await _repo.Query())
                        .Where(predicate)
                        .CountAsync(cancellationToken);
                }
                else
                {
                    // Không có SearchTerm, sử dụng database query như bình thường
                    // Ép buộc sắp xếp mặc định theo thời gian tạo (giảm dần)
                    var paging = new PagedRequest
                    {
                        PageNumber = request.PageNumber,
                        PageSize = request.PageSize,
                        SearchTerm = request.SearchTerm,
                        SortBy = "createdtime",
                        SortDescending = true
                    };

                    Expression<Func<Mst_Course, bool>> predicate = x =>
                        x.Status != Mst_Course.CourseStatus.Draft &&
                        x.FlagActive &&
                        (!status.HasValue || x.Status == status.Value) &&
                        (!categoryId.HasValue || x.CategoryID == categoryId.Value) &&
                        (!levelId.HasValue || x.LevelID == levelId.Value);

                    var pagedCourses = await _repo.GetPagedAsync(
                        paging,
                        predicate,
                        cancellationToken);

                    courses = pagedCourses.Data;
                    totalCount = pagedCourses.TotalCount;
                }

                var finalCourseIds = courses.Select(c => c.CourseID).ToList();
                var ratingLookup = new Dictionary<long, double>();
                if (finalCourseIds.Any())
                {
                    var ratingStats = await _repoCourseRating.Query()
                        .Where(r => finalCourseIds.Contains(r.CourseID) && r.FlagActive)
                        .GroupBy(r => r.CourseID)
                        .Select(g => new
                        {
                            CourseId = g.Key,
                            AverageRating = g.Average(x => x.Rating)
                        })
                        .ToListAsync(cancellationToken);

                    foreach (var stat in ratingStats)
                    {
                        ratingLookup[stat.CourseId] = Math.Round(stat.AverageRating, 2);
                    }
                }

                var items = _mapper.Map<List<CourseInfoResponse>>(courses);
                foreach (var item in items)
                {
                    if (ratingLookup.TryGetValue(item.CourseId, out var avg))
                    {
                        item.AverageRating = avg;
                    }
                    else
                    {
                        item.AverageRating = 0;
                    }
                }

                var result = new PagedResult<CourseInfoResponse>
                {
                    Data = items,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return ApiResponse<PagedResult<CourseInfoResponse>>.Success(result, "Lấy danh sách khóa học (không bao gồm Draft) thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<CourseInfoResponse>>.Error($"Lỗi lấy danh sách khóa học: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse> DeleteCourseAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse.NotFound("Khóa học không tồn tại");
                }
                if (course.Status != Mst_Course.CourseStatus.Draft)
                {
                    return ApiResponse.BadRequest("Chỉ xóa khi khóa học đang ở trạng thái Draft và không có người dùng nào đã đăng ký học");
                }
                // Begin Transaction
                await _repo.BeginTransactionAsync(cancellationToken);
                // Xóa toàn bộ lesson parts hiện có của khóa học này
                var modules = await _repoCourseModule.FindAsync(x => x.CourseID == courseId, cancellationToken);
                var moduleIds = modules.Select(m => m.CourseModuleID).ToList();
                var lessons = await _repoLesson.FindAsync(x => moduleIds.Contains(x.ModuleID), cancellationToken);
                var lessonIds = lessons.Select(l => l.LessonID).ToList();
                var existingLessonParts = await _repoLessonPart.FindAsync(x => lessonIds.Contains(x.LessonId), cancellationToken);
                if (existingLessonParts.Any())
                {
                    await _repoLessonPart.RemoveRangeAsync(existingLessonParts, cancellationToken);
                }
                // Xóa toàn bộ quiz options hiện có của khóa học này
                var existingQuizOptions = await _repoLessonPartQuizOption.FindAsync(x => lessonIds.Contains(x.LessonPartQuizId), cancellationToken);
                if (existingQuizOptions.Any())
                {
                    await _repoLessonPartQuizOption.RemoveRangeAsync(existingQuizOptions, cancellationToken);
                }
                // Xóa toàn bộ quiz groups hiện có của khóa học này
                var existingQuizGroups = await _repoLessonPartQuiz.FindAsync(x => lessonIds.Contains(x.LessonPartId), cancellationToken);
                if (existingQuizGroups.Any())
                {
                    await _repoLessonPartQuiz.RemoveRangeAsync(existingQuizGroups, cancellationToken);
                }
                // Xóa toàn bộ code groups hiện có của khóa học này
                var existingCodeGroups = await _repoLessonPartCode.FindAsync(x => lessonIds.Contains(x.LessonPartId), cancellationToken);
                if (existingCodeGroups.Any())
                {
                    await _repoLessonPartCode.RemoveRangeAsync(existingCodeGroups, cancellationToken);
                }
                // Xóa toàn bộ lessons hiện có của khóa học này
                if (lessons.Any())
                {
                    await _repoLesson.RemoveRangeAsync(lessons, cancellationToken);
                }
                // Xóa toàn bộ modules hiện có của khóa học này
                if (modules.Any())
                {
                    await _repoCourseModule.RemoveRangeAsync(modules, cancellationToken);
                }
                await _repo.DeleteAsync(course, cancellationToken);
                await _repo.CommitTransactionAsync(cancellationToken);
                return ApiResponse.Success("Xóa khóa học thành công");
            }
            catch (Exception ex)
            {
                await _repo.RollbackTransactionAsync(cancellationToken);
                return ApiResponse.InternalServerError($"Lỗi xóa khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>> GetCoursesAsync(GetCoursesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                List<Mst_Course> courses;
                int totalCount = 0;
                var userId = _currentUser.GetUserId();
                var requiresProgressFilter = request.ProgressFilter.HasValue && request.ProgressFilter.Value != LearnerCourseProgressFilter.All;

                // Nếu có SearchTerm, sử dụng Elasticsearch
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    // Search trong Elasticsearch để lấy list CourseId
                    var searchKeyword = request.SearchTerm.Trim();
                    var (courseIds, esTotalCount) = await _elasticService.SearchCourseIdsAsync(
                        searchKeyword,
                        request.PageNumber,
                        request.PageSize,
                        cancellationToken);

                    if (!string.IsNullOrEmpty(userId))
                    {
                        try
                        {
                            await _elasticService.RecordUserBehaviorAsync(new UserBehaviorEventDto
                            {
                                UserId = userId,
                                Action = UserBehaviorAction.SearchCourseKeyword,
                                Keyword = searchKeyword
                            }, cancellationToken);
                        }
                        catch
                        {
                            // Bỏ qua lỗi ghi nhận hành vi để không ảnh hưởng trải nghiệm người dùng
                        }
                    }

                    if (courseIds == null || courseIds.Count == 0)
                    {
                        return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Success(
                            new PagedResult<CourseInfoWithEnrollmentResponse>
                            {
                                Data = new List<CourseInfoWithEnrollmentResponse>(),
                                TotalCount = 0,
                                PageNumber = request.PageNumber,
                                PageSize = request.PageSize
                            },
                            "Không tìm thấy khóa học nào");
                    }

                    // Build predicate filter với CourseIds từ Elasticsearch
                    Expression<Func<Mst_Course, bool>>? predicate = x =>
                        courseIds.Contains(x.CourseID) &&
                        x.Status == Mst_Course.CourseStatus.Published &&
                        x.FlagActive;

                    // Filter by CategoryID
                    if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
                    {
                        var categoryFilter = request.CategoryID.Value;
                        predicate = CombinePredicate(predicate, x => x.CategoryID == categoryFilter);
                    }

                    // Filter by LevelID
                    if (request.LevelID.HasValue && request.LevelID.Value > 0)
                    {
                        var levelFilter = request.LevelID.Value;
                        predicate = CombinePredicate(predicate, x => x.LevelID == levelFilter);
                    }

                    // Query database với list CourseId
                    var allCourses = await (await _repo.Query())
                        .Include(x => x.Category)
                        .Include(x => x.Level)
                        .Where(predicate)
                        .ToListAsync(cancellationToken);

                    // Sắp xếp lại theo thứ tự từ Elasticsearch (theo relevance score)
                    courses = courseIds
                        .Select(id => allCourses.FirstOrDefault(c => c.CourseID == id))
                        .Where(c => c != null)
                        .Cast<Mst_Course>()
                        .ToList();

                    totalCount = (int)esTotalCount;
                }
                else
                {
                    // Không có SearchTerm, sử dụng database query như bình thường
                    // Ép buộc sắp xếp mặc định theo thời gian tạo (giảm dần)
                    var paging = new PagedRequest
                    {
                        PageNumber = request.PageNumber,
                        PageSize = request.PageSize,
                        SearchTerm = request.SearchTerm,
                        SortBy = "createdtime",
                        SortDescending = true
                    };

                    // Build predicate filter - chỉ lấy khóa học Published
                    Expression<Func<Mst_Course, bool>>? predicate = x =>
                        x.Status == Mst_Course.CourseStatus.Published &&
                        x.FlagActive;

                    // Filter by CategoryID
                    if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
                    {
                        var categoryFilter = request.CategoryID.Value;
                        predicate = CombinePredicate(predicate, x => x.CategoryID == categoryFilter);
                    }

                    // Filter by LevelID
                    if (request.LevelID.HasValue && request.LevelID.Value > 0)
                    {
                        var levelFilter = request.LevelID.Value;
                        predicate = CombinePredicate(predicate, x => x.LevelID == levelFilter);
                    }

                    // Get courses with pagination
                    var pagedCourses = await _repo.GetPagedAsync(paging, predicate, cancellationToken);
                    courses = pagedCourses.Data;
                    totalCount = pagedCourses.TotalCount;
                }

                if (requiresProgressFilter && string.IsNullOrWhiteSpace(userId))
                {
                    return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Unauthorized("Bạn cần đăng nhập để lọc theo trạng thái học tập");
                }

                var result = await BuildCoursesWithEnrollmentResponseAsync(courses, totalCount, request, userId, requiresProgressFilter, cancellationToken);

                return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Success(result, "Lấy danh sách khóa học thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Error($"Lỗi lấy danh sách khóa học: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>> GetHotCoursesAsync(GetCoursesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                
                // Ghi nhận hành vi search nếu không phải guest và có filter
                if (!string.IsNullOrEmpty(userId) && 
                    (!string.IsNullOrWhiteSpace(request.SearchTerm) || 
                     request.CategoryID.HasValue || 
                     request.LevelID.HasValue))
                {
                    try
                    {
                        await _elasticService.RecordUserBehaviorAsync(new UserBehaviorEventDto
                        {
                            UserId = userId,
                            Action = UserBehaviorAction.SearchCourseKeyword,
                            Keyword = request.SearchTerm,
                            CategoryId = request.CategoryID,
                            LevelId = request.LevelID
                        }, cancellationToken);
                    }
                    catch
                    {
                        // Bỏ qua lỗi ghi nhận hành vi để không ảnh hưởng trải nghiệm người dùng
                    }
                }

                // Chỉ lấy courses Published và FlagActive
                var allCourses = await (await _repo.Query())
                    .Include(x => x.Category)
                    .Include(x => x.Level)
                    .Where(x => x.Status == Mst_Course.CourseStatus.Published && x.FlagActive)
                    .ToListAsync(cancellationToken);

                // Filter by CategoryID
                if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
                {
                    allCourses = allCourses.Where(x => x.CategoryID == request.CategoryID.Value).ToList();
                }

                // Filter by LevelID
                if (request.LevelID.HasValue && request.LevelID.Value > 0)
                {
                    allCourses = allCourses.Where(x => x.LevelID == request.LevelID.Value).ToList();
                }

                // Tính ngày 30 ngày trước
                var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

                // Lấy tất cả enrollments trong 30 ngày gần nhất
                var recentEnrollments = await _repoCourseEnrollment.Query()
                    .Where(x => x.CreateDTime >= thirtyDaysAgo && x.FlagActive)
                    .GroupBy(x => x.CourseID)
                    .Select(g => new { CourseID = g.Key, Count = g.Count() })
                    .ToListAsync(cancellationToken);

                var enrollmentCountMap = recentEnrollments.ToDictionary(x => x.CourseID, x => x.Count);

                // Lấy tất cả ratings trong 30 ngày gần nhất và tính trung bình
                var recentRatings = await _repoCourseRating.Query()
                    .Where(x => x.RatingDate >= thirtyDaysAgo && x.FlagActive)
                    .GroupBy(x => x.CourseID)
                    .Select(g => new { CourseID = g.Key, AverageRating = g.Average(x => (double)x.Rating) })
                    .ToListAsync(cancellationToken);

                var averageRatingMap = recentRatings.ToDictionary(x => x.CourseID, x => x.AverageRating);

                // Tính điểm hot cho từng course
                var coursesWithHotScore = allCourses.Select(course =>
                {
                    var enrollmentCount = enrollmentCountMap.TryGetValue(course.CourseID, out var count) ? count : 0;
                    var averageRating = averageRatingMap.TryGetValue(course.CourseID, out var rating) ? rating : 0.0;

                    // Điểm hot = (Số enrollment * 0.5) + (Trung bình rating * 0.5)
                    var hotScore = (enrollmentCount * 0.5) + (averageRating * 0.5);

                    return new
                    {
                        Course = course,
                        HotScore = hotScore
                    };
                })
                .OrderByDescending(x => x.HotScore)
                .ToList();

                // Phân trang
                var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
                var pageSize = request.PageSize > 0 ? request.PageSize : 10;
                var skip = (pageNumber - 1) * pageSize;
                var totalCount = coursesWithHotScore.Count;
                var pagedCourses = coursesWithHotScore.Skip(skip).Take(pageSize).Select(x => x.Course).ToList();

                // Build response (sử dụng userId thực tế để hiển thị enrollment status nếu có)
                var result = await BuildCoursesWithEnrollmentResponseAsync(pagedCourses, totalCount, request, userId, false, cancellationToken);

                return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Success(result, "Lấy danh sách khóa học hot thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Error($"Lỗi lấy danh sách khóa học hot: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>> GetCoursesByBehaviorAsync(GetCoursesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return await GetCoursesAsync(request, cancellationToken);
                }

                var requiresProgressFilter = request.ProgressFilter.HasValue && request.ProgressFilter.Value != LearnerCourseProgressFilter.All;

                var behaviorResult = await _elasticService.SearchCoursesByBehaviorAsync(userId, request, cancellationToken);
                if (behaviorResult == null || behaviorResult.Data == null || behaviorResult.Data.Count == 0)
                {
                    return await GetCoursesAsync(request, cancellationToken);
                }

                var totalCount = behaviorResult.TotalCount > 0 ? behaviorResult.TotalCount : behaviorResult.Data.Count;

                var result = await BuildCoursesWithEnrollmentResponseAsync(
                    behaviorResult.Data,
                    totalCount,
                    request,
                    userId,
                    requiresProgressFilter,
                    cancellationToken);

                return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Success(result, "Lấy danh sách khóa học theo hành vi thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.Error($"Lỗi lấy danh sách khóa học theo hành vi: {ex.Message}", 500);
            }
        }

        private async Task<PagedResult<CourseInfoWithEnrollmentResponse>> BuildCoursesWithEnrollmentResponseAsync(
            List<Mst_Course> courses,
            int totalCount,
            GetCoursesRequest request,
            string? userId,
            bool requiresProgressFilter,
            CancellationToken cancellationToken)
        {
            HashSet<long> enrolledCourseIds = new();

            if (!string.IsNullOrEmpty(userId))
            {
                var enrollments = await _repoCourseEnrollment.FindAsync(
                    x => x.UserId == userId && x.FlagActive,
                    cancellationToken);
                enrolledCourseIds = enrollments.Select(e => e.CourseID).ToHashSet();
            }

            Dictionary<long, double> completionMap = new();
            if (requiresProgressFilter && !string.IsNullOrWhiteSpace(userId))
            {
                var targetCourseIds = courses
                    .Select(c => c.CourseID)
                    .Where(id => enrolledCourseIds.Contains(id))
                    .Distinct()
                    .ToList();

                if (targetCourseIds.Any())
                {
                    completionMap = await CalculateCourseCompletionPercentagesAsync(userId, targetCourseIds, cancellationToken);
                }
            }

            var userIds = new HashSet<string>();
            foreach (var course in courses)
            {
                if (!string.IsNullOrEmpty(course.CreateBy)) userIds.Add(course.CreateBy);
                if (!string.IsNullOrEmpty(course.PendingBy)) userIds.Add(course.PendingBy);
                if (!string.IsNullOrEmpty(course.PublishBy)) userIds.Add(course.PublishBy);
                if (!string.IsNullOrEmpty(course.UnpublishBy)) userIds.Add(course.UnpublishBy);
                if (!string.IsNullOrEmpty(course.ApproveBy)) userIds.Add(course.ApproveBy);
                if (!string.IsNullOrEmpty(course.RejectBy)) userIds.Add(course.RejectBy);
            }

            var userNameCache = new Dictionary<string, string>();
            if (userIds.Any())
            {
                var users = await _userManager.Users
                    .Where(u => userIds.Contains(u.Id))
                    .Select(u => new { u.Id, u.FirstName, u.LastName, u.UserName })
                    .ToListAsync(cancellationToken);

                foreach (var user in users)
                {
                    var fullName = string.Join(" ", new[] { user.FirstName, user.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
                    userNameCache[user.Id] = !string.IsNullOrWhiteSpace(fullName) ? fullName : user.UserName ?? string.Empty;
                }
            }

            var courseIds = courses.Select(c => c.CourseID).ToList();

            var ratingLookup = new Dictionary<long, (double Average, int Count)>();
            if (courseIds.Any())
            {
                var ratingStats = await _repoCourseRating.Query()
                    .Where(r => courseIds.Contains(r.CourseID) && r.FlagActive)
                    .GroupBy(r => r.CourseID)
                    .Select(g => new
                    {
                        CourseId = g.Key,
                        AverageRating = g.Average(x => x.Rating),
                        TotalRatings = g.Count()
                    })
                    .ToListAsync(cancellationToken);

                foreach (var stat in ratingStats)
                {
                    ratingLookup[stat.CourseId] = (stat.AverageRating, stat.TotalRatings);
                }
            }

            var items = new List<CourseInfoWithEnrollmentResponse>();
            foreach (var course in courses)
            {
                var isEnrolled = !string.IsNullOrEmpty(userId) && enrolledCourseIds.Contains(course.CourseID);

                if (request.IsEnrolled.HasValue && request.IsEnrolled.Value != isEnrolled)
                {
                    continue;
                }

                if (requiresProgressFilter)
                {
                    if (!isEnrolled)
                    {
                        continue;
                    }

                    var completionPercentage = completionMap.TryGetValue(course.CourseID, out var percent)
                        ? percent
                        : 0;
                    var isCompletedCourse = completionPercentage >= CompletionThreshold;

                    if ((request.ProgressFilter == LearnerCourseProgressFilter.Completed && !isCompletedCourse) ||
                        (request.ProgressFilter == LearnerCourseProgressFilter.Studying && isCompletedCourse))
                    {
                        continue;
                    }
                }

                var courseResponse = _mapper.Map<CourseInfoResponse>(course);
                var courseWithEnrollment = new CourseInfoWithEnrollmentResponse
                {
                    CourseId = courseResponse.CourseId,
                    CourseTitle = courseResponse.CourseTitle,
                    StockPrice = courseResponse.StockPrice,
                    SalePrice = courseResponse.SalePrice,
                    Summary = courseResponse.Summary,
                    Description = courseResponse.Description,
                    Duration = courseResponse.Duration,
                    CategoryID = courseResponse.CategoryID,
                    CategoryName = courseResponse.CategoryName,
                    LevelID = courseResponse.LevelID,
                    LevelName = courseResponse.LevelName,
                    LayoutType = courseResponse.LayoutType,
                    SkillJson = courseResponse.SkillJson,
                    Hook = courseResponse.Hook,
                    Slug = courseResponse.Slug,
                    ImageUrl = courseResponse.ImageUrl,
                    Status = courseResponse.Status,
                    CreateDTime = courseResponse.CreateDTime,
                    CreateBy = courseResponse.CreateBy,
                    Remark = courseResponse.Remark,
                    PendingDTime = courseResponse.PendingDTime,
                    PendingBy = courseResponse.PendingBy,
                    PublishDTime = courseResponse.PublishDTime,
                    PublishBy = courseResponse.PublishBy,
                    UnpublishDTime = courseResponse.UnpublishDTime,
                    UnpublishBy = courseResponse.UnpublishBy,
                    ApproveDTime = courseResponse.ApproveDTime,
                    ApproveBy = courseResponse.ApproveBy,
                    RejectDTime = courseResponse.RejectDTime,
                    IsEnrolled = isEnrolled,
                    CreateByName = course.CreateBy != null && userNameCache.TryGetValue(course.CreateBy, out var createName) ? createName : string.Empty,
                    PendingByName = course.PendingBy != null && userNameCache.TryGetValue(course.PendingBy, out var pendingName) ? pendingName : string.Empty,
                    PublishByName = course.PublishBy != null && userNameCache.TryGetValue(course.PublishBy, out var publishName) ? publishName : string.Empty,
                    UnpublishByName = course.UnpublishBy != null && userNameCache.TryGetValue(course.UnpublishBy, out var unpublishName) ? unpublishName : string.Empty,
                    ApproveByName = course.ApproveBy != null && userNameCache.TryGetValue(course.ApproveBy, out var approveName) ? approveName : string.Empty,
                    RejectByName = course.RejectBy != null && userNameCache.TryGetValue(course.RejectBy, out var rejectName) ? rejectName : string.Empty
                };

                if (ratingLookup.TryGetValue(course.CourseID, out var ratingInfo))
                {
                    courseWithEnrollment.AverageRating = Math.Round(ratingInfo.Average, 2);
                    courseWithEnrollment.TotalRatings = ratingInfo.Count;
                }
                else
                {
                    courseWithEnrollment.AverageRating = 0;
                    courseWithEnrollment.TotalRatings = 0;
                }

                items.Add(courseWithEnrollment);
            }

            var filteredByEnrollment = request.IsEnrolled.HasValue || requiresProgressFilter;
            return new PagedResult<CourseInfoWithEnrollmentResponse>
            {
                Data = items,
                TotalCount = filteredByEnrollment ? items.Count : totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        /// <summary>
        /// Lấy tên người dùng từ user ID. Trả về FirstName + LastName hoặc UserName nếu không có tên đầy đủ.
        /// </summary>
        private async Task<string> GetUserNameAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                return string.Empty;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return string.Empty;

            var fullName = string.Join(" ", new[] { user.FirstName, user.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
            return !string.IsNullOrWhiteSpace(fullName) ? fullName : user.UserName ?? string.Empty;
        }

        private Expression<Func<Mst_Course, bool>> CombinePredicate(
            Expression<Func<Mst_Course, bool>>? existing,
            Expression<Func<Mst_Course, bool>> additional)
        {
            if (existing == null)
                return additional;

            var parameter = Expression.Parameter(typeof(Mst_Course), "x");
            var body = Expression.AndAlso(
                Expression.Invoke(existing, parameter),
                Expression.Invoke(additional, parameter)
            );
            return Expression.Lambda<Func<Mst_Course, bool>>(body, parameter);
        }

        private async Task<Dictionary<long, double>> CalculateCourseCompletionPercentagesAsync(
            string userId,
            List<long> courseIds,
            CancellationToken cancellationToken)
        {
            var result = new Dictionary<long, double>();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return result;
            }

            var distinctCourseIds = courseIds.Distinct().ToList();
            if (!distinctCourseIds.Any())
            {
                return result;
            }

            void EnsureEntry(long courseId)
            {
                if (!result.ContainsKey(courseId))
                {
                    result[courseId] = 0;
                }
            }

            var modules = await _repoCourseModule.FindAsync(
                m => distinctCourseIds.Contains(m.CourseID) && m.FlagActive,
                cancellationToken);
            if (!modules.Any())
            {
                distinctCourseIds.ForEach(EnsureEntry);
                return result;
            }

            var moduleIds = modules.Select(m => m.CourseModuleID).ToList();
            var lessons = moduleIds.Any()
                ? await _repoLesson.FindAsync(l => moduleIds.Contains(l.ModuleID) && l.FlagActive, cancellationToken)
                : new List<Mst_Lesson>();
            if (!lessons.Any())
            {
                distinctCourseIds.ForEach(EnsureEntry);
                return result;
            }

            var lessonIds = lessons.Select(l => l.LessonID).ToList();
            var lessonParts = lessonIds.Any()
                ? await _repoLessonPart.FindAsync(lp => lessonIds.Contains(lp.LessonId) && lp.FlagActive, cancellationToken)
                : new List<Cor_LessonPart>();
            if (!lessonParts.Any())
            {
                distinctCourseIds.ForEach(EnsureEntry);
                return result;
            }

            var lessonPartsByCourse = lessonParts
                .Join(lessons, lp => lp.LessonId, l => l.LessonID, (lp, l) => new { LessonPart = lp, l.ModuleID })
                .Join(modules, x => x.ModuleID, m => m.CourseModuleID, (x, m) => new { x.LessonPart, CourseId = m.CourseID })
                .GroupBy(x => x.CourseId)
                .ToDictionary(g => g.Key, g => g.Select(item => item.LessonPart).ToList());

            var videoLessonPartIds = lessonParts
                .Where(lp => lp.Type == Cor_LessonPart.LessonPartType.Video)
                .Select(lp => lp.LessonPartId)
                .ToList();
            var theoryLessonPartIds = lessonParts
                .Where(lp => lp.Type == Cor_LessonPart.LessonPartType.Theory)
                .Select(lp => lp.LessonPartId)
                .ToList();
            var quizLessonPartIds = lessonParts
                .Where(lp => lp.Type == Cor_LessonPart.LessonPartType.Quiz)
                .Select(lp => lp.LessonPartId)
                .ToList();
            var codeLessonPartIds = lessonParts
                .Where(lp => lp.Type == Cor_LessonPart.LessonPartType.Code)
                .Select(lp => lp.LessonPartId)
                .ToList();

            var lessonPartVideos = videoLessonPartIds.Any()
                ? await _repoLessonPartVideo.FindAsync(x => videoLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartVideo>();
            var lessonPartTheories = theoryLessonPartIds.Any()
                ? await _repoLessonPartTheory.FindAsync(x => theoryLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartTheory>();
            var lessonPartQuizzes = quizLessonPartIds.Any()
                ? await _repoLessonPartQuiz.FindAsync(x => quizLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartQuiz>();
            var lessonPartCodes = codeLessonPartIds.Any()
                ? await _repoLessonPartCode.FindAsync(x => codeLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartCode>();

            var lessonPartVideoIds = lessonPartVideos.Select(lpv => lpv.LessonPartVideoId).ToList();
            var videoProgresses = lessonPartVideoIds.Any()
                ? await _repoStuVideoProgress.FindAsync(
                    x => x.UserId == userId && lessonPartVideoIds.Contains(x.LessonPartVideoId) && x.Completed && x.FlagActive,
                    cancellationToken)
                : new List<Stu_VideoProgress>();
            var completedVideoLessonPartIds = lessonPartVideos
                .Where(lpv => videoProgresses.Any(vp => vp.LessonPartVideoId == lpv.LessonPartVideoId))
                .Select(lpv => lpv.LessonPartId)
                .ToHashSet();

            var theoryIds = lessonPartTheories.Select(lpt => lpt.LessonPartTheoryId).ToList();
            var theoryCompletions = theoryIds.Any()
                ? await _repoStuTheoryCompletion.FindAsync(
                    x => x.UserId == userId && theoryIds.Contains(x.LessonPartTheoryId) && x.IsCompleted && x.FlagActive,
                    cancellationToken)
                : new List<Stu_TheoryCompletion>();
            var completedTheoryLessonPartIds = lessonPartTheories
                .Where(lpt => theoryCompletions.Any(tc => tc.LessonPartTheoryId == lpt.LessonPartTheoryId))
                .Select(lpt => lpt.LessonPartId)
                .ToHashSet();

            var quizIds = lessonPartQuizzes.Select(lpq => lpq.LessonPartQuizId).ToList();
            var quizResults = quizIds.Any()
                ? await _repoStuQuizResult.FindAsync(
                    x => x.UserId == userId && quizIds.Contains(x.LessonPartQuizId) && x.IsCorrect && x.FlagActive,
                    cancellationToken)
                : new List<Stu_QuizResult>();
            var completedQuizLessonPartIds = lessonPartQuizzes
                .Where(lpq => quizResults.Any(qr => qr.LessonPartQuizId == lpq.LessonPartQuizId))
                .Select(lpq => lpq.LessonPartId)
                .ToHashSet();

            var codeIds = lessonPartCodes.Select(lpc => lpc.LessonPartCodeId).ToList();
            var codeSubmissions = codeIds.Any()
                ? await _repoStuCodeSubmission.FindAsync(
                    x => x.UserId == userId && codeIds.Contains(x.LessonPartCodeId) && x.IsSuccess && x.FlagActive,
                    cancellationToken)
                : new List<Stu_CodeSubmission>();
            var completedCodeLessonPartIds = lessonPartCodes
                .Where(lpc => codeSubmissions.Any(cs => cs.LessonPartCodeId == lpc.LessonPartCodeId))
                .Select(lpc => lpc.LessonPartId)
                .ToHashSet();

            foreach (var courseId in distinctCourseIds)
            {
                if (!lessonPartsByCourse.TryGetValue(courseId, out var courseLessonParts) || courseLessonParts.Count == 0)
                {
                    EnsureEntry(courseId);
                    continue;
                }

                var completedParts = 0;
                foreach (var lessonPart in courseLessonParts)
                {
                    var isCompleted = lessonPart.Type switch
                    {
                        Cor_LessonPart.LessonPartType.Video => completedVideoLessonPartIds.Contains(lessonPart.LessonPartId),
                        Cor_LessonPart.LessonPartType.Theory => completedTheoryLessonPartIds.Contains(lessonPart.LessonPartId),
                        Cor_LessonPart.LessonPartType.Quiz => completedQuizLessonPartIds.Contains(lessonPart.LessonPartId),
                        Cor_LessonPart.LessonPartType.Code => completedCodeLessonPartIds.Contains(lessonPart.LessonPartId),
                        _ => false
                    };

                    if (isCompleted)
                    {
                        completedParts++;
                    }
                }

                var totalParts = courseLessonParts.Count;
                var completionPercentage = totalParts > 0
                    ? Math.Round((double)completedParts / totalParts * 100, 2)
                    : 0;

                result[courseId] = completionPercentage;
            }

            distinctCourseIds.ForEach(EnsureEntry);
            return result;
        }

        public async Task<ApiResponse<PagedResult<CourseInfoWithProgressResponse>>> GetMyEnrolledCoursesAsync(
            PagedRequest request,
            long? categoryId = null,
            long? levelId = null,
            LearnerCourseProgressFilter? learningStatus = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return ApiResponse<PagedResult<CourseInfoWithProgressResponse>>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                // Lấy tất cả enrollment của user hiện tại, sắp xếp theo thời gian đăng ký gần nhất
                var enrollmentsQuery = _repoCourseEnrollment.Query()
                    .Include(e => e.Course)
                        .ThenInclude(c => c.Category)
                    .Include(e => e.Course)
                        .ThenInclude(c => c.Level)
                    .Where(e => e.UserId == userId && e.FlagActive);

                // Áp dụng searchTerm filter nếu có
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.Trim().ToLower();
                    enrollmentsQuery = enrollmentsQuery.Where(e => 
                        e.Course != null && (
                            e.Course.CourseTitle.ToLower().Contains(searchTerm) ||
                            (e.Course.Summary != null && e.Course.Summary.ToLower().Contains(searchTerm)) ||
                            (e.Course.Description != null && e.Course.Description.ToLower().Contains(searchTerm))
                        ));
                }

                if (categoryId.HasValue)
                {
                    enrollmentsQuery = enrollmentsQuery.Where(e => e.Course != null && e.Course.CategoryID == categoryId.Value);
                }

                if (levelId.HasValue)
                {
                    enrollmentsQuery = enrollmentsQuery.Where(e => e.Course != null && e.Course.LevelID == levelId.Value);
                }

                var enrollments = await enrollmentsQuery
                    .OrderByDescending(e => e.CreateDTime)
                    .ToListAsync(cancellationToken);

                // Tính completion percentage cho tất cả courses trước khi filter theo learningStatus
                var allCourseIds = enrollments.Select(e => e.CourseID).Distinct().ToList();
                var completionMap = await CalculateCourseCompletionPercentagesAsync(userId, allCourseIds, cancellationToken);

                // Filter theo learningStatus nếu có
                var filteredEnrollments = new List<Stu_CourseEnrollment>();
                foreach (var enrollment in enrollments)
                {
                    if (enrollment.Course == null) continue;

                    var completionPercentage = completionMap.TryGetValue(enrollment.CourseID, out var percent)
                        ? percent
                        : 0;

                    // Áp dụng filter learningStatus
                    if (learningStatus.HasValue && learningStatus.Value != LearnerCourseProgressFilter.All)
                    {
                        var isCompletedCourse = completionPercentage >= CompletionThreshold;
                        if ((learningStatus.Value == LearnerCourseProgressFilter.Completed && !isCompletedCourse) ||
                            (learningStatus.Value == LearnerCourseProgressFilter.Studying && isCompletedCourse))
                        {
                            continue;
                        }
                    }

                    filteredEnrollments.Add(enrollment);
                }

                // Áp dụng phân trang sau khi filter
                var totalCount = filteredEnrollments.Count;
                var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
                var pageSize = request.PageSize > 0 ? request.PageSize : 10;
                var skip = (pageNumber - 1) * pageSize;
                var pagedEnrollments = filteredEnrollments.Skip(skip).Take(pageSize).ToList();

                // Tính completion percentage cho mỗi course
                var items = new List<CourseInfoWithProgressResponse>();
                foreach (var enrollment in pagedEnrollments)
                {
                    var course = enrollment.Course;
                    if (course == null) continue;

                    var completionPercentage = completionMap.TryGetValue(course.CourseID, out var percent)
                        ? percent
                        : 0;

                    var response = new CourseInfoWithProgressResponse
                    {
                        CourseId = course.CourseID,
                        CourseTitle = course.CourseTitle,
                        StockPrice = course.StockPrice,
                        SalePrice = course.SalePrice,
                        Summary = course.Summary ?? string.Empty,
                        Description = course.Description ?? string.Empty,
                        Duration = course.Duration,
                        CategoryID = course.CategoryID,
                        CategoryName = course.Category?.CategoryName ?? string.Empty,
                        LevelID = course.LevelID,
                        LevelName = course.Level?.LevelName ?? string.Empty,
                        LayoutType = course.LayoutType ?? string.Empty,
                        SkillJson = course.SkillJson ?? string.Empty,
                        Hook = course.Hook ?? string.Empty,
                        Slug = course.Slug,
                        ImageUrl = course.ImageUrl ?? string.Empty,
                        Status = (CourseStatusDto)course.Status,
                        CreateDTime = course.CreateDTime,
                        CreateBy = course.CreateBy,
                        EnrollmentDate = enrollment.CreateDTime,
                        CompletionPercentage = completionPercentage
                    };
                    items.Add(response);
                }

                var result = new PagedResult<CourseInfoWithProgressResponse>
                {
                    Data = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return ApiResponse<PagedResult<CourseInfoWithProgressResponse>>.Success(result, "Lấy danh sách khóa học đã đăng ký thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<CourseInfoWithProgressResponse>>.Error($"Lỗi lấy danh sách khóa học đã đăng ký: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<GetCourseReferencesResponse>> GetCourseReferencesAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Kiểm tra khóa học có tồn tại
                var course = await _repo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse<GetCourseReferencesResponse>.Error("Khóa học không tồn tại", 404);
                }

                var userId = _currentUser.GetUserId();
                
                // Kiểm tra phân quyền
                // Guest không được xem
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<GetCourseReferencesResponse>.Error("Bạn cần đăng nhập để xem tài liệu tham khảo", 401);
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ApiResponse<GetCourseReferencesResponse>.Error("Người dùng không tồn tại", 404);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var isManager = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) || roles.Contains("Manager");
                var isModerator = roles.Contains("Moderator");
                var isInstructor = course.CreateBy == userId;

                // Manager và Moderator có thể xem mọi khóa học
                if (!isManager && !isModerator)
                {
                    // Instructor chỉ xem được khóa học của mình
                    if (isInstructor)
                    {
                        // OK - Instructor có quyền xem
                    }
                    else
                    {
                        // Learner cần phải enrolled khóa học
                        var isEnrolled = await _repoCourseEnrollment.AnyAsync(
                            x => x.UserId == userId && x.CourseID == courseId && x.FlagActive,
                            cancellationToken);

                        if (!isEnrolled)
                        {
                            return ApiResponse<GetCourseReferencesResponse>.Error("Bạn cần đăng ký khóa học để xem tài liệu tham khảo", 403);
                        }
                    }
                }

                // Lấy danh sách tài liệu tham khảo
                var references = await _repoCourseReference.Query()
                    .Include(x => x.File)
                    .Where(x => x.CourseID == courseId && x.FlagActive)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);

                var response = new GetCourseReferencesResponse
                {
                    CourseId = courseId,
                    References = _mapper.Map<List<CourseReferenceResponse>>(references)
                };

                return ApiResponse<GetCourseReferencesResponse>.Success(response, "Lấy danh sách tài liệu tham khảo thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<GetCourseReferencesResponse>.Error($"Lỗi lấy danh sách tài liệu tham khảo: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<GetCourseReferencesResponse>> SaveCourseReferencesAsync(SaveCourseReferencesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _repo.BeginTransactionAsync(cancellationToken);

                var errors = new List<string>();

                // Kiểm tra khóa học có tồn tại
                var course = await _repo.GetByIdAsync(request.CourseId, cancellationToken);
                if (course == null)
                {
                    errors.Add("Khóa học không tồn tại");
                }

                // Kiểm tra phân quyền - chỉ instructor tạo khóa học mới được lưu
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<GetCourseReferencesResponse>.Error("Bạn cần đăng nhập để thực hiện thao tác này", 401);
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<GetCourseReferencesResponse>.Error("Người dùng không tồn tại", 404);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var isManager = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) || roles.Contains("Manager");
                var isModerator = roles.Contains("Moderator");

                // Chỉ cho phép instructor tạo khóa học, manager, hoặc moderator
                if (course != null && course.CreateBy != userId && !isManager && !isModerator)
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<GetCourseReferencesResponse>.Error("Chỉ giáo viên tạo khóa học mới được thêm tài liệu tham khảo", 403);
                }

                // Validate request
                if (request.References == null || request.References.Count == 0)
                {
                    errors.Add("Danh sách tài liệu không được để trống");
                }

                if (request.References != null)
                {
                    // Kiểm tra FileId hợp lệ
                    var fileIds = request.References.Select(r => r.FileId).Distinct().ToList();
                    foreach (var fileId in fileIds)
                    {
                        var file = await _repoSysFile.GetByIdAsync(fileId, cancellationToken);
                        if (file == null)
                        {
                            errors.Add($"File với ID {fileId} không tồn tại");
                        }
                    }

                    // Kiểm tra OrderIdx không trùng lặp
                    var orderIndices = request.References.Select(r => r.OrderIdx).ToList();
                    if (orderIndices.Count != orderIndices.Distinct().Count())
                    {
                        errors.Add("Thứ tự hiển thị (OrderIdx) không được trùng lặp");
                    }

                    // Kiểm tra Title không được để trống
                    foreach (var reference in request.References)
                    {
                        if (string.IsNullOrWhiteSpace(reference.Title))
                        {
                            errors.Add("Tiêu đề tài liệu không được để trống");
                            break;
                        }
                    }
                }

                if (errors.Count > 0)
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<GetCourseReferencesResponse>.Error(errors, 400);
                }

                // Xóa toàn bộ references cũ của khóa học
                var existingReferences = await _repoCourseReference.FindAsync(
                    x => x.CourseID == request.CourseId,
                    cancellationToken);

                if (existingReferences.Any())
                {
                    await _repoCourseReference.RemoveRangeAsync(existingReferences, cancellationToken);
                    await _repo.SaveChangesAsync(cancellationToken);
                }

                // Thêm references mới
                var newReferences = new List<Cor_CourseReference>();
                foreach (var refRequest in request.References)
                {
                    var newRef = new Cor_CourseReference
                    {
                        CourseID = request.CourseId,
                        FileId = refRequest.FileId,
                        Title = refRequest.Title,
                        Description = refRequest.Description,
                        OrderIdx = refRequest.OrderIdx,
                        CreateBy = userId,
                        CreateDTime = DateTime.UtcNow,
                        FlagActive = true
                    };
                    newReferences.Add(newRef);
                }

                if (newReferences.Any())
                {
                    await _repoCourseReference.AddRangeAsync(newReferences, cancellationToken);
                    await _repo.SaveChangesAsync(cancellationToken);
                }

                await _repo.CommitTransactionAsync(cancellationToken);

                // Lấy lại danh sách sau khi lưu để trả về response
                var savedReferences = await _repoCourseReference.Query()
                    .Include(x => x.File)
                    .Where(x => x.CourseID == request.CourseId && x.FlagActive)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);

                var response = new GetCourseReferencesResponse
                {
                    CourseId = request.CourseId,
                    References = _mapper.Map<List<CourseReferenceResponse>>(savedReferences)
                };

                return ApiResponse<GetCourseReferencesResponse>.Success(response, "Lưu danh sách tài liệu tham khảo thành công");
            }
            catch (Exception ex)
            {
                await _repo.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<GetCourseReferencesResponse>.Error($"Lỗi lưu danh sách tài liệu tham khảo: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Helper method để index course vào Elasticsearch (chạy bất đồng bộ)
        /// </summary>
        private void IndexCourseToElasticsearchAsync(Mst_Course course, CancellationToken cancellationToken = default)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    // Reload course với navigation properties để có đầy đủ thông tin
                    var courseWithNav = await (await _repo.Query())
                        .Include(x => x.Category)
                        .Include(x => x.Level)
                        .FirstOrDefaultAsync(x => x.CourseID == course.CourseID, cancellationToken);

                    if (courseWithNav != null)
                    {
                        var success = await _elasticService.IndexCourseAsync(courseWithNav, cancellationToken);
                        // Nếu thất bại, ElasticService sẽ tự động thêm vào queue
                        // Nhưng để đảm bảo, ta cũng có thể thêm vào queue ở đây nếu cần
                        if (!success && _elasticQueueService != null)
                        {
                            _elasticQueueService.EnqueueCourse(courseWithNav.CourseID);
                        }
                    }
                }
                catch
                {
                    // Nếu có exception, thêm vào queue để retry
                    if (_elasticQueueService != null && course != null)
                    {
                        _elasticQueueService.EnqueueCourse(course.CourseID);
                    }
                }
            }, cancellationToken);
        }
        
    }
}

