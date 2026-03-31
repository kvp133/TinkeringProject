using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Application.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Tinkering.Domain.Models.Common;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/mst-languages")]
    public class MstLanguageController : ControllerBase
    {
        private readonly IMstLanguageService _service;

        public MstLanguageController(IMstLanguageService service)
        {
            _service = service;
        }

        [HttpGet]
        [RequiredPermission("MSTLANGUAGE_GETALL")]
        public async Task<ActionResult<ApiResponse<List<MstLanguageDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<List<MstLanguageDto>>>> GetAllActive(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllActiveAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("paged")]
        [RequiredPermission("MSTLANGUAGE_GETPAGED")]
        public async Task<ActionResult<ApiResponse<PagedResult<MstLanguageDto>>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            [FromQuery] bool? flagActive = null,
            CancellationToken cancellationToken = default)
        {
            var request = new PagedRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _service.GetPagedAsync(request, flagActive, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{languageCode}")]
        [RequiredPermission("MSTLANGUAGE_GETBYID")]
        public async Task<ActionResult<ApiResponse<MstLanguageDto>>> GetById(string languageCode, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(languageCode, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [RequiredPermission("MSTLANGUAGE_CREATE")]
        public async Task<ActionResult<ApiResponse<MstLanguageDto>>> Create([FromBody] CreateMstLanguageRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{languageCode}")]
        [RequiredPermission("MSTLANGUAGE_UPDATE")]
        public async Task<ActionResult<ApiResponse<MstLanguageDto>>> Update(string languageCode, [FromBody] UpdateMstLanguageRequest request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(request.LanguageCode) && request.LanguageCode != languageCode)
            {
                return BadRequest(ApiResponse<MstLanguageDto>.BadRequest("LanguageCode trong body không khớp với route"));
            }

            request.LanguageCode = languageCode;
            var result = await _service.UpdateAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{languageCode}")]
        [RequiredPermission("MSTLANGUAGE_DELETE")]
        public async Task<ActionResult<ApiResponse>> Delete(string languageCode, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(languageCode, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("sync-from-judge0")]
        public async Task<ActionResult<ApiResponse<List<MstLanguageDto>>>> SyncFromJudge0(CancellationToken cancellationToken)
        {
            var result = await _service.SyncFromJudge0Async(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
