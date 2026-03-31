using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Services
{
    public interface IMstCourseService
    {
        /// <summary>
        /// API: Lưu thông tin khóa học cơ bản (chỉ được thực hiện khi ở trạng thái Draft)
        /// </summary>
        /// <param name="request">Thông tin khóa học cơ bản</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Kết quả lưu thông tin khóa học</returns>
        public Task<ApiResponse<CourseInfoResponse>> SaveCourseInfoAsync(SaveCourseInfoRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// API: Lưu module khóa học và lesson (chỉ được thực hiện khi ở trạng thái Draft)
        /// </summary>
        /// <param name="request">Thông tin module và lesson</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Kết quả lưu module và lesson</returns>
        public Task<ApiResponse<SaveModulesLessonsResponse>> SaveCourseModulesLessonsAsync(SaveCourseModulesLessonsRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// API: Lưu lesson parts (chỉ được thực hiện khi ở trạng thái Draft)
        /// </summary>
        /// <param name="request">Thông tin lesson parts</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Kết quả lưu lesson parts</returns>
        public Task<ApiResponse<SaveLessonPartsResponse>> SaveLessonPartsAsync(SaveLessonPartsRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Kiểm tra tính duy nhất của slug
        /// </summary>
        /// <param name="slug">Slug cần kiểm tra</param>
        /// <param name="excludeCourseId">Course ID cần loại trừ (khi update)</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Kết quả kiểm tra slug</returns>
        public Task<ApiResponse<bool>> CheckSlugUniqueAsync(string slug, long? excludeCourseId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy thông tin khóa học theo CourseId
        /// </summary>
        public Task<ApiResponse<CourseInfoResponse>> GetCourseInfoAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy thông tin khóa học theo Slug
        /// </summary>
        public Task<ApiResponse<CourseInfoWithEnrollmentResponse>> GetCourseInfoBySlugAsync(string slug, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy modules và lessons theo CourseId
        /// </summary>
        public Task<ApiResponse<SaveModulesLessonsResponse>> GetModulesLessonsAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy lesson parts theo CourseId
        /// </summary>
        public Task<ApiResponse<SaveLessonPartsResponse>> GetLessonPartsAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy tất cả lesson parts theo LessonId
        /// </summary>
        public Task<ApiResponse<GetLessonPartsResponse>> GetLessonPartsByLessonAsync(long lessonId, string? languageCode = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách khóa học do giáo viên hiện tại tạo (phân trang)
        /// </summary>
        public Task<ApiResponse<PagedResult<CourseInfoResponse>>> GetMyCoursesAsync(PagedRequest request, Mst_Course.CourseStatus? status = null, long? categoryId = null, long? levelId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Giáo viên submit khóa học chuyển trạng thái Pending (chỉ khi đang Draft)
        /// </summary>
        public Task<ApiResponse> SubmitCourseAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Moderator duyệt khóa học sang trạng thái Approved (chỉ khi Pending)
        /// </summary>
        public Task<ApiResponse> ApproveCourseAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Manager xuất bản khóa học sang trạng thái Published (chỉ khi Approved)
        /// </summary>
        public Task<ApiResponse> PublishCourseAsync(long courseId, PublishCourseRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Manager gỡ xuất bản khóa học sang trạng thái Unpublished (chỉ khi Published)
        /// </summary>
        public Task<ApiResponse> UnpublishCourseAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Moderator từ chối và chuyển trạng thái về Draft (chỉ khi Pending)
        /// </summary>
        public Task<ApiResponse> RejectCourseAsync(long courseId, string Remark, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy tất cả khóa học (không bao gồm Draft), có phân trang, search và filter trạng thái
        /// </summary>
        public Task<ApiResponse<PagedResult<CourseInfoResponse>>> GetAllNonDraftCoursesAsync(
            PagedRequest request,
            Mst_Course.CourseStatus? status = null,
            long? categoryId = null,
            long? levelId = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Xóa khóa học theo CourseId
        /// </summary>
        public Task<ApiResponse> DeleteCourseAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Hàm lấy danh sách khóa học cho mọi người dùng 
        /// Nếu đăng nhập có trạng thái đã đăng ký khóa học hoặc chưa đăng ký khóa học
        /// Có phân trang Filter theo category, level, search term, Đã sở hữu , Chưa sở hữu
        /// Sắp xếp theo thời gian tạo (giảm dần)
        /// </summary>
        public Task<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>> GetCoursesAsync(GetCoursesRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách khóa học đề xuất dựa trên hành vi người dùng (fallback về mặc định nếu thiếu dữ liệu)
        /// </summary>
        public Task<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>> GetCoursesByBehaviorAsync(GetCoursesRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách khóa học hot dành cho guest
        /// Điểm hot = (Số enrollment trong 30 ngày gần nhất * 0.5) + (Trung bình rating trong 30 ngày gần nhất * 0.5)
        /// Sắp xếp theo điểm từ cao đến thấp
        /// </summary>
        public Task<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>> GetHotCoursesAsync(GetCoursesRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách khóa học đã enrollment của học viên hiện tại
        /// Có phân trang, sắp xếp theo thời gian đăng ký gần nhất
        /// Trả về thêm phần % hoàn thành môn học
        /// </summary>
        public Task<ApiResponse<PagedResult<CourseInfoWithProgressResponse>>> GetMyEnrolledCoursesAsync(
            PagedRequest request,
            long? categoryId = null,
            long? levelId = null,
            LearnerCourseProgressFilter? learningStatus = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách file đính kèm/tài liệu tham khảo của khóa học theo CourseId
        /// Phân quyền: Learner cần enrolled khóa học, Instructor cần là người tạo khóa học
        /// </summary>
        public Task<ApiResponse<GetCourseReferencesResponse>> GetCourseReferencesAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lưu danh sách file đính kèm/tài liệu tham khảo cho khóa học
        /// Chỉ Instructor tạo khóa học mới được thực hiện
        /// </summary>
        public Task<ApiResponse<GetCourseReferencesResponse>> SaveCourseReferencesAsync(SaveCourseReferencesRequest request, CancellationToken cancellationToken = default);
    }
}
