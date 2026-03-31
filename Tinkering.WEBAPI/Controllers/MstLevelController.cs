using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Application.Models.MstLevel;
using Microsoft.AspNetCore.Authorization;
using Tinkering.Domain.Models.Common;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/mst-levels")]
    public class MstLevelController : ControllerBase
    {
        private readonly IMstLevelService _service;

        public MstLevelController(IMstLevelService service)
        {
            _service = service;
        }

        [HttpGet]
        [RequiredPermission("MSTLEVEL_GETALL")]
        public async Task<ActionResult<ApiResponse<List<MstLevelDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
        //[RequiredPermission("MSTLEVEL_GETALLACTIVE")]
        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<List<MstLevelDto>>>> GetAllActive(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllActiveAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [RequiredPermission("MSTLEVEL_GETPAGED")]
        [HttpGet("paged")]
        public async Task<ActionResult<ApiResponse<PagedResult<MstLevelDto>>>> GetPaged(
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

        [HttpGet("{id:long}")]
        [RequiredPermission("MSTLEVEL_GETBYID")]
        public async Task<ActionResult<ApiResponse<MstLevelDto>>> GetById(long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [RequiredPermission("MSTLEVEL_CREATE")]
        
        public async Task<ActionResult<ApiResponse<MstLevelDto>>> Create([FromBody] CreateMstLevelRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id:long}")]
        [RequiredPermission("MSTLEVEL_UPDATE")]
        public async Task<ActionResult<ApiResponse<MstLevelDto>>> Update(long id, [FromBody] UpdateMstLevelRequest request, CancellationToken cancellationToken)
        {
            if (request.LevelID != 0 && request.LevelID != id)
            {
                return BadRequest(ApiResponse<MstLevelDto>.BadRequest("LevelID trong body không khớp với route"));
            }

            request.LevelID = id;
            var result = await _service.UpdateAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id:long}")]
        [RequiredPermission("MSTLEVEL_DELETE")]
        public async Task<ActionResult<ApiResponse>> Delete(long id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}


