using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/certificates")]
    [Authorize]
    public class StuCourseCertificateController : ControllerBase
    {
        private readonly IStuCourseCertificateService _certificateService;

        public StuCourseCertificateController(IStuCourseCertificateService certificateService)
        {
            _certificateService = certificateService;
        }

        /// <summary>
        /// Tạo chứng chỉ hoàn thành khóa học cho user hiện tại
        /// </summary>
        /// <param name="courseId">ID của khóa học</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin chứng chỉ đã được tạo</returns>
        [HttpPost("course/{courseId:long}")]
        [RequiredPermission("CERTIFICATE_GENERATE")]
        public async Task<ActionResult<ApiResponse<StuCourseCertificateResponse>>> GenerateCertificate(
            [FromRoute] long courseId,
            CancellationToken cancellationToken = default)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponse<StuCourseCertificateResponse>.Unauthorized("Người dùng chưa được xác thực"));
            }

            var result = await _certificateService.GenerateCertificateAsync(userId, courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách chứng chỉ có phân trang của user đang đăng nhập
        /// </summary>
        /// <param name="request">Thông tin phân trang và tìm kiếm</param>
        /// <param name="courseId">Filter theo courseId (optional)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách chứng chỉ có phân trang</returns>
        [HttpGet]
        [RequiredPermission("CERTIFICATE_VIEW")]
        public async Task<ActionResult<ApiResponse<PagedResult<StuCourseCertificateResponse>>>> GetPaged(
            [FromQuery] PagedRequest request,
            [FromQuery] long? courseId = null,
            [FromQuery] CertificateFilterRequest? filter = null,
            CancellationToken cancellationToken = default)
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized(ApiResponse<PagedResult<StuCourseCertificateResponse>>.Unauthorized("Người dùng chưa được xác thực"));
            }

            var result = await _certificateService.GetPagedAsync(request, currentUserId, courseId, filter, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}

