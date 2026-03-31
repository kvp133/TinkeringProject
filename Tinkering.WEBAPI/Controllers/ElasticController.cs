using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    /// <summary>
    /// Controller quản lý các thao tác với Elasticsearch
    /// </summary>
    [ApiController]
    [Route("api/elastic")]
    public class ElasticController : ControllerBase
    {
        private readonly IElasticService _elasticService;

        public ElasticController(IElasticService elasticService)
        {
            _elasticService = elasticService;
        }

        /// <summary>
        /// Migration/Reindex tất cả courses từ database vào Elasticsearch để đồng bộ dữ liệu
        /// </summary>
        /// <param name="recreateIndex">Nếu true, sẽ xóa index cũ và tạo lại. Nếu false, chỉ cập nhật các document (mặc định: false)</param>
        /// <param name="batchSize">Số lượng courses xử lý mỗi batch (mặc định: 100, tối đa: 500)</param>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Kết quả migration với số lượng thành công/thất bại</returns>
        [HttpPost("reindex-courses")]
        //[RequiredPermission("ELASTIC_REINDEX")] // Cần permission cao vì đây là thao tác quan trọng
        public async Task<ActionResult<ApiResponse<ReindexResult>>> ReindexAllCourses(
            [FromQuery] bool recreateIndex = false,
            [FromQuery] int batchSize = 100,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate batchSize
                if (batchSize <= 0)
                {
                    return BadRequest(ApiResponse<ReindexResult>.Error(
                        "BatchSize phải lớn hơn 0",
                        400
                    ));
                }

                if (batchSize > 500)
                {
                    return BadRequest(ApiResponse<ReindexResult>.Error(
                        "BatchSize không được vượt quá 500",
                        400
                    ));
                }

                var result = await _elasticService.ReindexAllCoursesAsync(
                    recreateIndex: recreateIndex,
                    batchSize: batchSize,
                    cancellationToken: cancellationToken
                );

                if (result.IsCompleted)
                {
                    var message = $"Migration hoàn thành. Thành công: {result.SuccessCount}/{result.TotalCourses}, " +
                                 $"Thất bại: {result.FailedCount}, Thời gian: {result.Duration.TotalSeconds:F2}s";

                    if (result.FailedCount > 0)
                    {
                        message += $". Danh sách CourseIds thất bại: {string.Join(", ", result.FailedCourseIds)}";
                    }

                    return Ok(ApiResponse<ReindexResult>.Success(
                        result,
                        message,
                        200
                    ));
                }
                else
                {
                    return StatusCode(500, ApiResponse<ReindexResult>.Error(
                        $"Migration không hoàn thành: {result.ErrorMessage}",
                        500
                    ));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ReindexResult>.Error(
                    $"Lỗi khi thực hiện migration: {ex.Message}",
                    500
                ));
            }
        }
    }
}

