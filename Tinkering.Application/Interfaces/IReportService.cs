using Microsoft.AspNetCore.Http;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Interfaces
{
    public interface IReportService
    {
        Task<ApiResponse<List<CourseStatisticResponse>>> GetCourseStatisticAsync(long courseId, CancellationToken cancellationToken = default);
        Task<ApiResponse<LearnerDashboardResponse>> GetLearnerDashboardAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<ManagerDashboardSummaryResponse>> GetManagerDashboardSummaryAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<MonthlyRevenueResponse>> GetMonthlyRevenueByYearAsync(int year, CancellationToken cancellationToken = default);
        Task<ApiResponse<YearlyRevenueResponse>> GetYearlyRevenueTrendAsync(int? fromYear = null, int? toYear = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<RegistrationTrendResponse>> GetRegistrationTrendAsync(int months, CancellationToken cancellationToken = default);
        Task<ApiResponse<YearlyRegistrationTrendResponse>> GetYearlyRegistrationTrendAsync(int? fromYear = null, int? toYear = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<TopCoursesReportResponse>> GetTopCoursesReportAsync(string type, int topCount = 10, CancellationToken cancellationToken = default);
        Task<ApiResponse<CategoryPieReportResponse>> GetCategoryPieReportAsync(string type, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<CategoryTopAuthorItem>>> GetTopAuthorsByCategoryAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<InstructorDashboardResponse>> GetInstructorDashboardAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<CourseEnrollmentTrendResponse>> GetCourseEnrollmentTrendAsync(int year, CancellationToken cancellationToken = default);
        Task<ApiResponse<HRDashboardResponse>> GetHRDashboardAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<RoleRegistrationByMonthResponse>> GetRoleRegistrationByMonthAsync(int? year = null, int? month = null, string? roleName = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<TopEnrolledCoursesResponse>> GetTopEnrolledCoursesAsync(int topCount = 10, CancellationToken cancellationToken = default);
        Task<ApiResponse<InstructorRevenueStatisticsResponse>> GetInstructorRevenueStatisticsAsync(string fromDate, string toDate, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task<byte[]> ExportInstructorRevenueExcelAsync(string fromDate, string toDate, CancellationToken cancellationToken = default);
        Task<byte[]> ExportInstructorRevenuePdfAsync(string fromDate, string toDate, CancellationToken cancellationToken = default);
    }
}