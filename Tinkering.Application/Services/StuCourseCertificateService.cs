using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;
using System.Net.Http;
using AutoMapper;

namespace Tinkering.Application.Services
{
    public class StuCourseCertificateService : IStuCourseCertificateService
    {
        private readonly IBaseRepository<Stu_CourseCertificate> _repoCertificate;
        private readonly IMstCourseRepository _repoCourse;
        private readonly IBaseRepository<Mst_CourseModule> _repoCourseModule;
        private readonly IBaseRepository<Mst_Lesson> _repoLesson;
        private readonly IBaseRepository<Cor_LessonPart> _repoLessonPart;
        private readonly IBaseRepository<Cor_LessonPartTheory> _repoLessonPartTheory;
        private readonly IBaseRepository<Cor_LessonPartVideo> _repoLessonPartVideo;
        private readonly IBaseRepository<Cor_LessonPartQuiz> _repoLessonPartQuiz;
        private readonly IBaseRepository<Cor_LessonPartCode> _repoLessonPartCode;
        private readonly IBaseRepository<Stu_TheoryCompletion> _repoStuTheoryCompletion;
        private readonly IBaseRepository<Stu_VideoProgress> _repoStuVideoProgress;
        private readonly IBaseRepository<Stu_QuizResult> _repoStuQuizResult;
        private readonly IBaseRepository<Stu_CodeSubmission> _repoStuCodeSubmission;
        private readonly IFileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMapper _mapper;

        public StuCourseCertificateService(
            IBaseRepository<Stu_CourseCertificate> repoCertificate,
            IMstCourseRepository repoCourse,
            IBaseRepository<Mst_CourseModule> repoCourseModule,
            IBaseRepository<Mst_Lesson> repoLesson,
            IBaseRepository<Cor_LessonPart> repoLessonPart,
            IBaseRepository<Cor_LessonPartTheory> repoLessonPartTheory,
            IBaseRepository<Cor_LessonPartVideo> repoLessonPartVideo,
            IBaseRepository<Cor_LessonPartQuiz> repoLessonPartQuiz,
            IBaseRepository<Cor_LessonPartCode> repoLessonPartCode,
            IBaseRepository<Stu_TheoryCompletion> repoStuTheoryCompletion,
            IBaseRepository<Stu_VideoProgress> repoStuVideoProgress,
            IBaseRepository<Stu_QuizResult> repoStuQuizResult,
            IBaseRepository<Stu_CodeSubmission> repoStuCodeSubmission,
            IFileService fileService,
            UserManager<ApplicationUser> userManager,
            IHttpClientFactory httpClientFactory,
            IMapper mapper)
        {
            _repoCertificate = repoCertificate;
            _repoCourse = repoCourse;
            _repoCourseModule = repoCourseModule;
            _repoLesson = repoLesson;
            _repoLessonPart = repoLessonPart;
            _repoLessonPartTheory = repoLessonPartTheory;
            _repoLessonPartVideo = repoLessonPartVideo;
            _repoLessonPartQuiz = repoLessonPartQuiz;
            _repoLessonPartCode = repoLessonPartCode;
            _repoStuTheoryCompletion = repoStuTheoryCompletion;
            _repoStuVideoProgress = repoStuVideoProgress;
            _repoStuQuizResult = repoStuQuizResult;
            _repoStuCodeSubmission = repoStuCodeSubmission;
            _fileService = fileService;
            _userManager = userManager;
            _httpClientFactory = httpClientFactory;
            _mapper = mapper;
        }

        public async Task<ApiResponse<StuCourseCertificateResponse>> GenerateCertificateAsync(string userId, long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Kiểm tra xem đã có certificate chưa
                var existingCertificate = await _repoCertificate.Query()
                    .Include(x => x.Course)
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.CourseID == courseId, cancellationToken);

                if (existingCertificate != null)
                {
                    var existingResponse = _mapper.Map<StuCourseCertificateResponse>(existingCertificate);
                    return ApiResponse<StuCourseCertificateResponse>.Success(existingResponse, "Chứng chỉ đã được tạo trước đó");
                }

                // Kiểm tra khóa học có tồn tại không
                var course = await _repoCourse.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return ApiResponse<StuCourseCertificateResponse>.Error("Khóa học không tồn tại", 404);
                }

