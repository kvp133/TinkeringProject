using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CorLessonPartController : ControllerBase
    {
        private readonly ICorLessonPartService _corLessonPartService;

        public CorLessonPartController(ICorLessonPartService corLessonPartService)
        {
            _corLessonPartService = corLessonPartService;
        }

        /// <summary>
        /// Lấy danh sách lesson part theo lesson ID
        /// </summary>
        [HttpGet("lesson/{lessonId:long}")]
        //[RequiredPermission("CORLESSONPART_GETBYLESSONID")]
        public async Task<ActionResult<ApiResponse<List<CorLessonPartDto>>>> GetCorLessonPartByLessonId(
            [FromRoute] long lessonId,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.GetCorLessonPartByLessonIdAsync(lessonId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy chi tiết lesson part theo ID (bao gồm videos, theories, codes, quizzes)
        /// </summary>
        [HttpGet("{lessonPartId:long}")]
        [RequiredPermission("CORLESSONPART_GETBYID")]
        public async Task<ActionResult<ApiResponse<GetLessonPartsResponse>>> GetCorLessonPartById(
            [FromRoute] long lessonPartId,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.GetCorLessonPartByIdAsync(lessonPartId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Đánh dấu hoàn thành theory
        /// </summary>
        [HttpPost("theory/completion")]
        [RequiredPermission("CORLESSONPART_MARKTHEORYCOMPLETION")]
        public async Task<ActionResult<ApiResponse<StuTheoryCompletionDto>>> MarkTheoryCompletion(
            [FromBody] StuTheoryCompletionRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.MarkTheoryCompletionAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Cập nhật tiến độ xem video
        /// </summary>
        [HttpPut("video/progress")]
        [RequiredPermission("CORLESSONPART_UPDATEVIDEOPROGRESS")]
        public async Task<ActionResult<ApiResponse<StuVideoProgressDto>>> UpdateVideoProgress(
            [FromBody] StuVideoProgressRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.UpdateVideoProgressAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Gửi kết quả quiz
        /// </summary>
        [HttpPost("quiz/submit")]
        [RequiredPermission("CORLESSONPART_SUBMITQUIZ")]
        public async Task<ActionResult<ApiResponse<StuQuizResultDto>>> SubmitQuiz(
            [FromBody] StuQuizResultRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.SubmitQuizAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Gửi code submission
        /// </summary>
        [HttpPost("code/submit")]
        [RequiredPermission("CORLESSONPART_SUBMITCODE")]
        public async Task<ActionResult<ApiResponse<StuCodeSubmissionDto>>> SubmitCode(
            [FromBody] StuCodeSubmissionRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.SubmitCodeAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Chạy thử code (không lưu lịch sử)
        /// </summary>
        [HttpPost("code/run")]
        [RequiredPermission("CORLESSONPART_RUNCODE")]
        public async Task<ActionResult<ApiResponse<StuCodeSubmissionDto>>> RunCode(
            [FromBody] StuCodeSubmissionRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.RunCodeAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy lịch sử submit code theo lessonPartCodeId
        /// </summary>
        [HttpGet("code/history/{lessonPartCodeId:long}")]
        [RequiredPermission("CORLESSONPART_GETCODEHISTORY")]
        public async Task<ActionResult<ApiResponse<List<StuCodeSubmissionDto>>>> GetCodeSubmissionHistory(
            [FromRoute] long lessonPartCodeId,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.GetCodeSubmissionHistoryAsync(lessonPartCodeId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy lịch sử quiz đã làm theo lessonPartId
        /// </summary>
        [HttpGet("quiz/history/{lessonPartId:long}")]
        [RequiredPermission("CORLESSONPART_GETQUIZHISTORY")]
        public async Task<ActionResult<ApiResponse<StuQuizHistorySummaryDto>>> GetQuizResultHistory(
            [FromRoute] long lessonPartId,
            CancellationToken cancellationToken = default)
        {
            var result = await _corLessonPartService.GetQuizResultHistoryAsync(lessonPartId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}

