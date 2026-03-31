using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Interfaces
{
    public interface IElasticService
    {
        /// <summary>
        /// Tạo hoặc cập nhật dữ liệu Mst_Course trong Elasticsearch
        /// </summary>
        /// <param name="course">Đối tượng course cần index</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>True nếu thành công, False nếu thất bại</returns>
        Task<bool> IndexCourseAsync(Mst_Course course, CancellationToken cancellationToken = default);

        /// <summary>
        /// Xóa course khỏi Elasticsearch
        /// </summary>
        /// <param name="courseId">ID của course cần xóa</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>True nếu thành công, False nếu thất bại</returns>
        Task<bool> DeleteCourseAsync(long courseId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Search courses theo keyword, ưu tiên title > summary > description
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <param name="pageNumber">Số trang (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số lượng kết quả mỗi trang</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Danh sách CourseId và tổng số kết quả</returns>
        Task<(List<long> CourseIds, long TotalCount)> SearchCourseIdsAsync(
            string keyword, 
            int pageNumber = 1, 
            int pageSize = 10, 
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Ghi nhận hành vi người dùng để phục vụ recommendation
        /// </summary>
        Task<bool> RecordUserBehaviorAsync(UserBehaviorEventDto behaviorEvent, CancellationToken cancellationToken = default);

        /// <summary>
        /// Đề xuất danh sách khóa học dựa trên hành vi người dùng
        /// </summary>
        Task<List<long>> RecommendCoursesForUserAsync(string userId, int pageSize = 10, CancellationToken cancellationToken = default);

        /// <summary>
        /// Search khóa học dựa trên hành vi người dùng, trả về dữ liệu course đầy đủ
        /// </summary>
        Task<PagedResult<Mst_Course>> SearchCoursesByBehaviorAsync(string userId, GetCoursesRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Migration/Reindex tất cả courses từ database vào Elasticsearch để đồng bộ dữ liệu
        /// </summary>
        /// <param name="recreateIndex">Nếu true, sẽ xóa index cũ và tạo lại. Nếu false, chỉ cập nhật các document</param>
        /// <param name="batchSize">Số lượng courses xử lý mỗi batch (mặc định 100)</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Kết quả migration với số lượng thành công/thất bại</returns>
        Task<ReindexResult> ReindexAllCoursesAsync(bool recreateIndex = false, int batchSize = 100, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Kết quả của quá trình reindex
    /// </summary>
    public class ReindexResult
    {
        public int TotalCourses { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<long> FailedCourseIds { get; set; } = new();
        public TimeSpan Duration { get; set; }
        public bool IsCompleted { get; set; }
        public string? ErrorMessage { get; set; }
    }
}

