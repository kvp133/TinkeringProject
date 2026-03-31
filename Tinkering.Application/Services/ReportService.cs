using Microsoft.EntityFrameworkCore;
using System.Linq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Utils;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Tinkering.Constants;
using ClosedXML.Excel;

namespace Tinkering.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IMstCourseRepository _courseRepository;
        private readonly IBaseRepository<Mst_CourseModule> _courseModuleRepository;
        private readonly IBaseRepository<Mst_Lesson> _lessonRepository;
        private readonly IBaseRepository<Cor_LessonPart> _lessonPartRepository;
        private readonly IBaseRepository<Stu_CourseEnrollment> _enrollmentRepository;
        private readonly IBaseRepository<Cor_LessonPartVideo> _lessonPartVideoRepository;
        private readonly IBaseRepository<Cor_LessonPartTheory> _lessonPartTheoryRepository;
        private readonly IBaseRepository<Cor_LessonPartQuiz> _lessonPartQuizRepository;
        private readonly IBaseRepository<Cor_LessonPartCode> _lessonPartCodeRepository;
        private readonly IBaseRepository<Stu_VideoProgress> _videoProgressRepository;
        private readonly IBaseRepository<Stu_TheoryCompletion> _theoryCompletionRepository;
        private readonly IBaseRepository<Stu_QuizResult> _quizResultRepository;
        private readonly IBaseRepository<Stu_CodeSubmission> _codeSubmissionRepository;
        private readonly IBaseRepository<Pay_Order> _payOrderRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ApplicationContextDB _dbContext;
        private readonly IActiveUserService _activeUserService;
        private string? _cachedLearnerRoleId;

        public ReportService(
            IMstCourseRepository courseRepository,
            IBaseRepository<Mst_CourseModule> courseModuleRepository,
            IBaseRepository<Mst_Lesson> lessonRepository,
            IBaseRepository<Cor_LessonPart> lessonPartRepository,
            IBaseRepository<Stu_CourseEnrollment> enrollmentRepository,
            IBaseRepository<Cor_LessonPartVideo> lessonPartVideoRepository,
            IBaseRepository<Cor_LessonPartTheory> lessonPartTheoryRepository,
            IBaseRepository<Cor_LessonPartQuiz> lessonPartQuizRepository,
            IBaseRepository<Cor_LessonPartCode> lessonPartCodeRepository,
            IBaseRepository<Stu_VideoProgress> videoProgressRepository,
            IBaseRepository<Stu_TheoryCompletion> theoryCompletionRepository,
            IBaseRepository<Stu_QuizResult> quizResultRepository,
            IBaseRepository<Stu_CodeSubmission> codeSubmissionRepository,
            IBaseRepository<Pay_Order> payOrderRepository,
            ICurrentUserService currentUserService,
            ApplicationContextDB dbContext,
            IActiveUserService activeUserService)
        {
            _courseRepository = courseRepository;
            _courseModuleRepository = courseModuleRepository;
            _lessonRepository = lessonRepository;
            _lessonPartRepository = lessonPartRepository;
            _enrollmentRepository = enrollmentRepository;
            _lessonPartVideoRepository = lessonPartVideoRepository;
            _lessonPartTheoryRepository = lessonPartTheoryRepository;
            _lessonPartQuizRepository = lessonPartQuizRepository;
            _lessonPartCodeRepository = lessonPartCodeRepository;
            _videoProgressRepository = videoProgressRepository;
            _theoryCompletionRepository = theoryCompletionRepository;
            _quizResultRepository = quizResultRepository;
            _codeSubmissionRepository = codeSubmissionRepository;
            _payOrderRepository = payOrderRepository;
            _currentUserService = currentUserService;
            _dbContext = dbContext;
            _activeUserService = activeUserService;
        }

        public async Task<ApiResponse<List<CourseStatisticResponse>>> GetCourseStatisticAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                // Get course information
                var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken);
                if (course == null || !course.FlagActive)
                {
                    return ApiResponse<List<CourseStatisticResponse>>.NotFound("Không tìm thấy khóa học");
                }

                // Get total enrollments
                var totalEnrollments = await _enrollmentRepository.CountAsync(
                    e => e.CourseID == courseId && e.FlagActive,
                    cancellationToken);

                // Get all modules for this course
                var modules = await _courseModuleRepository.FindAsync(
                    m => m.CourseID == courseId && m.FlagActive,
                    cancellationToken);

                var moduleIds = modules.Select(m => m.CourseModuleID).ToList();

                if (!moduleIds.Any())
                {
                    // No modules, return basic statistics
                    var emptyStatistics = new CourseStatisticResponse
                    {
                        CourseId = courseId,
                        CourseTitle = course.CourseTitle,
                        TotalEnrollments = totalEnrollments,
                        TotalLessons = 0,
                        TotalVideos = 0,
                        TotalTheories = 0,
                        TotalCodes = 0,
                        TotalQuizzes = 0
                    };

                    return ApiResponse<List<CourseStatisticResponse>>.Success(
                        new List<CourseStatisticResponse> { emptyStatistics },
                        "Lấy thống kê khóa học thành công");
                }

                // Get all lessons for these modules
                var lessons = await _lessonRepository.FindAsync(
                    l => moduleIds.Contains(l.ModuleID) && l.FlagActive,
                    cancellationToken);

                var lessonIds = lessons.Select(l => l.LessonID).ToList();
                var totalLessons = lessonIds.Count;

                // Get all lesson parts for these lessons
                var lessonParts = await _lessonPartRepository.FindAsync(
                    lp => lessonIds.Contains(lp.LessonId) && lp.FlagActive,
                    cancellationToken);

                // Count lesson parts by type
                var totalVideos = lessonParts.Count(lp => lp.Type == Cor_LessonPart.LessonPartType.Video);
                var totalTheories = lessonParts.Count(lp => lp.Type == Cor_LessonPart.LessonPartType.Theory);
                var totalCodes = lessonParts.Count(lp => lp.Type == Cor_LessonPart.LessonPartType.Code);
                var totalQuizzes = lessonParts.Count(lp => lp.Type == Cor_LessonPart.LessonPartType.Quiz);

                var statistics = new CourseStatisticResponse
                {
                    CourseId = courseId,
                    CourseTitle = course.CourseTitle,
                    TotalEnrollments = totalEnrollments,
                    TotalLessons = totalLessons,
                    TotalVideos = totalVideos,
                    TotalTheories = totalTheories,
                    TotalCodes = totalCodes,
                    TotalQuizzes = totalQuizzes
                };

                return ApiResponse<List<CourseStatisticResponse>>.Success(
                    new List<CourseStatisticResponse> { statistics },
                    "Lấy thống kê khóa học thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CourseStatisticResponse>>.InternalServerError(
                    $"Lỗi khi lấy thống kê khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse<LearnerDashboardResponse>> GetLearnerDashboardAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();
                if (string.IsNullOrWhiteSpace(currentUserId))
                {
                    return ApiResponse<LearnerDashboardResponse>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                var enrollments = await _enrollmentRepository.Query()
                    .Include(e => e.Course)
                        .ThenInclude(c => c!.Category)
                    .Where(e => e.FlagActive && e.UserId == currentUserId && e.Course != null && e.Course.FlagActive)
                    .OrderByDescending(e => e.CreateDTime)
                    .ToListAsync(cancellationToken);

                var response = new LearnerDashboardResponse
                {
                    UserId = currentUserId,
                    TotalEnrolledCourses = enrollments.Count
                };

                if (!enrollments.Any())
                {
                    return ApiResponse<LearnerDashboardResponse>.Success(response, "Learner chưa đăng ký khóa học nào");
                }

                var courseIds = enrollments.Select(e => e.CourseID).Distinct().ToList();
                var progressContext = await BuildLearnerProgressContextAsync(currentUserId, courseIds, cancellationToken);

                response.TotalCompletedCourses = progressContext.CompletedCourseIds.Count;
                response.ActiveCourses = response.TotalEnrolledCourses - response.TotalCompletedCourses;
                response.AverageCompletionPercentage = progressContext.CompletionPercentages.Any()
                    ? Math.Round(progressContext.CompletionPercentages.Values.Average(), 2)
                    : 0;
                response.TotalLearningHours = progressContext.TotalLearningSeconds > 0
                    ? Math.Round(progressContext.TotalLearningSeconds / 3600d, 2)
                    : 0;

                var courseProgressItems = new List<LearnerCourseProgressItem>();
                foreach (var enrollment in enrollments)
                {
                    var course = enrollment.Course;
                    if (course == null) continue;

                    var completionPercentage = progressContext.CompletionPercentages.TryGetValue(course.CourseID, out var percent)
                        ? percent
                        : 0;

                    courseProgressItems.Add(new LearnerCourseProgressItem
                    {
                        CourseId = course.CourseID,
                        CourseTitle = course.CourseTitle,
                        CompletionPercentage = completionPercentage,
                        EnrollmentDate = enrollment.CreateDTime,
                        IsCompleted = completionPercentage >= ReportConstants.LearnerCompletionThreshold
                    });
                }

                response.RecentCourses = courseProgressItems
                    .OrderByDescending(c => c.EnrollmentDate)
                    .Take(5)
                    .ToList();

                response.TopCoursesInProgress = courseProgressItems
                    .OrderByDescending(c => c.CompletionPercentage)
                    .Take(5)
                    .ToList();

                response.CategoryStatistics = enrollments
                    .Where(e => e.Course?.CategoryID != null)
                    .GroupBy(e => new { e.Course!.CategoryID, e.Course.Category?.CategoryName })
                    .Select(g => new LearnerCategoryStatistic
                    {
                        CategoryId = g.Key.CategoryID,
                        CategoryName = g.Key.CategoryName ?? "Khác",
                        TotalCourses = g.Count(),
                        CompletedCourses = g.Count(e => progressContext.CompletedCourseIds.Contains(e.CourseID))
                    })
                    .OrderByDescending(c => c.TotalCourses)
                    .ToList();

                return ApiResponse<LearnerDashboardResponse>.Success(response, "Lấy dashboard learner thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<LearnerDashboardResponse>.InternalServerError($"Lỗi khi lấy dashboard learner: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ManagerDashboardSummaryResponse>> GetManagerDashboardSummaryAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;
                var monthStart = DateTimeHelper.StartOfMonthUtc(now.Year, now.Month);
                var previousMonthStart = monthStart.AddMonths(-1);

                // Last 30 days enrollments
                var last30DaysStart = now.AddDays(-30);
                var courseRegistrationsLast30Days = await CountEnrollmentsBetweenAsync(last30DaysStart, now, cancellationToken);
                
                // Previous 30 days enrollments (31-60 days ago) for comparison
                var previous30DaysStart = now.AddDays(-60);
                var courseRegistrationsPrevious30Days = await CountEnrollmentsBetweenAsync(previous30DaysStart, last30DaysStart, cancellationToken);

                var monthRevenue = await SumRevenueAsync(monthStart, now, cancellationToken);
                var lastMonthRevenue = await SumRevenueAsync(previousMonthStart, monthStart, cancellationToken);

                var learnersThisMonth = await CountLearnersCreatedBetweenAsync(monthStart, now, cancellationToken);
                var learnersLastMonth = await CountLearnersCreatedBetweenAsync(previousMonthStart, monthStart, cancellationToken);

                var inactiveUsers = await CountInactiveUsersAsync(cancellationToken);
                var inactiveUsersPrevious = await CountInactiveUsersAsOfAsync(previousMonthStart, cancellationToken);

                var response = new ManagerDashboardSummaryResponse
                {
                    CourseRegistrationsLast30Days = BuildMetricCard(courseRegistrationsLast30Days, courseRegistrationsPrevious30Days),
                    MonthlyRevenue = BuildMetricCard(monthRevenue, lastMonthRevenue),
                    NewLearners = BuildMetricCard(learnersThisMonth, learnersLastMonth),
                    InactiveUsers = BuildMetricCard(inactiveUsers, inactiveUsersPrevious)
                };

                return ApiResponse<ManagerDashboardSummaryResponse>.Success(response, "Lấy dashboard manager thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ManagerDashboardSummaryResponse>.InternalServerError($"Lỗi khi lấy dashboard manager: {ex.Message}");
            }
        }

        public async Task<ApiResponse<MonthlyRevenueResponse>> GetMonthlyRevenueByYearAsync(int year, CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;
                var targetYear = year > 0 ? year : now.Year;

                // Validate year range (reasonable range: 2000 to current year + 1)
                if (targetYear < 2000 || targetYear > now.Year + 1)
                {
                    return ApiResponse<MonthlyRevenueResponse>.BadRequest($"Năm không hợp lệ. Năm phải từ 2000 đến {now.Year + 1}");
                }

                var yearStart = DateTimeHelper.StartOfMonthUtc(targetYear, 1);
                var yearEnd = yearStart.AddYears(1); // exclusive

                var rawData = await _payOrderRepository.Query()
                    .Where(o => o.Status == ReportConstants.PaidOrderStatus
                                && o.FlagActive
                                && o.CreateDTime >= yearStart
                                && o.CreateDTime < yearEnd)
                    .GroupBy(o => new { o.CreateDTime.Year, o.CreateDTime.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.TotalAmount) })
                    .ToListAsync(cancellationToken);

                var lookup = rawData.ToDictionary(x => (x.Year, x.Month), x => x.Total);
                var points = new List<MonthlyRevenuePoint>();

                for (var month = 1; month <= 12; month++)
                {
                    lookup.TryGetValue((targetYear, month), out var total);
                    points.Add(new MonthlyRevenuePoint
                    {
                        Year = targetYear,
                        Month = month,
                        TotalRevenue = total
                    });
                }

                var response = new MonthlyRevenueResponse
                {
                    Year = targetYear,
                    Points = points
                };

                return ApiResponse<MonthlyRevenueResponse>.Success(response, $"Lấy thống kê doanh thu theo tháng năm {targetYear} thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<MonthlyRevenueResponse>.InternalServerError($"Lỗi khi lấy thống kê doanh thu theo tháng: {ex.Message}");
            }
        }

        public async Task<ApiResponse<YearlyRevenueResponse>> GetYearlyRevenueTrendAsync(int? fromYear = null, int? toYear = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;
                var currentYear = now.Year;

                var defaultToYear = currentYear;
                var defaultFromYear = currentYear - 4; // 5 năm gần nhất

                var startYear = fromYear ?? defaultFromYear;
                var endYear = toYear ?? defaultToYear;

                if (startYear > endYear)
                {
                    (startYear, endYear) = (endYear, startYear);
                }

                // Giới hạn khoảng năm hợp lệ (2000 đến currentYear + 1)
                if (startYear < 2000)
                {
                    startYear = 2000;
                }

                if (endYear > currentYear + 1)
                {
                    endYear = currentYear + 1;
                }

                // Giới hạn số năm tối đa để tránh query quá lớn (ví dụ 20 năm)
                const int maxYearsRange = 20;
                if (endYear - startYear + 1 > maxYearsRange)
                {
                    return ApiResponse<YearlyRevenueResponse>.BadRequest($"Khoảng thời gian tối đa là {maxYearsRange} năm");
                }

                var rangeStart = DateTimeHelper.StartOfMonthUtc(startYear, 1);
                var rangeEnd = DateTimeHelper.StartOfMonthUtc(endYear + 1, 1); // exclusive

                var rawData = await _payOrderRepository.Query()
                    .Where(o => o.Status == ReportConstants.PaidOrderStatus
                                && o.FlagActive
                                && o.CreateDTime >= rangeStart
                                && o.CreateDTime < rangeEnd)
                    .GroupBy(o => o.CreateDTime.Year)
                    .Select(g => new { Year = g.Key, Total = g.Sum(x => x.TotalAmount) })
                    .ToListAsync(cancellationToken);

                var lookup = rawData.ToDictionary(x => x.Year, x => x.Total);
                var points = new List<YearlyRevenuePoint>();

                for (var yearCursor = startYear; yearCursor <= endYear; yearCursor++)
                {
                    lookup.TryGetValue(yearCursor, out var total);
                    points.Add(new YearlyRevenuePoint
                    {
                        Year = yearCursor,
                        TotalRevenue = total
                    });
                }

                var response = new YearlyRevenueResponse
                {
                    FromYear = startYear,
                    ToYear = endYear,
                    Points = points
                };

                return ApiResponse<YearlyRevenueResponse>.Success(response, $"Lấy biểu đồ doanh thu theo năm từ {startYear} đến {endYear} thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<YearlyRevenueResponse>.InternalServerError($"Lỗi khi lấy biểu đồ doanh thu theo năm: {ex.Message}");
            }
        }

        public async Task<ApiResponse<RegistrationTrendResponse>> GetRegistrationTrendAsync(int months, CancellationToken cancellationToken = default)
        {
            try
            {
                if (months <= 0)
                {
                    return ApiResponse<RegistrationTrendResponse>.BadRequest("months phải lớn hơn 0");
                }

                if (months > ReportConstants.MaxRegistrationTrendMonths)
                {
                    return ApiResponse<RegistrationTrendResponse>.BadRequest($"months tối đa {ReportConstants.MaxRegistrationTrendMonths}");
                }

                var learnerRoleId = await GetLearnerRoleIdAsync(cancellationToken);
                if (string.IsNullOrEmpty(learnerRoleId))
                {
                    return ApiResponse<RegistrationTrendResponse>.BadRequest("Không tìm thấy role Learner");
                }

                var now = DateTime.UtcNow;
                var currentMonthStart = DateTimeHelper.StartOfMonthUtc(now.Year, now.Month);
                var firstMonthStart = currentMonthStart.AddMonths(-(months - 1));
                var rangeEnd = currentMonthStart.AddMonths(1);

                var learnersQuery = from user in _dbContext.Users.AsNoTracking()
                                    join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                                    where userRole.RoleId == learnerRoleId
                                    select new { user.CreateDTime, user.FlagActive };

                var grouped = await learnersQuery
                    .Where(u => u.FlagActive && u.CreateDTime >= firstMonthStart && u.CreateDTime < rangeEnd)
                    .GroupBy(u => new { u.CreateDTime.Year, u.CreateDTime.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                    .ToListAsync(cancellationToken);

                var lookup = grouped.ToDictionary(x => (x.Year, x.Month), x => x.Count);
                var points = new List<RegistrationTrendPoint>();
                for (var cursor = firstMonthStart; cursor < rangeEnd; cursor = cursor.AddMonths(1))
                {
                    lookup.TryGetValue((cursor.Year, cursor.Month), out var count);
                    points.Add(new RegistrationTrendPoint
                    {
                        Year = cursor.Year,
                        Month = cursor.Month,
                        NewLearners = count
                    });
                }

                var response = new RegistrationTrendResponse
                {
                    Points = points
                };

                return ApiResponse<RegistrationTrendResponse>.Success(response, "Lấy biểu đồ học viên mới thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RegistrationTrendResponse>.InternalServerError($"Lỗi khi lấy biểu đồ học viên mới: {ex.Message}");
            }
        }

        public async Task<ApiResponse<YearlyRegistrationTrendResponse>> GetYearlyRegistrationTrendAsync(int? fromYear = null, int? toYear = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var learnerRoleId = await GetLearnerRoleIdAsync(cancellationToken);
                if (string.IsNullOrEmpty(learnerRoleId))
                {
                    return ApiResponse<YearlyRegistrationTrendResponse>.BadRequest("Không tìm thấy role Learner");
                }

                var now = DateTime.UtcNow;
                var currentYear = now.Year;

                var defaultToYear = currentYear;
                var defaultFromYear = currentYear - 4; // 5 năm gần nhất

                var startYear = fromYear ?? defaultFromYear;
                var endYear = toYear ?? defaultToYear;

                if (startYear > endYear)
                {
                    (startYear, endYear) = (endYear, startYear);
                }

                if (startYear < 2000)
                {
                    startYear = 2000;
                }

                if (endYear > currentYear + 1)
                {
                    endYear = currentYear + 1;
                }

                const int maxYearsRange = 20;
                if (endYear - startYear + 1 > maxYearsRange)
                {
                    return ApiResponse<YearlyRegistrationTrendResponse>.BadRequest($"Khoảng thời gian tối đa là {maxYearsRange} năm");
                }

                var rangeStart = DateTimeHelper.StartOfMonthUtc(startYear, 1);
                var rangeEnd = DateTimeHelper.StartOfMonthUtc(endYear + 1, 1);

                var learnersQuery = from user in _dbContext.Users.AsNoTracking()
                                    join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                                    where userRole.RoleId == learnerRoleId
                                          && user.FlagActive
                                          && user.CreateDTime >= rangeStart
                                          && user.CreateDTime < rangeEnd
                                    select new { user.CreateDTime };

                var grouped = await learnersQuery
                    .GroupBy(u => u.CreateDTime.Year)
                    .Select(g => new { Year = g.Key, Count = g.Count() })
                    .ToListAsync(cancellationToken);

                var lookup = grouped.ToDictionary(x => x.Year, x => x.Count);
                var points = new List<YearlyRegistrationPoint>();

                for (var yearCursor = startYear; yearCursor <= endYear; yearCursor++)
                {
                    lookup.TryGetValue(yearCursor, out var count);
                    points.Add(new YearlyRegistrationPoint
                    {
                        Year = yearCursor,
                        NewLearners = count
                    });
                }

                var response = new YearlyRegistrationTrendResponse
                {
                    FromYear = startYear,
                    ToYear = endYear,
                    Points = points
                };

                return ApiResponse<YearlyRegistrationTrendResponse>.Success(response, $"Lấy biểu đồ học viên mới theo năm từ {startYear} đến {endYear} thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<YearlyRegistrationTrendResponse>.InternalServerError($"Lỗi khi lấy biểu đồ học viên mới theo năm: {ex.Message}");
            }
        }

        public async Task<ApiResponse<TopCoursesReportResponse>> GetTopCoursesReportAsync(string type, int topCount = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(type))
                {
                    return ApiResponse<TopCoursesReportResponse>.BadRequest("type là bắt buộc");
                }

                if (topCount <= 0)
                {
                    return ApiResponse<TopCoursesReportResponse>.BadRequest("topCount phải lớn hơn 0");
                }

                if (topCount > ReportConstants.MaxTopCourseReportCount)
                {
                    return ApiResponse<TopCoursesReportResponse>.BadRequest($"topCount tối đa {ReportConstants.MaxTopCourseReportCount}");
                }

                var normalizedType = type.Trim().ToLowerInvariant();
                List<TopCourseMetricItem> items;
                string successMessage;

                if (normalizedType == ReportConstants.TopCourseReportTypeRevenue)
                {
                    items = await _payOrderRepository.Query()
                        .Include(o => o.Course)
                        .Where(o => o.Status == ReportConstants.PaidOrderStatus
                                    && o.FlagActive
                                    && o.Course != null
                                    && o.Course.FlagActive)
                        .GroupBy(o => new
                        {
                            o.CourseID,
                            Title = !string.IsNullOrWhiteSpace(o.CourseTitleSnapshot)
                                ? o.CourseTitleSnapshot
                                : (o.Course!.CourseTitle ?? string.Empty)
                        })
                        .Select(g => new TopCourseMetricItem
                        {
                            CourseId = g.Key.CourseID,
                            CourseTitle = g.Key.Title,
                            TotalRevenue = g.Sum(x => x.TotalAmount),
                            TotalEnrollments = 0
                        })
                        .OrderByDescending(x => x.TotalRevenue)
                        .ThenBy(x => x.CourseTitle)
                        .Take(topCount)
                        .ToListAsync(cancellationToken);

                    successMessage = "Lấy top khóa học theo doanh thu thành công";
                }
                else if (normalizedType == ReportConstants.TopCourseReportTypeEnrollment)
                {
                    items = await _enrollmentRepository.Query()
                        .Include(e => e.Course)
                        .Where(e => e.FlagActive
                                    && e.Course != null
                                    && e.Course.FlagActive)
                        .GroupBy(e => new
                        {
                            e.CourseID,
                            Title = e.Course!.CourseTitle ?? string.Empty
                        })
                        .Select(g => new TopCourseMetricItem
                        {
                            CourseId = g.Key.CourseID,
                            CourseTitle = g.Key.Title,
                            TotalRevenue = 0,
                            TotalEnrollments = g.Count()
                        })
                        .OrderByDescending(x => x.TotalEnrollments)
                        .ThenBy(x => x.CourseTitle)
                        .Take(topCount)
                        .ToListAsync(cancellationToken);

                    successMessage = "Lấy top khóa học theo số lượt đăng ký thành công";
                }
                else
                {
                    return ApiResponse<TopCoursesReportResponse>.BadRequest("type không hợp lệ. Giá trị hợp lệ: revenue hoặc enrollment");
                }

                var response = new TopCoursesReportResponse
                {
                    Type = normalizedType,
                    TopCount = topCount,
                    Items = items
                };

                return ApiResponse<TopCoursesReportResponse>.Success(response, successMessage);
            }
            catch (Exception ex)
            {
                return ApiResponse<TopCoursesReportResponse>.InternalServerError($"Lỗi khi lấy báo cáo top khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CategoryPieReportResponse>> GetCategoryPieReportAsync(string type, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(type))
                {
                    return ApiResponse<CategoryPieReportResponse>.BadRequest("type là bắt buộc");
                }

                var normalizedType = type.Trim().ToLowerInvariant();
                List<CategoryPieSegment> items;

                if (normalizedType == ReportConstants.TopCourseReportTypeRevenue)
                {
                    items = await _payOrderRepository.Query()
                        .Include(o => o.Course!)
                            .ThenInclude(c => c.Category)
                        .Where(o => o.Status == ReportConstants.PaidOrderStatus
                                    && o.FlagActive
                                    && o.Course != null
                                    && o.Course.FlagActive)
                        .GroupBy(o => new
                        {
                            CategoryId = (long?)o.Course!.CategoryID,
                            CategoryName = o.Course.Category != null && !string.IsNullOrWhiteSpace(o.Course.Category.CategoryName)
                                ? o.Course.Category.CategoryName
                                : ReportConstants.UncategorizedCategoryName
                        })
                        .Select(g => new CategoryPieSegment
                        {
                            CategoryId = g.Key.CategoryId,
                            CategoryName = g.Key.CategoryName,
                            TotalRevenue = g.Sum(x => x.TotalAmount),
                            TotalEnrollments = 0
                        })
                        .OrderByDescending(x => x.TotalRevenue)
                        .ToListAsync(cancellationToken);
                }
                else if (normalizedType == ReportConstants.TopCourseReportTypeEnrollment)
                {
                    items = await _enrollmentRepository.Query()
                        .Include(e => e.Course!)
                            .ThenInclude(c => c.Category)
                        .Where(e => e.FlagActive
                                    && e.Course != null
                                    && e.Course.FlagActive)
                        .GroupBy(e => new
                        {
                            CategoryId = (long?)e.Course!.CategoryID,
                            CategoryName = e.Course.Category != null && !string.IsNullOrWhiteSpace(e.Course.Category.CategoryName)
                                ? e.Course.Category.CategoryName
                                : ReportConstants.UncategorizedCategoryName
                        })
                        .Select(g => new CategoryPieSegment
                        {
                            CategoryId = g.Key.CategoryId,
                            CategoryName = g.Key.CategoryName,
                            TotalRevenue = 0,
                            TotalEnrollments = g.Count()
                        })
                        .OrderByDescending(x => x.TotalEnrollments)
                        .ToListAsync(cancellationToken);
                }
                else
                {
                    return ApiResponse<CategoryPieReportResponse>.BadRequest("type không hợp lệ. Giá trị hợp lệ: revenue hoặc enrollment");
                }

                double totalValue = normalizedType == ReportConstants.TopCourseReportTypeRevenue
                    ? items.Sum(i => (double)i.TotalRevenue)
                    : items.Sum(i => (double)i.TotalEnrollments);

                if (totalValue > 0)
                {
                    foreach (var item in items)
                    {
                        var value = normalizedType == ReportConstants.TopCourseReportTypeRevenue
                            ? item.TotalRevenue
                            : item.TotalEnrollments;
                        item.Percentage = Math.Round(value / totalValue * 100, 2);
                    }
                }

                var response = new CategoryPieReportResponse
                {
                    Type = normalizedType,
                    Items = items,
                    TotalValue = totalValue
                };

                return ApiResponse<CategoryPieReportResponse>.Success(response, "Lấy biểu đồ danh mục thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CategoryPieReportResponse>.InternalServerError($"Lỗi khi lấy biểu đồ danh mục: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<CategoryTopAuthorItem>>> GetTopAuthorsByCategoryAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var courseInfos = await _dbContext.Mst_Courses.AsNoTracking()
                    .Where(c => c.FlagActive)
                    .Select(c => new CourseAuthorInfo
                    {
                        CourseId = c.CourseID,
                        CategoryId = (long?)c.CategoryID,
                        CategoryName = c.Category != null && !string.IsNullOrWhiteSpace(c.Category.CategoryName)
                            ? c.Category.CategoryName
                            : ReportConstants.UncategorizedCategoryName,
                        AuthorId = c.CreateBy
                    })
                    .ToListAsync(cancellationToken);

                if (!courseInfos.Any())
                {
                    return ApiResponse<List<CategoryTopAuthorItem>>.Success(new List<CategoryTopAuthorItem>(), "Không có khóa học nào");
                }

                var courseIds = courseInfos.Select(ci => ci.CourseId).Distinct().ToList();

                var enrollmentByCourse = await _dbContext.Stu_CourseEnrollments.AsNoTracking()
                    .Where(e => e.FlagActive && courseIds.Contains(e.CourseID))
                    .GroupBy(e => e.CourseID)
                    .Select(g => new { CourseId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.CourseId, x => x.Count, cancellationToken);

                var ratingByCourse = await _dbContext.Stu_CourseRatings.AsNoTracking()
                    .Where(r => r.FlagActive && courseIds.Contains(r.CourseID))
                    .GroupBy(r => r.CourseID)
                    .Select(g => new
                    {
                        CourseId = g.Key,
                        Average = g.Average(x => x.Rating),
                        Count = g.Count()
                    })
                    .ToDictionaryAsync(x => x.CourseId, x => (Average: x.Average, Count: x.Count), cancellationToken);

                var groupedByCategoryAuthor = courseInfos
                    .GroupBy(ci => new { ci.CategoryId, ci.CategoryName, ci.AuthorId });

                var candidates = new List<CategoryAuthorScore>();

                foreach (var group in groupedByCategoryAuthor)
                {
                    var totalCourses = group.Count();
                    var totalEnrollments = 0;
                    var totalRatingCount = 0;
                    var weightedRatingSum = 0d;

                    foreach (var course in group)
                    {
                        if (enrollmentByCourse.TryGetValue(course.CourseId, out var enrollCount))
                        {
                            totalEnrollments += enrollCount;
                        }

                        if (ratingByCourse.TryGetValue(course.CourseId, out var ratingStat))
                        {
                            weightedRatingSum += ratingStat.Average * ratingStat.Count;
                            totalRatingCount += ratingStat.Count;
                        }
                    }

                    var averageRating = totalRatingCount > 0
                        ? Math.Round(weightedRatingSum / totalRatingCount, 2)
                        : 0;

                    var score = CalculateAuthorScore(averageRating, totalRatingCount, totalEnrollments, totalCourses);

                    candidates.Add(new CategoryAuthorScore
                    {
                        CategoryId = group.Key.CategoryId,
                        CategoryName = group.Key.CategoryName,
                        AuthorId = group.Key.AuthorId ?? string.Empty,
                        AverageRating = averageRating,
                        RatingCount = totalRatingCount,
                        TotalEnrollments = totalEnrollments,
                        TotalCourses = totalCourses,
                        Score = score
                    });
                }

                if (!candidates.Any())
                {
                    return ApiResponse<List<CategoryTopAuthorItem>>.Success(new List<CategoryTopAuthorItem>(), "Không có dữ liệu");
                }

                var topCandidates = candidates
                    .GroupBy(c => new { c.CategoryId, c.CategoryName })
                    .Select(g => g
                        .OrderByDescending(c => c.Score)
                        .ThenByDescending(c => c.TotalEnrollments)
                        .ThenByDescending(c => c.TotalCourses)
                        .First())
                    .ToList();

                var authorIds = topCandidates.Select(c => c.AuthorId).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
                var authorNames = await _dbContext.Users.AsNoTracking()
                    .Where(u => authorIds.Contains(u.Id))
                    .Select(u => new { u.Id, u.FirstName, u.LastName, u.UserName })
                    .ToDictionaryAsync(
                        u => u.Id,
                        u => BuildUserDisplayName(u.FirstName, u.LastName, u.UserName),
                        cancellationToken);

                var resultItems = topCandidates
                    .Select(c => new CategoryTopAuthorItem
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName,
                        AuthorId = c.AuthorId,
                        AuthorName = authorNames.TryGetValue(c.AuthorId, out var name) ? name : "Không xác định",
                        TotalEnrollments = c.TotalEnrollments,
                        TotalCourses = c.TotalCourses,
                        AverageRating = c.AverageRating
                    })
                    .OrderByDescending(item => item.TotalEnrollments)
                    .ThenByDescending(item => item.TotalCourses)
                    .ToList();

                return ApiResponse<List<CategoryTopAuthorItem>>.Success(resultItems, "Lấy top tác giả theo danh mục thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CategoryTopAuthorItem>>.InternalServerError($"Lỗi khi lấy top tác giả theo danh mục: {ex.Message}");
            }
        }

        private static double CalculateAuthorScore(double averageRating, int ratingCount, int totalEnrollments, int totalCourses)
        {
            var ratingComponent = 0.5 * averageRating * Math.Log(1 + ratingCount);
            var enrollmentComponent = 0.3 * totalEnrollments;
            var courseComponent = 0.2 * totalCourses;
            return ratingComponent + enrollmentComponent + courseComponent;
        }

        private static string BuildUserDisplayName(string? firstName, string? lastName, string? userName)
        {
            var parts = new[] { firstName, lastName }
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            if (parts.Any())
            {
                return string.Join(" ", parts);
            }

            return string.IsNullOrWhiteSpace(userName) ? "Không xác định" : userName;
        }


        private ManagerMetricCard BuildMetricCard(double current, double previous)
        {
            return new ManagerMetricCard
            {
                CurrentValue = Math.Round(current, 2),
                PreviousValue = Math.Round(previous, 2),
                PercentageChange = MathHelper.CalculatePercentageChange(current, previous)
            };
        }

        private async Task<long> SumRevenueAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
        {
            return await _payOrderRepository.Query()
                .Where(o => o.Status == ReportConstants.PaidOrderStatus
                            && o.FlagActive
                            && o.CreateDTime >= fromUtc
                            && o.CreateDTime < toUtc)
                .Select(o => (long?)o.TotalAmount)
                .SumAsync(cancellationToken) ?? 0;
        }

        private async Task<int> CountEnrollmentsBetweenAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
        {
            return await _enrollmentRepository.Query()
                .Where(e => e.FlagActive
                            && e.CreateDTime >= fromUtc
                            && e.CreateDTime < toUtc)
                .CountAsync(cancellationToken);
        }

        private async Task<int> CountLearnersCreatedBetweenAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
        {
            var learnerRoleId = await GetLearnerRoleIdAsync(cancellationToken);
            if (string.IsNullOrEmpty(learnerRoleId))
            {
                return 0;
            }

            return await (from user in _dbContext.Users.AsNoTracking()
                          join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                          where userRole.RoleId == learnerRoleId
                                && user.FlagActive
                                && user.CreateDTime >= fromUtc
                                && user.CreateDTime < toUtc
                          select user.Id)
                          .CountAsync(cancellationToken);
        }

        private Task<int> CountInactiveUsersAsync(CancellationToken cancellationToken)
        {
            return _dbContext.Users.AsNoTracking().CountAsync(u => !u.FlagActive, cancellationToken);
        }

        private Task<int> CountInactiveUsersAsOfAsync(DateTime asOfUtc, CancellationToken cancellationToken)
        {
            return _dbContext.Users.AsNoTracking().CountAsync(u => u.FlagActive && u.CreateDTime < asOfUtc, cancellationToken);
        }

        private async Task<string?> GetLearnerRoleIdAsync(CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(_cachedLearnerRoleId))
            {
                return _cachedLearnerRoleId;
            }

            var role = await _dbContext.Roles.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Name == ReportConstants.LearnerRoleName, cancellationToken);

            _cachedLearnerRoleId = role?.Id;
            return _cachedLearnerRoleId;
        }

        private async Task<LearnerProgressContext> BuildLearnerProgressContextAsync(string userId, List<long> courseIds, CancellationToken cancellationToken)
        {
            var context = new LearnerProgressContext();
            var distinctCourseIds = courseIds.Distinct().ToList();
            if (!distinctCourseIds.Any())
            {
                return context;
            }

            void EnsureCourseEntry(long courseId)
            {
                if (!context.CompletionPercentages.ContainsKey(courseId))
                {
                    context.CompletionPercentages[courseId] = 0;
                }
            }

            var modules = await _courseModuleRepository.FindAsync(
                m => distinctCourseIds.Contains(m.CourseID) && m.FlagActive,
                cancellationToken);
            if (!modules.Any())
            {
                distinctCourseIds.ForEach(EnsureCourseEntry);
                return context;
            }

            var moduleIds = modules.Select(m => m.CourseModuleID).ToList();
            var lessons = moduleIds.Any()
                ? await _lessonRepository.FindAsync(l => moduleIds.Contains(l.ModuleID) && l.FlagActive, cancellationToken)
                : new List<Mst_Lesson>();
            if (!lessons.Any())
            {
                distinctCourseIds.ForEach(EnsureCourseEntry);
                return context;
            }

            var lessonIds = lessons.Select(l => l.LessonID).ToList();
            var lessonParts = lessonIds.Any()
                ? await _lessonPartRepository.FindAsync(lp => lessonIds.Contains(lp.LessonId) && lp.FlagActive, cancellationToken)
                : new List<Cor_LessonPart>();
            if (!lessonParts.Any())
            {
                distinctCourseIds.ForEach(EnsureCourseEntry);
                return context;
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
                ? await _lessonPartVideoRepository.FindAsync(x => videoLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartVideo>();
            var lessonPartTheories = theoryLessonPartIds.Any()
                ? await _lessonPartTheoryRepository.FindAsync(x => theoryLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartTheory>();
            var lessonPartQuizzes = quizLessonPartIds.Any()
                ? await _lessonPartQuizRepository.FindAsync(x => quizLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartQuiz>();
            var lessonPartCodes = codeLessonPartIds.Any()
                ? await _lessonPartCodeRepository.FindAsync(x => codeLessonPartIds.Contains(x.LessonPartId) && x.FlagActive, cancellationToken)
                : new List<Cor_LessonPartCode>();

            var lessonPartVideoIds = lessonPartVideos.Select(lpv => lpv.LessonPartVideoId).ToList();
            var videoProgresses = lessonPartVideoIds.Any()
                ? await _videoProgressRepository.FindAsync(
                    x => x.UserId == userId && lessonPartVideoIds.Contains(x.LessonPartVideoId) && x.FlagActive,
                    cancellationToken)
                : new List<Stu_VideoProgress>();

            var latestVideoProgress = videoProgresses
                .GroupBy(vp => vp.LessonPartVideoId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(p => p.CreateDTime).First());

            var completedVideoIds = latestVideoProgress
                .Where(kvp => kvp.Value.Completed)
                .Select(kvp => kvp.Key)
                .ToHashSet();

            var completedVideoLessonPartIds = lessonPartVideos
                .Where(lpv => completedVideoIds.Contains(lpv.LessonPartVideoId))
                .Select(lpv => lpv.LessonPartId)
                .ToHashSet();

            var watchedSeconds = latestVideoProgress.Values.Sum(progress =>
            {
                var duration = progress.DurationSeconds > 0 ? progress.DurationSeconds : progress.PositionSeconds;
                if (duration <= 0) duration = progress.PositionSeconds;
                var clamped = Math.Min(progress.PositionSeconds, duration);
                return Math.Max(0, clamped);
            });
            context.TotalLearningSeconds = watchedSeconds;

            var theoryCompletionIds = lessonPartTheories.Select(lpt => lpt.LessonPartTheoryId).ToList();
            var theoryCompletions = theoryCompletionIds.Any()
                ? await _theoryCompletionRepository.FindAsync(
                    x => x.UserId == userId && theoryCompletionIds.Contains(x.LessonPartTheoryId) && x.IsCompleted && x.FlagActive,
                    cancellationToken)
                : new List<Stu_TheoryCompletion>();
            var completedTheoryIds = theoryCompletions.Select(tc => tc.LessonPartTheoryId).ToHashSet();
            var completedTheoryLessonPartIds = lessonPartTheories
                .Where(lpt => completedTheoryIds.Contains(lpt.LessonPartTheoryId))
                .Select(lpt => lpt.LessonPartId)
                .ToHashSet();

            var quizIds = lessonPartQuizzes.Select(lpq => lpq.LessonPartQuizId).ToList();
            var quizResults = quizIds.Any()
                ? await _quizResultRepository.FindAsync(
                    x => x.UserId == userId && quizIds.Contains(x.LessonPartQuizId) && x.IsCorrect && x.FlagActive,
                    cancellationToken)
                : new List<Stu_QuizResult>();
            var completedQuizIds = quizResults.Select(qr => qr.LessonPartQuizId).ToHashSet();
            var completedQuizLessonPartIds = lessonPartQuizzes
                .Where(lpq => completedQuizIds.Contains(lpq.LessonPartQuizId))
                .Select(lpq => lpq.LessonPartId)
                .ToHashSet();

            var codeIds = lessonPartCodes.Select(lpc => lpc.LessonPartCodeId).ToList();
            var codeSubmissions = codeIds.Any()
                ? await _codeSubmissionRepository.FindAsync(
                    x => x.UserId == userId && codeIds.Contains(x.LessonPartCodeId) && x.IsSuccess && x.FlagActive,
                    cancellationToken)
                : new List<Stu_CodeSubmission>();
            var completedCodeIds = codeSubmissions.Select(cs => cs.LessonPartCodeId).ToHashSet();
            var completedCodeLessonPartIds = lessonPartCodes
                .Where(lpc => completedCodeIds.Contains(lpc.LessonPartCodeId))
                .Select(lpc => lpc.LessonPartId)
                .ToHashSet();

            foreach (var courseId in distinctCourseIds)
            {
                if (!lessonPartsByCourse.TryGetValue(courseId, out var courseLessonParts) || courseLessonParts.Count == 0)
                {
                    context.CompletionPercentages[courseId] = 0;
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

                context.CompletionPercentages[courseId] = completionPercentage;
                if (completionPercentage >= ReportConstants.LearnerCompletionThreshold)
                {
                    context.CompletedCourseIds.Add(courseId);
                }
            }

            foreach (var courseId in distinctCourseIds)
            {
                EnsureCourseEntry(courseId);
            }

            return context;
        }

        public async Task<ApiResponse<InstructorDashboardResponse>> GetInstructorDashboardAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();
                if (string.IsNullOrWhiteSpace(currentUserId))
                {
                    return ApiResponse<InstructorDashboardResponse>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                // Get all courses created by this instructor
                var allCourses = await (await _courseRepository.Query())
                    .Where(c => c.CreateBy == currentUserId && c.FlagActive)
                    .ToListAsync(cancellationToken);

                var totalCoursesCreated = allCourses.Count;
                var totalCoursesPending = allCourses.Count(c => c.Status == Mst_Course.CourseStatus.Pending);
                var totalCoursesPublished = allCourses.Count(c => c.Status == Mst_Course.CourseStatus.Published);
                var totalCoursesRejected = allCourses.Count(c => !string.IsNullOrEmpty(c.RejectBy));

                var response = new InstructorDashboardResponse
                {
                    UserId = currentUserId,
                    TotalCoursesCreated = totalCoursesCreated,
                    TotalCoursesPending = totalCoursesPending,
                    TotalCoursesPublished = totalCoursesPublished,
                    TotalCoursesRejected = totalCoursesRejected
                };

                return ApiResponse<InstructorDashboardResponse>.Success(response, "Lấy dashboard instructor thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<InstructorDashboardResponse>.InternalServerError($"Lỗi khi lấy dashboard instructor: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CourseEnrollmentTrendResponse>> GetCourseEnrollmentTrendAsync(int year, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();
                if (string.IsNullOrWhiteSpace(currentUserId))
                {
                    return ApiResponse<CourseEnrollmentTrendResponse>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                // Validate year - if not provided or invalid, use current year
                var now = DateTime.UtcNow;
                var targetYear = year > 0 ? year : now.Year;
                
                // Validate year range (reasonable range: 2000 to current year + 1)
                if (targetYear < 2000 || targetYear > now.Year + 1)
                {
                    return ApiResponse<CourseEnrollmentTrendResponse>.BadRequest($"Năm không hợp lệ. Năm phải từ 2000 đến {now.Year + 1}");
                }

                // Get all course IDs created by this instructor
                var instructorCourseIds = await (await _courseRepository.Query())
                    .Where(c => c.CreateBy == currentUserId && c.FlagActive)
                    .Select(c => c.CourseID)
                    .ToListAsync(cancellationToken);

                if (!instructorCourseIds.Any())
                {
                    // No courses, return empty response
                    var emptyResponse = new CourseEnrollmentTrendResponse
                    {
                        Points = new List<CourseEnrollmentTrendPoint>()
                    };
                    return ApiResponse<CourseEnrollmentTrendResponse>.Success(emptyResponse, "Instructor chưa tạo khóa học nào");
                }

                // Get enrollments for instructor's courses in the specified year
                var yearStart = DateTimeHelper.StartOfMonthUtc(targetYear, 1); // January 1st of the year
                var yearEnd = yearStart.AddYears(1); // January 1st of next year (exclusive)

                var enrollmentsQuery = await _enrollmentRepository.Query()
                    .Where(e => instructorCourseIds.Contains(e.CourseID) 
                                && e.FlagActive 
                                && e.CreateDTime >= yearStart 
                                && e.CreateDTime < yearEnd)
                    .Select(e => new { e.CreateDTime })
                    .ToListAsync(cancellationToken);

                var grouped = enrollmentsQuery
                    .GroupBy(e => new { e.CreateDTime.Year, e.CreateDTime.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                    .ToList();

                var lookup = grouped.ToDictionary(x => (x.Year, x.Month), x => x.Count);
                var points = new List<CourseEnrollmentTrendPoint>();
                
                // Generate all 12 months of the year
                for (var month = 1; month <= 12; month++)
                {
                    var monthStart = DateTimeHelper.StartOfMonthUtc(targetYear, month);
                    lookup.TryGetValue((targetYear, month), out var count);
                    points.Add(new CourseEnrollmentTrendPoint
                    {
                        Year = targetYear,
                        Month = month,
                        EnrollmentCount = count
                    });
                }

                var response = new CourseEnrollmentTrendResponse
                {
                    Points = points
                };

                return ApiResponse<CourseEnrollmentTrendResponse>.Success(response, $"Lấy thống kê đăng ký khóa học theo tháng năm {targetYear} thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CourseEnrollmentTrendResponse>.InternalServerError($"Lỗi khi lấy thống kê đăng ký khóa học: {ex.Message}");
            }
        }

        public async Task<ApiResponse<HRDashboardResponse>> GetHRDashboardAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;
                var thirtyDaysAgo = now.AddDays(-30);

                // Get total users
                var totalUsers = await _dbContext.Users.AsNoTracking()
                    .CountAsync(cancellationToken);

                // Get active users from SignalR (real-time)
                var signalRActiveUserIds = _activeUserService.GetActiveUserIds();
                
                // Active users chỉ tính theo tín hiệu SignalR
                var activeUsers = await _dbContext.Users.AsNoTracking()
                    .Where(u => signalRActiveUserIds.Contains(u.Id))
                    .CountAsync(cancellationToken);

                // Get inactive users: FlagActive = false
                var inactiveUsers = await _dbContext.Users.AsNoTracking()
                    .CountAsync(u => !u.FlagActive, cancellationToken);

                // Get Instructor and Moderator role IDs
                var instructorRoleId = await GetRoleIdByNameAsync("Instructor", cancellationToken);
                var moderatorRoleId = await GetRoleIdByNameAsync("Moderator", cancellationToken);

                // Get total instructors
                var totalInstructors = 0;
                if (!string.IsNullOrEmpty(instructorRoleId))
                {
                    totalInstructors = await (from user in _dbContext.Users.AsNoTracking()
                                              join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                                              where userRole.RoleId == instructorRoleId && user.FlagActive
                                              select user.Id)
                                              .CountAsync(cancellationToken);
                }

                // Get total moderators
                var totalModerators = 0;
                if (!string.IsNullOrEmpty(moderatorRoleId))
                {
                    totalModerators = await (from user in _dbContext.Users.AsNoTracking()
                                             join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                                             where userRole.RoleId == moderatorRoleId && user.FlagActive
                                             select user.Id)
                                             .CountAsync(cancellationToken);
                }

                var response = new HRDashboardResponse
                {
                    TotalUsers = totalUsers,
                    TotalActiveUsers = activeUsers,
                    TotalInactiveUsers = inactiveUsers,
                    TotalInstructors = totalInstructors,
                    TotalModerators = totalModerators
                };

                return ApiResponse<HRDashboardResponse>.Success(response, "Lấy dashboard HR thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<HRDashboardResponse>.InternalServerError($"Lỗi khi lấy dashboard HR: {ex.Message}");
            }
        }

        private async Task<string?> GetRoleIdByNameAsync(string roleName, CancellationToken cancellationToken)
        {
            var role = await _dbContext.Roles.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
            return role?.Id;
        }

        public async Task<ApiResponse<RoleRegistrationByMonthResponse>> GetRoleRegistrationByMonthAsync(int? year = null, int? month = null, string? roleName = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var now = DateTime.UtcNow;
                var targetYear = year ?? now.Year;
                var targetMonth = month ?? now.Month;

                // Validate year and month
                if (targetYear < 2000 || targetYear > now.Year + 1)
                {
                    return ApiResponse<RoleRegistrationByMonthResponse>.BadRequest($"Năm không hợp lệ. Năm phải từ 2000 đến {now.Year + 1}");
                }

                if (targetMonth < 1 || targetMonth > 12)
                {
                    return ApiResponse<RoleRegistrationByMonthResponse>.BadRequest("Tháng phải từ 1 đến 12");
                }

                // Calculate month start and end
                var monthStart = DateTimeHelper.StartOfMonthUtc(targetYear, targetMonth);
                var monthEnd = monthStart.AddMonths(1); // Exclusive end

                // Get all roles (filter by roleName if provided)
                var rolesQuery = _dbContext.Roles.AsNoTracking().Where(r => r.FlagActive);
                if (!string.IsNullOrWhiteSpace(roleName))
                {
                    rolesQuery = rolesQuery.Where(r => r.Name == roleName);
                }
                var roles = await rolesQuery.ToListAsync(cancellationToken);

                if (!roles.Any())
                {
                    var emptyResponse = new RoleRegistrationByMonthResponse
                    {
                        Year = targetYear,
                        Month = targetMonth,
                        RoleStatistics = new List<RoleRegistrationStatistic>()
                    };
                    return ApiResponse<RoleRegistrationByMonthResponse>.Success(emptyResponse, "Không tìm thấy role nào");
                }

                var roleIds = roles.Select(r => r.Id).ToList();
                var roleLookup = roles.ToDictionary(r => r.Id, r => r.Name);

                // Get registrations in the specified month grouped by role
                var registrationsInMonth = await (from user in _dbContext.Users.AsNoTracking()
                                                   join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                                                   where roleIds.Contains(userRole.RoleId)
                                                         && user.FlagActive
                                                         && user.CreateDTime >= monthStart
                                                         && user.CreateDTime < monthEnd
                                                   group user by userRole.RoleId into g
                                                   select new { RoleId = g.Key, Count = g.Count() })
                                                   .ToListAsync(cancellationToken);

                // Get total registrations (all time) grouped by role
                var totalRegistrations = await (from user in _dbContext.Users.AsNoTracking()
                                                join userRole in _dbContext.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                                                where roleIds.Contains(userRole.RoleId)
                                                      && user.FlagActive
                                                group user by userRole.RoleId into g
                                                select new { RoleId = g.Key, Count = g.Count() })
                                                .ToListAsync(cancellationToken);

                var registrationInMonthLookup = registrationsInMonth.ToDictionary(x => x.RoleId, x => x.Count);
                var totalRegistrationLookup = totalRegistrations.ToDictionary(x => x.RoleId, x => x.Count);

                var roleStatistics = roles.Select(role => new RoleRegistrationStatistic
                {
                    RoleId = role.Id,
                    RoleName = role.Name ?? string.Empty,
                    RegistrationCountInMonth = registrationInMonthLookup.TryGetValue(role.Id, out var monthCount) ? monthCount : 0,
                    TotalRegistrationCount = totalRegistrationLookup.TryGetValue(role.Id, out var totalCount) ? totalCount : 0
                }).OrderByDescending(r => r.RegistrationCountInMonth)
                  .ThenBy(r => r.RoleName)
                  .ToList();

                var response = new RoleRegistrationByMonthResponse
                {
                    Year = targetYear,
                    Month = targetMonth,
                    RoleStatistics = roleStatistics
                };

                return ApiResponse<RoleRegistrationByMonthResponse>.Success(response, $"Lấy thống kê đăng ký theo role tháng {targetMonth}/{targetYear} thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RoleRegistrationByMonthResponse>.InternalServerError($"Lỗi khi lấy thống kê đăng ký theo role: {ex.Message}");
            }
        }

        public async Task<ApiResponse<TopEnrolledCoursesResponse>> GetTopEnrolledCoursesAsync(int topCount = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();
                if (string.IsNullOrWhiteSpace(currentUserId))
                {
                    return ApiResponse<TopEnrolledCoursesResponse>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                // Validate topCount
                if (topCount <= 0)
                {
                    return ApiResponse<TopEnrolledCoursesResponse>.BadRequest("Số lượng khóa học phải lớn hơn 0");
                }

                if (topCount > 100)
                {
                    return ApiResponse<TopEnrolledCoursesResponse>.BadRequest("Số lượng khóa học tối đa là 100");
                }

                // Get all courses created by this instructor
                var courseQuery = await _courseRepository.Query();
                var instructorCourses = await courseQuery
                    .Where(c => c.CreateBy == currentUserId && c.FlagActive)
                    .Select(c => new
                    {
                        c.CourseID,
                        c.CourseTitle,
                        c.ImageUrl,
                        LevelName = c.Level != null ? c.Level.LevelName : string.Empty,
                        CategoryName = c.Category != null ? c.Category.CategoryName : string.Empty
                    })
                    .ToListAsync(cancellationToken);

                if (!instructorCourses.Any())
                {
                    var emptyResponse = new TopEnrolledCoursesResponse
                    {
                        UserId = currentUserId,
                        TopCount = topCount,
                        Courses = new List<TopEnrolledCourseItem>(),
                        TotalCourses = 0
                    };
                    return ApiResponse<TopEnrolledCoursesResponse>.Success(emptyResponse, "Instructor chưa tạo khóa học nào");
                }

                var courseIds = instructorCourses.Select(c => c.CourseID).ToList();
                // Get enrollment counts for each course
                var enrollmentCounts = await _enrollmentRepository.Query()
                    .Where(e => courseIds.Contains(e.CourseID) && e.FlagActive)
                    .GroupBy(e => e.CourseID)
                    .Select(g => new { CourseId = g.Key, EnrollmentCount = g.Count() })
                    .ToListAsync(cancellationToken);

                // Create list of courses with enrollment counts
                var coursesWithEnrollments = instructorCourses.Select(course =>
                {
                    var enrollmentCount = enrollmentCounts.FirstOrDefault(e => e.CourseId == course.CourseID)?.EnrollmentCount ?? 0;
                    return new TopEnrolledCourseItem
                    {
                        CourseId = course.CourseID,
                        CourseTitle = course.CourseTitle,
                        EnrollmentCount = enrollmentCount,
                        CourseImageUrl = course.ImageUrl ?? string.Empty,
                        LevelName = course.LevelName,
                        CategoryName = course.CategoryName
                    };
                })
                .OrderByDescending(c => c.EnrollmentCount)
                .ThenBy(c => c.CourseTitle)
                .Take(topCount)
                .ToList();

                var response = new TopEnrolledCoursesResponse
                {
                    UserId = currentUserId,
                    TopCount = topCount,
                    Courses = coursesWithEnrollments,
                    TotalCourses = instructorCourses.Count
                };

                return ApiResponse<TopEnrolledCoursesResponse>.Success(response, $"Lấy top {topCount} khóa học được đăng ký nhiều nhất thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<TopEnrolledCoursesResponse>.InternalServerError($"Lỗi khi lấy top khóa học được đăng ký nhiều nhất: {ex.Message}");
            }
        }

        public async Task<ApiResponse<InstructorRevenueStatisticsResponse>> GetInstructorRevenueStatisticsAsync(string fromDate, string toDate, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();
                if (string.IsNullOrWhiteSpace(currentUserId))
                {
                    return ApiResponse<InstructorRevenueStatisticsResponse>.Unauthorized("Không xác định được người dùng hiện tại");
                }

                if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                {
                    return ApiResponse<InstructorRevenueStatisticsResponse>.BadRequest("fromDate và toDate là bắt buộc");
                }

                // Parse string to DateTime (format: yyyy-MM-dd)
                if (!DateTime.TryParseExact(fromDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var parsedFromDate))
                {
                    return ApiResponse<InstructorRevenueStatisticsResponse>.BadRequest("fromDate phải có định dạng yyyy-MM-dd");
                }

                if (!DateTime.TryParseExact(toDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var parsedToDate))
                {
                    return ApiResponse<InstructorRevenueStatisticsResponse>.BadRequest("toDate phải có định dạng yyyy-MM-dd");
                }

                // Convert to UTC
                var normalizedFrom = DateTimeHelper.NormalizeToUtc(parsedFromDate);
                var normalizedTo = DateTimeHelper.NormalizeToUtc(parsedToDate);

                if (normalizedTo < normalizedFrom)
                {
                    (normalizedFrom, normalizedTo) = (normalizedTo, normalizedFrom);
                }

                var startDate = DateTimeHelper.StartOfDayUtc(normalizedFrom);
                var endDate = DateTimeHelper.StartOfDayUtc(normalizedTo).AddDays(1).AddTicks(-1); // End of day

                // Validate pagination
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                // Get orders query for instructor's courses (chỉ lấy orders đã thanh toán thành công)
                var ordersQuery = _payOrderRepository.Query()
                    .Include(o => o.Course)
                    .Where(o => o.Course != null 
                                && o.Course.FlagActive
                                && o.FlagActive
                                && o.Status == "Paid"
                                && o.CreateDTime >= startDate
                                && o.CreateDTime <= endDate)
                    .OrderBy(o => o.OrderCode);

                // Get total count
                var totalCount = await ordersQuery.CountAsync(cancellationToken);

                if (totalCount == 0)
                {
                    var emptyResponse = new InstructorRevenueStatisticsResponse
                    {
                        UserId = currentUserId,
                        FromDate = startDate,
                        ToDate = endDate,
                        RevenueItems = new List<InstructorRevenueItem>(),
                        TotalCount = 0,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                    return ApiResponse<InstructorRevenueStatisticsResponse>.Success(emptyResponse, "Không có đơn hàng nào trong khoảng thời gian này");
                }

                // Apply pagination
                var skip = (pageNumber - 1) * pageSize;
                var orders = await ordersQuery
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                // Get user IDs for learners and instructors
                var learnerIds = orders.Select(o => o.UserId).Distinct().ToList();
                var instructorIds = orders.Select(o => o.Course!.CreateBy).Distinct().ToList();
                var allUserIds = learnerIds.Union(instructorIds).Distinct().ToList();

                // Get user names
                var users = await _dbContext.Users.AsNoTracking()
                    .Where(u => allUserIds.Contains(u.Id))
                    .Select(u => new { u.Id, u.FirstName, u.LastName, u.UserName })
                    .ToListAsync(cancellationToken);

                var userNames = users.ToDictionary(
                    u => u.Id,
                    u => string.Join(" ", new[] { u.FirstName, u.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)).DefaultIfEmpty(u.UserName ?? string.Empty))
                );

                // Build revenue items
                var revenueItems = new List<InstructorRevenueItem>();
                foreach (var order in orders)
                {
                    var course = order.Course;
                    if (course == null) continue;

                    var salePrice = order.TotalAmount;
                    var platformFee = (long)(salePrice * 0.3m);
                    var instructorFee = salePrice - platformFee;

                    var learnerName = userNames.TryGetValue(order.UserId, out var ln) ? ln : string.Empty;
                    var instructorName = userNames.TryGetValue(course.CreateBy, out var inName) ? inName : string.Empty;

                    revenueItems.Add(new InstructorRevenueItem
                    {
                        OrderNo = order.OrderCode,
                        Date = order.CreateDTime,
                        CourseName = order.CourseTitleSnapshot ?? course.CourseTitle ?? string.Empty,
                        InstructorName = instructorName,
                        LearnerName = learnerName,
                        SalePrice = salePrice,
                        PlatformFee = platformFee,
                        InstructorFee = instructorFee,
                        StatusOrder = order.Status
                    });
                }

                // Get all orders for totals (not paginated) - chỉ lấy orders đã thanh toán thành công
                var allOrders = await _payOrderRepository.Query()
                    .Include(o => o.Course)
                    .Where(o => o.Course != null 
                                && o.Course.FlagActive
                                && o.FlagActive
                                && o.Status == "Paid"
                                && o.CreateDTime >= startDate
                                && o.CreateDTime <= endDate)
                    .ToListAsync(cancellationToken);

                // Calculate totals from all orders (not just current page)
                var allTotalSalePrice = allOrders.Sum(o => o.TotalAmount);
                var allTotalPlatformFee = allOrders.Sum(o => (long)(o.TotalAmount * 0.3m));
                var allTotalInstructorFee = allOrders.Sum(o => o.TotalAmount - (long)(o.TotalAmount * 0.3m));

                var response = new InstructorRevenueStatisticsResponse
                {
                    UserId = currentUserId,
                    FromDate = startDate,
                    ToDate = endDate,
                    RevenueItems = revenueItems,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    AllTotalSalePrice = allTotalSalePrice,
                    AllTotalPlatformFee = allTotalPlatformFee,
                    AllTotalInstructorFee = allTotalInstructorFee
                };

                return ApiResponse<InstructorRevenueStatisticsResponse>.Success(response, "Lấy thống kê doanh thu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<InstructorRevenueStatisticsResponse>.InternalServerError($"Lỗi khi lấy thống kê doanh thu: {ex.Message}");
            }
        }

        public async Task<byte[]> ExportInstructorRevenueExcelAsync(string fromDate, string toDate, CancellationToken cancellationToken = default)
        {
            // Get all data without pagination for export
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                throw new UnauthorizedAccessException("Không xác định được người dùng hiện tại");
            }

            if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
            {
                throw new ArgumentException("fromDate và toDate là bắt buộc");
            }

            // Parse string to DateTime (format: yyyy-MM-dd)
            if (!DateTime.TryParseExact(fromDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var parsedFromDate))
            {
                throw new ArgumentException("fromDate phải có định dạng yyyy-MM-dd");
            }

            if (!DateTime.TryParseExact(toDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var parsedToDate))
            {
                throw new ArgumentException("toDate phải có định dạng yyyy-MM-dd");
            }

            // Convert to UTC
            var normalizedFrom = DateTimeHelper.NormalizeToUtc(parsedFromDate);
            var normalizedTo = DateTimeHelper.NormalizeToUtc(parsedToDate);

            if (normalizedTo < normalizedFrom)
            {
                (normalizedFrom, normalizedTo) = (normalizedTo, normalizedFrom);
            }

            var startDate = DateTimeHelper.StartOfDayUtc(normalizedFrom);
            var endDate = DateTimeHelper.StartOfDayUtc(normalizedTo).AddDays(1).AddTicks(-1);

            // Get all orders without pagination (chỉ lấy orders đã thanh toán thành công)
            var orders = await _payOrderRepository.Query()
                .Include(o => o.Course)
                .Where(o => o.Course != null 
                            && o.Course.FlagActive
                            && o.FlagActive
                            && o.Status == "Paid"
                            && o.CreateDTime >= startDate
                            && o.CreateDTime <= endDate)
                .OrderBy(o => o.OrderCode)
                .ToListAsync(cancellationToken);

            if (!orders.Any())
            {
                throw new Exception("Không có đơn hàng nào trong khoảng thời gian này");
            }

            // Get user IDs for learners and instructors
            var learnerIds = orders.Select(o => o.UserId).Distinct().ToList();
            var instructorIds = orders.Select(o => o.Course!.CreateBy).Distinct().ToList();
            var allUserIds = learnerIds.Union(instructorIds).Distinct().ToList();

            // Get user names
            var users = await _dbContext.Users.AsNoTracking()
                .Where(u => allUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.UserName })
                .ToListAsync(cancellationToken);

            var userNames = users.ToDictionary(
                u => u.Id,
                u => string.Join(" ", new[] { u.FirstName, u.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)).DefaultIfEmpty(u.UserName ?? string.Empty))
            );

            // Build revenue items
            var revenueItems = new List<InstructorRevenueItem>();
            foreach (var order in orders)
            {
                var course = order.Course;
                if (course == null) continue;

                var salePrice = order.TotalAmount;
                var platformFee = (long)(salePrice * 0.3m);
                var instructorFee = salePrice - platformFee;

                var learnerName = userNames.TryGetValue(order.UserId, out var ln) ? ln : string.Empty;
                var instructorName = userNames.TryGetValue(course.CreateBy, out var inName) ? inName : string.Empty;

                revenueItems.Add(new InstructorRevenueItem
                {
                    OrderNo = order.OrderCode,
                    Date = order.CreateDTime,
                    CourseName = order.CourseTitleSnapshot ?? course.CourseTitle ?? string.Empty,
                    InstructorName = instructorName,
                    LearnerName = learnerName,
                    SalePrice = salePrice,
                    PlatformFee = platformFee,
                    InstructorFee = instructorFee,
                    StatusOrder = order.Status
                });
            }

            var data = new InstructorRevenueStatisticsResponse
            {
                UserId = currentUserId ?? string.Empty,
                FromDate = startDate,
                ToDate = endDate,
                RevenueItems = revenueItems
            };

            // Tạo file Excel thực sự (.xlsx) sử dụng ClosedXML
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Doanh thu");

            // Header row
            var headers = new[] { "Mã đơn hàng", "Ngày", "Tên khóa học", "Tên giảng viên", "Tên học viên", "Giá bán", "Phí nền tảng (30%)", "Phí giảng viên (70%)", "Trạng thái" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = headers[i];
            }

            // Style header
            var headerRange = worksheet.Range(1, 1, 1, headers.Length);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Data rows
            int row = 2;
            foreach (var item in data.RevenueItems)
            {
                worksheet.Cell(row, 1).Value = item.OrderNo ?? string.Empty;
                worksheet.Cell(row, 2).Value = item.Date.ToString("dd/MM/yyyy HH:mm");
                worksheet.Cell(row, 3).Value = item.CourseName ?? string.Empty;
                worksheet.Cell(row, 4).Value = item.InstructorName ?? string.Empty;
                worksheet.Cell(row, 5).Value = item.LearnerName ?? string.Empty;
                worksheet.Cell(row, 6).Value = item.SalePrice;
                worksheet.Cell(row, 7).Value = item.PlatformFee;
                worksheet.Cell(row, 8).Value = item.InstructorFee;
                worksheet.Cell(row, 9).Value = item.StatusOrder ?? string.Empty;
                row++;
            }

            // Format number columns
            worksheet.Column(6).Style.NumberFormat.Format = "#,##0";
            worksheet.Column(7).Style.NumberFormat.Format = "#,##0";
            worksheet.Column(8).Style.NumberFormat.Format = "#,##0";

            // Summary rows
            row++;
            worksheet.Cell(row, 5).Value = "Tổng doanh thu:";
            worksheet.Cell(row, 5).Style.Font.Bold = true;
            worksheet.Cell(row, 6).Value = data.TotalSalePrice;
            worksheet.Cell(row, 6).Style.Font.Bold = true;
            row++;

            worksheet.Cell(row, 5).Value = "Tổng phí nền tảng:";
            worksheet.Cell(row, 5).Style.Font.Bold = true;
            worksheet.Cell(row, 7).Value = data.TotalPlatformFee;
            worksheet.Cell(row, 7).Style.Font.Bold = true;
            row++;

            worksheet.Cell(row, 5).Value = "Tổng phí giảng viên:";
            worksheet.Cell(row, 5).Style.Font.Bold = true;
            worksheet.Cell(row, 8).Value = data.TotalInstructorFee;
            worksheet.Cell(row, 8).Style.Font.Bold = true;
            row++;

            worksheet.Cell(row, 5).Value = "Tổng số đơn hàng:";
            worksheet.Cell(row, 5).Style.Font.Bold = true;
            worksheet.Cell(row, 6).Value = data.TotalOrders;
            worksheet.Cell(row, 6).Style.Font.Bold = true;

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            // Save to stream
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static string EscapeCsvField(string? field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            // Nếu field chứa dấu phẩy, dấu ngoặc kép hoặc xuống dòng, cần đặt trong dấu ngoặc kép
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            {
                // Escape dấu ngoặc kép bằng cách nhân đôi
                field = field.Replace("\"", "\"\"");
                return $"\"{field}\"";
            }

            return field;
        }

        public async Task<byte[]> ExportInstructorRevenuePdfAsync(string fromDate, string toDate, CancellationToken cancellationToken = default)
        {
            // Get all data without pagination for export (same logic as Excel)
            var currentUserId = _currentUserService.GetUserId();

            if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
            {
                throw new ArgumentException("fromDate và toDate là bắt buộc");
            }

            // Parse string to DateTime (format: yyyy-MM-dd)
            if (!DateTime.TryParseExact(fromDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var parsedFromDate))
            {
                throw new ArgumentException("fromDate phải có định dạng yyyy-MM-dd");
            }

            if (!DateTime.TryParseExact(toDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var parsedToDate))
            {
                throw new ArgumentException("toDate phải có định dạng yyyy-MM-dd");
            }

            // Convert to UTC
            var normalizedFrom = DateTimeHelper.NormalizeToUtc(parsedFromDate);
            var normalizedTo = DateTimeHelper.NormalizeToUtc(parsedToDate);

            if (normalizedTo < normalizedFrom)
            {
                (normalizedFrom, normalizedTo) = (normalizedTo, normalizedFrom);
            }

            var startDate = DateTimeHelper.StartOfDayUtc(normalizedFrom);
            var endDate = DateTimeHelper.StartOfDayUtc(normalizedTo).AddDays(1).AddTicks(-1);

            // Get all orders without pagination (chỉ lấy orders đã thanh toán thành công)
            var orders = await _payOrderRepository.Query()
                .Include(o => o.Course)
                .Where(o => o.Course != null 
                            && o.Course.FlagActive
                            && o.FlagActive
                            && o.Status == "Paid"
                            && o.CreateDTime >= startDate
                            && o.CreateDTime <= endDate)
                .OrderBy(o => o.OrderCode)
                .ToListAsync(cancellationToken);

            if (!orders.Any())
            {
                throw new Exception("Không có đơn hàng nào trong khoảng thời gian này");
            }

            // Get user IDs for learners and instructors
            var learnerIds = orders.Select(o => o.UserId).Distinct().ToList();
            var instructorIds = orders.Select(o => o.Course!.CreateBy).Distinct().ToList();
            var allUserIds = learnerIds.Union(instructorIds).Distinct().ToList();

            // Get user names
            var users = await _dbContext.Users.AsNoTracking()
                .Where(u => allUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FirstName, u.LastName, u.UserName })
                .ToListAsync(cancellationToken);

            var userNames = users.ToDictionary(
                u => u.Id,
                u => string.Join(" ", new[] { u.FirstName, u.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)).DefaultIfEmpty(u.UserName ?? string.Empty))
            );

            // Build revenue items
            var revenueItems = new List<InstructorRevenueItem>();
            foreach (var order in orders)
            {
                var course = order.Course;
                if (course == null) continue;

                var salePrice = order.TotalAmount;
                var platformFee = (long)(salePrice * 0.3m);
                var instructorFee = salePrice - platformFee;

                var learnerName = userNames.TryGetValue(order.UserId, out var ln) ? ln : string.Empty;
                var instructorName = userNames.TryGetValue(course.CreateBy, out var inName) ? inName : string.Empty;

                revenueItems.Add(new InstructorRevenueItem
                {
                    OrderNo = order.OrderCode,
                    Date = order.CreateDTime,
                    CourseName = order.CourseTitleSnapshot ?? course.CourseTitle ?? string.Empty,
                    InstructorName = instructorName,
                    LearnerName = learnerName,
                    SalePrice = salePrice,
                    PlatformFee = platformFee,
                    InstructorFee = instructorFee,
                    StatusOrder = order.Status
                });
            }

            var data = new InstructorRevenueStatisticsResponse
            {
                UserId = currentUserId ?? string.Empty,
                FromDate = startDate,
                ToDate = endDate,
                RevenueItems = revenueItems
            };

            // Tính tổng từ tất cả orders
            var allTotalSalePrice = revenueItems.Sum(r => r.SalePrice);
            var allTotalPlatformFee = revenueItems.Sum(r => r.PlatformFee);
            var allTotalInstructorFee = revenueItems.Sum(r => r.InstructorFee);

            // Tạo PDF sử dụng QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;
            
            using var stream = new MemoryStream();
            
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Calibri));

                    // Header
                    page.Header()
                        .Row(row =>
                        {
                            row.RelativeItem().Column(column =>
                            {
                                column.Item().Text("BÁO CÁO DOANH THU GIẢNG VIÊN")
                                    .FontSize(20)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken3)
                                    .AlignCenter();
                                
                                column.Item().PaddingTop(5).Text($"Từ ngày: {data.FromDate:dd/MM/yyyy} - Đến ngày: {data.ToDate:dd/MM/yyyy}")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken2)
                                    .AlignCenter();
                            });
                        });

                    // Content
                    page.Content()
                        .PaddingTop(1, Unit.Centimetre)
                        .PaddingBottom(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            // Table
                            if (data.RevenueItems.Any())
                            {
                                column.Item().Table(table =>
                                {
                                    // Define columns
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(1.2f); // OrderNo
                                        columns.RelativeColumn(1.2f); // Date
                                        columns.RelativeColumn(2f);   // CourseName
                                        columns.RelativeColumn(1.5f); // InstructorName
                                        columns.RelativeColumn(1.5f); // LearnerName
                                        columns.RelativeColumn(1.2f); // SalePrice
                                        columns.RelativeColumn(1.2f); // PlatformFee
                                        columns.RelativeColumn(1.2f); // InstructorFee
                                        columns.RelativeColumn(1f);   // Status
                                    });

                                    // Header row
                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellHeaderStyle).Text("Mã đơn").Bold();
                                        header.Cell().Element(CellHeaderStyle).Text("Ngày").Bold();
                                        header.Cell().Element(CellHeaderStyle).Text("Khóa học").Bold();
                                        header.Cell().Element(CellHeaderStyle).Text("Giảng viên").Bold();
                                        header.Cell().Element(CellHeaderStyle).Text("Học viên").Bold();
                                        header.Cell().Element(CellHeaderStyle).AlignRight().Text("Giá bán").Bold();
                                        header.Cell().Element(CellHeaderStyle).AlignRight().Text("Phí nền tảng").Bold();
                                        header.Cell().Element(CellHeaderStyle).AlignRight().Text("Phí GV").Bold();
                                        header.Cell().Element(CellHeaderStyle).Text("Trạng thái").Bold();
                                    });

                                    // Data rows
                                    foreach (var item in data.RevenueItems)
                                    {
                                        table.Cell().Element(CellDataStyle).Text(item.OrderNo).FontSize(9);
                                        table.Cell().Element(CellDataStyle).Text(item.Date.ToString("dd/MM/yyyy")).FontSize(9);
                                        table.Cell().Element(CellDataStyle).Text(item.CourseName).FontSize(9);
                                        table.Cell().Element(CellDataStyle).Text(item.InstructorName).FontSize(9);
                                        table.Cell().Element(CellDataStyle).Text(item.LearnerName).FontSize(9);
                                        table.Cell().Element(CellDataStyle).AlignRight().Text($"{item.SalePrice:N0}").FontSize(9);
                                        table.Cell().Element(CellDataStyle).AlignRight().Text($"{item.PlatformFee:N0}").FontSize(9);
                                        table.Cell().Element(CellDataStyle).AlignRight().Text($"{item.InstructorFee:N0}").FontSize(9);
                                        table.Cell().Element(CellDataStyle).Text(item.StatusOrder).FontSize(9);
                                    }
                                });
                            }
                            else
                            {
                                column.Item()
                                    .PaddingTop(2, Unit.Centimetre)
                                    .PaddingBottom(2, Unit.Centimetre)
                                    .Text("Không có dữ liệu trong khoảng thời gian này")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken1)
                                    .AlignCenter();
                            }

                            // Summary section
                            if (data.RevenueItems.Any())
                            {
                                column.Item().PaddingTop(15).BorderTop(1).BorderColor(Colors.Grey.Lighten1).PaddingTop(10)
                                    .Column(summaryColumn =>
                                    {
                                        summaryColumn.Spacing(5);
                                        
                                        summaryColumn.Item().Row(row =>
                                        {
                                            row.ConstantItem(120).Text("Tổng doanh thu:").FontSize(11).Bold();
                                            row.RelativeItem().AlignRight().Text($"{allTotalSalePrice:N0} VND")
                                                .FontSize(11).Bold().FontColor(Colors.Blue.Darken2);
                                        });
                                        
                                        summaryColumn.Item().Row(row =>
                                        {
                                            row.ConstantItem(120).Text("Tổng phí nền tảng:").FontSize(11).Bold();
                                            row.RelativeItem().AlignRight().Text($"{allTotalPlatformFee:N0} VND")
                                                .FontSize(11).Bold().FontColor(Colors.Orange.Darken2);
                                        });
                                        
                                        summaryColumn.Item().Row(row =>
                                        {
                                            row.ConstantItem(120).Text("Tổng phí giảng viên:").FontSize(11).Bold();
                                            row.RelativeItem().AlignRight().Text($"{allTotalInstructorFee:N0} VND")
                                                .FontSize(11).Bold().FontColor(Colors.Green.Darken2);
                                        });
                                        
                                        summaryColumn.Item().Row(row =>
                                        {
                                            row.ConstantItem(120).Text("Tổng số đơn hàng:").FontSize(11).Bold();
                                            row.RelativeItem().AlignRight().Text($"{data.RevenueItems.Count}")
                                                .FontSize(11).Bold();
                                        });
                                    });
                            }
                        });

                    // Footer
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Trang ").FontSize(9).FontColor(Colors.Grey.Medium);
                            x.CurrentPageNumber().FontSize(9).FontColor(Colors.Grey.Medium);
                            x.Span(" / ").FontSize(9).FontColor(Colors.Grey.Medium);
                            x.TotalPages().FontSize(9).FontColor(Colors.Grey.Medium);
                        });
                });
            });

            document.GeneratePdf(stream);
            return stream.ToArray();
        }

        private static IContainer CellHeaderStyle(IContainer container)
        {
            return container
                .Background(Colors.Blue.Lighten4)
                .Border(1)
                .BorderColor(Colors.Blue.Darken1)
                .Padding(8)
                .AlignCenter()
                .AlignMiddle();
        }

        private static IContainer CellDataStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(6)
                .AlignMiddle();
        }

    }
    
}

