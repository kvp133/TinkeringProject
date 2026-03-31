using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models.Common;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/mst-location")]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _service;

        public LocationController(ILocationService service)
        {
            _service = service;
        }

        [HttpGet("provinces")]
        public async Task<ActionResult<ApiResponse<List<MstProviceDtos>>>> GetAllProvince(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllProvinceActiveAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("wards/{id}")]
        public async Task<ActionResult<ApiResponse<List<MstWardDtos>>>> GetWardByProvinceCode(string id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByProvinceCodeActiveAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}


