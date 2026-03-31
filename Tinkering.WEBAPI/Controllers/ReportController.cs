using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    /// <summary>
    /// Cung cấp các API báo cáo thống kê cho khóa học và người học.
    /// </summary>
    [ApiController]
    [Route("api/reports")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Lấy thống kê khóa học cho guest user
        /// API công khai, không yêu cầu xác thực
        /// </summary>
        /// <param name="courseId">ID của khóa học cần lấy thống kê</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thống kê chi tiết của khóa học</returns>
        [HttpGet("course/{courseId:long}/statistics")]
        public async Task<ActionResult<ApiResponse<List<CourseStatisticResponse>>>> GetCourseStatistic(
            [FromRoute] long courseId,
            CancellationToken cancellationToken)
        {
            var result = await _reportService.GetCourseStatisticAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy dashboard của learner hiện tại bao gồm số khóa đã đăng ký, hoàn thành, giờ học và thống kê khác.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin tổng quan học tập của learner hiện tại</returns>
        [Authorize]
        [RequiredPermission("REPORT_LEARNER_DASHBOARD")]
        [HttpGet("learners/dashboard")]
        public async Task<ActionResult<ApiResponse<LearnerDashboardResponse>>> GetLearnerDashboard(
            CancellationToken cancellationToken)
        {
            var result = await _reportService.GetLearnerDashboardAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy thống kê tổng quan cho bảng điều khiển của Manager (số lượt đăng ký khóa học 30 ngày, doanh thu tháng, học viên mới, người dùng tích cực).
        /// </summary>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/summary")]
        public async Task<ActionResult<ApiResponse<ManagerDashboardSummaryResponse>>> GetManagerDashboardSummary(
            CancellationToken cancellationToken)
        {
            var result = await _reportService.GetManagerDashboardSummaryAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Thống kê doanh thu đăng ký khóa học theo từng tháng trong 1 năm.
        /// </summary>
        /// <param name="year">
        /// Năm cần thống kê. Nếu không truyền hoặc &lt;= 0, mặc định lấy năm hiện tại.
        /// </param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách doanh thu theo tháng trong năm được chỉ định</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_REVENUE_TREND")]
        [HttpGet("managers/monthly-revenue")]
        public async Task<ActionResult<ApiResponse<MonthlyRevenueResponse>>> GetMonthlyRevenueByYear(
            [FromQuery] int year = 0,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetMonthlyRevenueByYearAsync(year, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Top khóa học theo doanh thu hoặc số lượt đăng ký.
        /// </summary>
        /// <param name="type">Kiểu thống kê: revenue hoặc enrollment.</param>
        /// <param name="topCount">Số lượng khóa học cần lấy (mặc định 10, tối đa 50).</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách khóa học theo tiêu chí được chọn.</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/top-courses-report")]
        public async Task<ActionResult<ApiResponse<TopCoursesReportResponse>>> GetTopCoursesReport(
            [FromQuery] string type,
            [FromQuery] int topCount = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetTopCoursesReportAsync(type, topCount, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Biểu đồ tròn doanh thu hoặc lượt đăng ký theo danh mục khóa học.
        /// </summary>
        /// <param name="type">Kiểu thống kê: revenue hoặc enrollment.</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Dữ liệu biểu đồ tròn theo danh mục.</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/category-pie-report")]
        public async Task<ActionResult<ApiResponse<CategoryPieReportResponse>>> GetCategoryPieReport(
            [FromQuery] string type,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetCategoryPieReportAsync(type, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Top 1 tác giả mỗi danh mục dựa trên công thức đánh giá.
        /// </summary>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/category-top-authors")]
        public async Task<ActionResult<ApiResponse<List<CategoryTopAuthorItem>>>> GetCategoryTopAuthors(
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetTopAuthorsByCategoryAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Biểu đồ doanh thu đăng ký khóa học giữa các năm.
        /// </summary>
        /// <param name="fromYear">
        /// Năm bắt đầu. Nếu không truyền, mặc định là năm hiện tại trừ 4 (5 năm gần nhất).
        /// </param>
        /// <param name="toYear">
        /// Năm kết thúc. Nếu không truyền, mặc định là năm hiện tại.
        /// </param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách doanh thu theo từng năm trong khoảng được chỉ định</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_REVENUE_TREND")]
        [HttpGet("managers/yearly-revenue-trend")]
        public async Task<ActionResult<ApiResponse<YearlyRevenueResponse>>> GetYearlyRevenueTrend(
            [FromQuery] int? fromYear = null,
            [FromQuery] int? toYear = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetYearlyRevenueTrendAsync(fromYear, toYear, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy biểu đồ số lượng học viên (role Learner) đăng ký mới theo tháng.
        /// </summary>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_REGISTRATION_TREND")]
        [HttpGet("managers/registration-trend")]
        public async Task<ActionResult<ApiResponse<RegistrationTrendResponse>>> GetRegistrationTrend(
            [FromQuery] int months = 12,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetRegistrationTrendAsync(months, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Biểu đồ học viên mới giữa các năm.
        /// </summary>
        /// <param name="fromYear">Năm bắt đầu (mặc định: năm hiện tại - 4).</param>
        /// <param name="toYear">Năm kết thúc (mặc định: năm hiện tại).</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thống kê số học viên mới theo từng năm.</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_REGISTRATION_TREND")]
        [HttpGet("managers/yearly-registration-trend")]
        public async Task<ActionResult<ApiResponse<YearlyRegistrationTrendResponse>>> GetYearlyRegistrationTrend(
            [FromQuery] int? fromYear = null,
            [FromQuery] int? toYear = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetYearlyRegistrationTrendAsync(fromYear, toYear, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy dashboard của instructor hiện tại bao gồm tổng khóa học đã tạo, chờ duyệt, đã xuất bản, đã từ chối.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin tổng quan về khóa học của instructor hiện tại</returns>
        [Authorize]
        [RequiredPermission("REPORT_INSTRUCTOR_DASHBOARD")]
        [HttpGet("instructors/dashboard")]
        public async Task<ActionResult<ApiResponse<InstructorDashboardResponse>>> GetInstructorDashboard(
            CancellationToken cancellationToken)
        {
            var result = await _reportService.GetInstructorDashboardAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy thống kê số lượng người đăng ký khóa học theo tháng trong 1 năm cho các khóa học của instructor hiện tại.
        /// </summary>
        /// <param name="year">Năm cần thống kê. Nếu không truyền hoặc = 0, mặc định lấy năm hiện tại</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thống kê đăng ký khóa học theo tháng trong năm được chỉ định</returns>
        [Authorize]
        [RequiredPermission("REPORT_INSTRUCTOR_ENROLLMENT_TREND")]
        [HttpGet("instructors/enrollment-trend")]
        public async Task<ActionResult<ApiResponse<CourseEnrollmentTrendResponse>>> GetCourseEnrollmentTrend(
            [FromQuery] int year = 0,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetCourseEnrollmentTrendAsync(year, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy dashboard của HR bao gồm tổng người dùng, người dùng đang hoạt động, không hoạt động, tổng số instructor và moderator.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin tổng quan về người dùng trong hệ thống</returns>
        [Authorize]
        [RequiredPermission("REPORT_HR_DASHBOARD")]
        [HttpGet("hr/dashboard")]
        public async Task<ActionResult<ApiResponse<HRDashboardResponse>>> GetHRDashboard(
            CancellationToken cancellationToken)
        {
            var result = await _reportService.GetHRDashboardAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy thống kê số người đăng ký trong tháng theo từng role và tổng số người đăng ký theo từng role trong hệ thống.
        /// </summary>
        /// <param name="year">Năm cần thống kê. Nếu không truyền, mặc định lấy năm hiện tại</param>
        /// <param name="month">Tháng cần thống kê (1-12). Nếu không truyền, mặc định lấy tháng hiện tại</param>
        /// <param name="roleName">Tên role để lọc. Nếu không truyền, lấy tất cả các role</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thống kê đăng ký theo role trong tháng được chỉ định</returns>
        [Authorize]
        [RequiredPermission("REPORT_HR_ROLE_REGISTRATION")]
        [HttpGet("hr/role-registration")]
        public async Task<ActionResult<ApiResponse<RoleRegistrationByMonthResponse>>> GetRoleRegistrationByMonth(
            [FromQuery] int? year = null,
            [FromQuery] int? month = null,
            [FromQuery] string? roleName = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetRoleRegistrationByMonthAsync(year, month, roleName, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách top khóa học được nhiều người đăng ký nhất của instructor hiện tại.
        /// </summary>
        /// <param name="topCount">Số lượng khóa học cần lấy (mặc định 10, tối đa 100)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách top khóa học được đăng ký nhiều nhất với số lượng học viên đã đăng ký</returns>
        [Authorize]
        [RequiredPermission("REPORT_INSTRUCTOR_TOP_ENROLLED_COURSES")]
        [HttpGet("instructors/top-enrolled-courses")]
        public async Task<ActionResult<ApiResponse<TopEnrolledCoursesResponse>>> GetTopEnrolledCourses(
            [FromQuery] int topCount = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetTopEnrolledCoursesAsync(topCount, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy thống kê doanh thu của instructor từ ngày đến ngày (có phân trang).
        /// </summary>
        /// <param name="fromDate">Ngày bắt đầu (định dạng: yyyy-MM-dd)</param>
        /// <param name="toDate">Ngày kết thúc (định dạng: yyyy-MM-dd)</param>
        /// <param name="pageNumber">Số trang (mặc định 1)</param>
        /// <param name="pageSize">Số lượng bản ghi mỗi trang (mặc định 10, tối đa 100)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thống kê doanh thu với danh sách đơn hàng (có phân trang)</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/revenue-statistics")]
        public async Task<ActionResult<ApiResponse<InstructorRevenueStatisticsResponse>>> GetInstructorRevenueStatistics(
            [FromQuery] string fromDate,
            [FromQuery] string toDate,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetInstructorRevenueStatisticsAsync(fromDate, toDate, pageNumber, pageSize, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Xuất file Excel thống kê doanh thu của instructor. Xuất tất cả dữ liệu không phân trang.
        /// </summary>
        /// <param name="fromDate">Ngày bắt đầu (định dạng: yyyy-MM-dd)</param>
        /// <param name="toDate">Ngày kết thúc (định dạng: yyyy-MM-dd)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>File Excel (.xlsx)</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/revenue-statistics/export-excel")]
        public async Task<IActionResult> ExportInstructorRevenueExcel(
            [FromQuery] string fromDate,
            [FromQuery] string toDate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var fileBytes = await _reportService.ExportInstructorRevenueExcelAsync(fromDate, toDate, cancellationToken);
                var fileName = $"DoanhThu_{fromDate.Replace("-", "")}_{toDate.Replace("-", "")}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.InternalServerError($"Lỗi khi xuất file Excel: {ex.Message}"));
            }
        }

        /// <summary>
        /// Xuất file PDF thống kê doanh thu của instructor (PDF format sử dụng QuestPDF). Xuất tất cả dữ liệu không phân trang.
        /// </summary>
        /// <param name="fromDate">Ngày bắt đầu (định dạng: yyyy-MM-dd)</param>
        /// <param name="toDate">Ngày kết thúc (định dạng: yyyy-MM-dd)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>File PDF</returns>
        [Authorize]
        [RequiredPermission("REPORT_MANAGER_DASHBOARD")]
        [HttpGet("managers/revenue-statistics/export-pdf")]
        public async Task<IActionResult> ExportInstructorRevenuePdf(
            [FromQuery] string fromDate,
            [FromQuery] string toDate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var fileBytes = await _reportService.ExportInstructorRevenuePdfAsync(fromDate, toDate, cancellationToken);
                var fileName = $"DoanhThu_{fromDate.Replace("-", "")}_{toDate.Replace("-", "")}.pdf";
                return File(fileBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.InternalServerError($"Lỗi khi xuất file PDF: {ex.Message}"));
            }
        }
    }
}

