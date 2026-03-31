using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Interfaces
{
    public interface IStuCourseRatingService
    {
        /// <summary>
        /// Học sinh đã enroll khóa học đánh giá sao cho khóa học
        /// Mỗi khóa học chỉ được đánh giá 1 lần duy nhất
        /// </summary>
        Task<ApiResponse<CourseRatingResponse>> CreateOrUpdateRatingAsync(CreateCourseRatingRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách đánh giá của khóa học có phân trang
        /// Bao gồm fullname người đánh giá, số sao, và tổng số sao trung bình
        /// </summary>
        Task<ApiResponse<CourseRatingSummaryResponse>> GetCourseRatingsAsync(GetCourseRatingsRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy đánh giá của user hiện tại cho một khóa học
        /// </summary>
        Task<ApiResponse<CourseRatingResponse?>> GetMyRatingForCourseAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Xóa đánh giá của user hiện tại cho một khóa học
        /// </summary>
        Task<ApiResponse> DeleteMyRatingAsync(long courseId, CancellationToken cancellationToken = default);
    }
}

