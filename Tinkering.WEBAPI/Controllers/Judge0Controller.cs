using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/judge0")]
    public class Judge0Controller : ControllerBase
    {
        private readonly IJudge0Service _judge0Service;

        public Judge0Controller(IJudge0Service judge0Service)
        {
            _judge0Service = judge0Service;
        }

        [HttpGet("languages")]
        public async Task<ActionResult<ApiResponse<List<Judge0Language>>>> GetLanguages(CancellationToken cancellationToken)
        {
            var result = await _judge0Service.GetAllLanguagesAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}