                // Kiểm tra user có tồn tại không
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ApiResponse<StuCourseCertificateResponse>.Error("Người dùng không tồn tại", 404);
                }

                // Kiểm tra xem user đã hoàn thành khóa học chưa
                var isCompleted = await CheckCourseCompletionAsync(userId, courseId, cancellationToken);
                if (!isCompleted)
                {
                    return ApiResponse<StuCourseCertificateResponse>.Error("Bạn chưa hoàn thành khóa học này", 400);
                }

                // Lấy thông tin instructor (người tạo khóa học)
                var instructor = await _userManager.FindByIdAsync(course.CreateBy);
                var instructorName = instructor != null
                    ? string.Join(" ", new[] { instructor.FirstName, instructor.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)))
                    : course.CreateBy;
                if (string.IsNullOrWhiteSpace(instructorName))
                {
                    instructorName = instructor?.UserName ?? course.CreateBy;
                }

                // Lấy tên học viên
                var studentName = string.Join(" ", new[] { user.FirstName, user.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
                if (string.IsNullOrWhiteSpace(studentName))
                {
                    studentName = user.UserName ?? userId;
                }

                // Tạo mã chứng chỉ
                var certificateCode = GenerateCertificateCode(userId, courseId);

                // Tạo PDF certificate
                var pdfBytes = await GenerateCertificatePdfAsync(
                    studentName,
                    course.CourseTitle,
                    instructorName,
                    DateTime.UtcNow,
                    cancellationToken);

                // Tạo IFormFile từ byte array để sử dụng FileService
                var fileName = $"certificate_{certificateCode}.pdf";
                var formFile = new FormFile(
                    new MemoryStream(pdfBytes),
                    0,
                    pdfBytes.Length,
                    "certificate",
                    fileName)
                {
                    Headers = new HeaderDictionary(),
                    ContentType = "application/pdf"
                };

                // Upload file sử dụng FileService (lưu vào uploads - public)
                var uploadedFile = await _fileService.UploadAsync(
                    formFile,
                    userId,
                    isPrivate: false,
                    description: $"Chứng chỉ hoàn thành khóa học: {course.CourseTitle}",
                    cancellationToken);

                // Tạo record trong database
                var certificate = new Stu_CourseCertificate
                {
                    UserId = userId,
                    CourseID = courseId,
                    CertificateCode = certificateCode,
                    CertificateUrl = uploadedFile.Url ?? $"/uploads/{userId}/{uploadedFile.FileName}",
                    IssuedDate = DateTime.UtcNow,
                    CreateBy = userId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };

                var result = await _repoCertificate.AddAsync(certificate, cancellationToken);
                
                // Load lại với Course để map
                var certificateWithCourse = await _repoCertificate.Query()
                    .Include(x => x.Course)
                    .FirstOrDefaultAsync(x => x.CertificateId == result.CertificateId, cancellationToken);
                
                var response = _mapper.Map<StuCourseCertificateResponse>(certificateWithCourse ?? result);
                return ApiResponse<StuCourseCertificateResponse>.Success(response, "Chứng chỉ đã được tạo thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StuCourseCertificateResponse>.Error($"Lỗi khi tạo chứng chỉ: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<PagedResult<StuCourseCertificateResponse>>> GetPagedAsync(
            PagedRequest request,
            string? userId = null,
            long? courseId = null,
            CertificateFilterRequest? filter = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Xây dựng query từ repository
                var query = _repoCertificate.Query()
                    .Include(x => x.Course)
                    .AsQueryable();

                // Filter by userId
                if (!string.IsNullOrEmpty(userId))
                {
                    query = query.Where(x => x.UserId == userId);
                }

                // Filter by courseId
                if (courseId.HasValue)
                {
                    query = query.Where(x => x.CourseID == courseId.Value);
                }

                // Filter by FlagActive
                if (filter?.FlagActive.HasValue == true)
                {
                    query = query.Where(x => x.FlagActive == filter.FlagActive.Value);
                }

                // Apply search term
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.Trim().ToLower();
                    query = query.Where(x =>
                        x.CertificateCode.ToLower().Contains(searchTerm) ||
                        (x.Course != null && x.Course.CourseTitle.ToLower().Contains(searchTerm)));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "issueddate":
                        case "issued_date":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.IssuedDate)
                                : query.OrderBy(x => x.IssuedDate);
                            break;
                        case "certificatecode":
                        case "certificate_code":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.CertificateCode)
                                : query.OrderBy(x => x.CertificateCode);
                            break;
                        case "createdtime":
                        case "created_time":
                            query = request.SortDescending
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderByDescending(x => x.IssuedDate);
                            break;
                    }
                }
                else
                {
                    // Default sort by IssuedDate descending (newest first)
                    query = query.OrderByDescending(x => x.IssuedDate);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var mappedData = _mapper.Map<List<StuCourseCertificateResponse>>(data);

                var result = new PagedResult<StuCourseCertificateResponse>
                {
                    Data = mappedData,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return ApiResponse<PagedResult<StuCourseCertificateResponse>>.Success(
                    result,
                    "Danh sách chứng chỉ đã được lấy thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<StuCourseCertificateResponse>>.Error(
                    $"Lỗi khi lấy danh sách chứng chỉ: {ex.Message}",
                    500);
            }
        }

        private async Task<bool> CheckCourseCompletionAsync(string userId, long courseId, CancellationToken cancellationToken)
        {
            // Lấy tất cả modules của khóa học
            var modules = await _repoCourseModule.FindAsync(x => x.CourseID == courseId, cancellationToken);
            var moduleIds = modules.Select(m => m.CourseModuleID).ToList();

            // Lấy tất cả lessons trong các modules
            var lessons = await _repoLesson.FindAsync(x => moduleIds.Contains(x.ModuleID), cancellationToken);
            var lessonIds = lessons.Select(l => l.LessonID).ToList();

            if (!lessonIds.Any())
            {
                return false; // Không có lesson nào thì không thể hoàn thành
            }

            // Lấy tất cả lesson parts với navigation properties
            var lessonPartsWithNav = await _repoLessonPart.Query()
                .Where(x => lessonIds.Contains(x.LessonId))
                .Include(x => x.Theory)
                .Include(x => x.Video)
                .Include(x => x.Quizzes)
                .Include(x => x.Codes)
                .ToListAsync(cancellationToken);

            if (!lessonPartsWithNav.Any())
            {
                return false; // Không có lesson parts nào thì không thể hoàn thành
            }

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
                    .Where(x => x.UserId == userId && theoryIds.Contains(x.LessonPartTheoryId))
                    .ToListAsync(cancellationToken);
            }

            if (videoIds.Any())
            {
                videoProgresses = await _repoStuVideoProgress.Query()
                    .Where(x => x.UserId == userId && videoIds.Contains(x.LessonPartVideoId))
                    .ToListAsync(cancellationToken);
            }

            if (quizIds.Any())
            {
                quizResults = await _repoStuQuizResult.Query()
                    .Where(x => x.UserId == userId && quizIds.Contains(x.LessonPartQuizId))
                    .ToListAsync(cancellationToken);
            }

            if (codeIds.Any())
            {
                codeSubmissions = await _repoStuCodeSubmission.Query()
                    .Where(x => x.UserId == userId && codeIds.Contains(x.LessonPartCodeId))
                    .ToListAsync(cancellationToken);
            }

            // Nhóm lesson parts theo lessonId
            var lessonPartsByLesson = lessonPartsWithNav.GroupBy(lp => lp.LessonId).ToList();

            // Kiểm tra completion cho từng lesson
            foreach (var lessonGroup in lessonPartsByLesson)
            {
                var lessonPartsInLesson = lessonGroup.ToList();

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
                        var allQuizResults = quizResults.Where(x => lessonPart.Quizzes.Select(q => q.LessonPartQuizId).Contains(x.LessonPartQuizId)).ToList();
                        var totalQuestions = lessonPart.Quizzes.Count();
                        var correctCount = allQuizResults.Count(x => x.IsCorrect);
                        var percentage = totalQuestions > 0 ? (double)correctCount / totalQuestions : 0;
                        isPartCompleted = allQuizResults.Any() && percentage > 0.7;
                    }
                    else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Code && lessonPart.Codes != null && lessonPart.Codes.Any())
                    {
                        var allCodeSubmissions = codeSubmissions.Where(x => lessonPart.Codes.Select(c => c.LessonPartCodeId).Contains(x.LessonPartCodeId)).ToList();
                        isPartCompleted = allCodeSubmissions.Any(x => x.IsSuccess);
                    }

                    if (!isPartCompleted)
                    {
                        return false; // Có ít nhất một lesson part chưa hoàn thành
                    }
                }
            }

            return true; // Tất cả lesson parts đều đã hoàn thành
        }

        private string GenerateCertificateCode(string userId, long courseId)
        {
            // Tạo mã chứng chỉ dạng: CERT-{userId}-{courseId}-{timestamp}
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var shortUserId = userId.Length > 8 ? userId.Substring(0, 8) : userId;
            return $"CERT-{shortUserId}-{courseId}-{timestamp}";
        }

        private async Task<byte[]> GenerateCertificatePdfAsync(
            string studentName,
            string courseTitle,
            string instructorName,
            DateTime completionDate,
            CancellationToken cancellationToken)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            // Define gold color (HEX: #FFD700)
            var goldColor = "#FFD700";

            // Tải logo từ URL
            byte[]? logoBytes = null;
            try
            {
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);
                var logoResponse = await httpClient.GetAsync("https://tinkering.vn/logo.webp", cancellationToken);
                if (logoResponse.IsSuccessStatusCode)
                {
                    logoBytes = await logoResponse.Content.ReadAsByteArrayAsync(cancellationToken);
                }
            }
            catch
            {
                // Nếu không tải được logo thì bỏ qua
            }

            using var stream = new MemoryStream();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    // A4 Landscape (chiều ngang)
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1.2f, Unit.Centimetre);
                    page.PageColor(Colors.White);

                    // Gold border frame
                    page.Content()
                        .Border(3)
                        .BorderColor(goldColor)
                        .Padding(1.2f, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(5);

                            // Logo và Tinkering text - căn giữa
                            column.Item().AlignCenter().Column(headerColumn =>
                            {
                                headerColumn.Spacing(4);
                                
                                if (logoBytes != null)
                                {
                                    headerColumn.Item().AlignCenter().Width(60).Height(60).Image(logoBytes);
                                }
                                
                                headerColumn.Item().AlignCenter().Text("Tinkering")
                                    .FontSize(22)
                                    .FontColor(Colors.Brown.Darken2)
                                    .Bold();
                            });

                            // Gold line separator
                            column.Item().PaddingTop(6).PaddingBottom(6)
                                .BorderBottom(2)
                                .BorderColor(goldColor);

                            // Title - CERTIFICATE OF COMPLETION trên 1 dòng liền mạch
                            column.Item().AlignCenter().Text("CERTIFICATE OF COMPLETION")
                                .FontSize(18)
                                .FontColor(Colors.Grey.Darken3)
                                .LetterSpacing(0.5f)
                                .Bold();

                            // Vietnamese text
                            column.Item().PaddingTop(8).AlignCenter().Text("Xác nhận rằng")
                                .FontSize(13)
                                .FontColor(Colors.Grey.Darken2);

                            // Student name (large, bold blue)
                            column.Item().PaddingTop(6).AlignCenter().Text(studentName)
                                .FontSize(26)
                                .FontColor(Colors.Blue.Darken2)
                                .Bold();

                            // Course completion text
                            column.Item().PaddingTop(8).AlignCenter().Text("Đã hoàn thành xuất sắc khóa học trực tuyến")
                                .FontSize(13)
                                .FontColor(Colors.Grey.Darken2);

                            // Course title (large, bold blue)
                            column.Item().PaddingTop(6).AlignCenter().Text(courseTitle)
                                .FontSize(22)
                                .FontColor(Colors.Blue.Darken2)
                                .Bold();

                            // Instructor text
                            column.Item().PaddingTop(10).AlignCenter().Text("Được hướng dẫn bởi")
                                .FontSize(13)
                                .FontColor(Colors.Grey.Darken2);

                            // Instructor name
                            column.Item().PaddingTop(4).AlignCenter().Text(instructorName)
                                .FontSize(15)
                                .FontColor(Colors.Grey.Darken3)
                                .Bold();

                            // Gold line separator
                            column.Item().PaddingTop(10).PaddingBottom(6)
                                .BorderBottom(2)
                                .BorderColor(goldColor);

                            // Date text
                            column.Item().AlignCenter().Text("Ngày hoàn thành")
                                .FontSize(13)
                                .FontColor(Colors.Grey.Darken2);

                            // Date
                            column.Item().PaddingTop(4).AlignCenter().Text(completionDate.ToString("dd/MM/yyyy"))
                                .FontSize(15)
                                .FontColor(Colors.Grey.Darken3)
                                .Bold();
                        });
                });
            });

            document.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}

