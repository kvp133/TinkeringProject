using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    /// <summary>
    /// Request để tạo hoặc cập nhật đánh giá khóa học
    /// </summary>
    public class CreateCourseRatingRequest
    {
        [Required(ErrorMessage = "CourseID là bắt buộc")]
        public long CourseID { get; set; }

        [Required(ErrorMessage = "Rating là bắt buộc")]
        [Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao")]
        public int Rating { get; set; }
    }

    /// <summary>
    /// Response cho một đánh giá khóa học
    /// </summary>
    public class CourseRatingResponse
    {
        public long RatingId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public long CourseID { get; set; }
        public int Rating { get; set; }
        public DateTime RatingDate { get; set; }
        public int HelpfulCount { get; set; }
    }

    /// <summary>
    /// Response cho danh sách đánh giá có phân trang và thống kê
    /// </summary>
    public class CourseRatingSummaryResponse
    {
        /// <summary>
        /// Danh sách đánh giá có phân trang
        /// </summary>
        public List<CourseRatingResponse> Ratings { get; set; } = new List<CourseRatingResponse>();

        /// <summary>
        /// Tổng số đánh giá
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Số trang hiện tại
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Số lượng đánh giá trên mỗi trang
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// Có trang trước không
        /// </summary>
        public bool HasPreviousPage { get; set; }

        /// <summary>
        /// Có trang sau không
        /// </summary>
        public bool HasNextPage { get; set; }

        /// <summary>
        /// Điểm trung bình của khóa học (1-5 sao)
        /// </summary>
        public double AverageRating { get; set; }

        /// <summary>
        /// Số lượng từng mức sao (1-5)
        /// </summary>
        public Dictionary<int, int> RatingDistribution { get; set; } = new Dictionary<int, int>();
    }

    /// <summary>
    /// Request để lấy danh sách đánh giá
    /// </summary>
    public class GetCourseRatingsRequest
    {
        [Required(ErrorMessage = "CourseID là bắt buộc")]
        public long CourseID { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Sắp xếp theo: rating, ratingdate, helpfulcount
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Sắp xếp giảm dần
        /// </summary>
        public bool SortDescending { get; set; } = true;
    }
}

