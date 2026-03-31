using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Services;
using Tinkering.Application.Models.MstCategory;
using Microsoft.AspNetCore.Authorization;
using Tinkering.Domain.Models.Common;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/mst-categories")]
    public class MstCategoryController : ControllerBase
    {
        private readonly IMstCategoryService _service;

        public MstCategoryController(IMstCategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<MstCategoryDto>>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<List<MstCategoryDto>>>> GetAllActive(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllActiveAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("paged")]
        [RequiredPermission("MSTCATEGORY_GETPAGED")]
        public async Task<ActionResult<ApiResponse<PagedResult<MstCategoryDto>>>> GetPaged(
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
        public async Task<ActionResult<ApiResponse<MstCategoryDto>>> GetById(long id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [RequiredPermission("MSTCATEGORY_CREATE")]
        public async Task<ActionResult<ApiResponse<MstCategoryDto>>> Create([FromBody] CreateMstCategoryRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id:long}")]
        [RequiredPermission("MSTCATEGORY_UPDATE")]
        public async Task<ActionResult<ApiResponse<MstCategoryDto>>> Update(long id, [FromBody] UpdateMstCategoryRequest request, CancellationToken cancellationToken)
        {
            if (request.CategoryID != 0 && request.CategoryID != id)
            {
                return BadRequest(ApiResponse<MstCategoryDto>.BadRequest("CategoryID trong body không khớp với route"));
            }

            request.CategoryID = id;
            var result = await _service.UpdateAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id:long}")]
        [RequiredPermission("MSTCATEGORY_DELETE")]
        public async Task<ActionResult<ApiResponse>> Delete(long id, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}
