using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/course-ratings")]
    [Authorize]
    public class StuCourseRatingController : ControllerBase
    {
        private readonly IStuCourseRatingService _ratingService;

        public StuCourseRatingController(IStuCourseRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        /// <summary>
        /// Học sinh đã enroll khóa học đánh giá sao cho khóa học
        /// Mỗi khóa học chỉ được đánh giá 1 lần duy nhất (nếu đã đánh giá thì sẽ cập nhật)
        /// </summary>
        /// <param name="request">Thông tin đánh giá (CourseID và Rating từ 1-5 sao)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin đánh giá đã tạo/cập nhật</returns>
        [HttpPost]
        [RequiredPermission("COURSERATING_CREATE")]
        public async Task<ActionResult<ApiResponse<CourseRatingResponse>>> CreateOrUpdateRating(
            [FromBody] CreateCourseRatingRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<CourseRatingResponse>.BadRequest("Validation failed", errors));
            }

            var result = await _ratingService.CreateOrUpdateRatingAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách đánh giá của khóa học có phân trang
        /// Bao gồm fullname người đánh giá, số sao đã đánh giá, và tổng số sao trung bình của khóa học
        /// </summary>
        /// <param name="courseId">ID của khóa học</param>
        /// <param name="pageNumber">Số trang (mặc định: 1)</param>
        /// <param name="pageSize">Số lượng đánh giá trên mỗi trang (mặc định: 10)</param>
        /// <param name="sortBy">Sắp xếp theo: rating, ratingdate, helpfulcount (mặc định: ratingdate)</param>
        /// <param name="sortDescending">Sắp xếp giảm dần (mặc định: true)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách đánh giá có phân trang và thống kê (điểm TB, phân bố đánh giá)</returns>
        [HttpGet("course/{courseId:long}")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<CourseRatingSummaryResponse>>> GetCourseRatings(
            [FromRoute] long courseId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = true,
            CancellationToken cancellationToken = default)
        {
            var request = new GetCourseRatingsRequest
            {
                CourseID = courseId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _ratingService.GetCourseRatingsAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy đánh giá của user hiện tại cho một khóa học
        /// </summary>
        /// <param name="courseId">ID của khóa học</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin đánh giá của user hiện tại (null nếu chưa đánh giá)</returns>
        [HttpGet("my-rating/course/{courseId:long}")]
        [RequiredPermission("COURSERATING_VIEW")]
        public async Task<ActionResult<ApiResponse<CourseRatingResponse?>>> GetMyRatingForCourse(
            [FromRoute] long courseId,
            CancellationToken cancellationToken = default)
        {
            var result = await _ratingService.GetMyRatingForCourseAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Xóa đánh giá của user hiện tại cho một khóa học
        /// </summary>
        /// <param name="courseId">ID của khóa học</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Kết quả xóa đánh giá</returns>
        [HttpDelete("course/{courseId:long}")]
        [RequiredPermission("COURSERATING_DELETE")]
        public async Task<ActionResult<ApiResponse>> DeleteMyRating(
            [FromRoute] long courseId,
            CancellationToken cancellationToken = default)
        {
            var result = await _ratingService.DeleteMyRatingAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}

