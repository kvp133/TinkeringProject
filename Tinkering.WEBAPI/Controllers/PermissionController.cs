using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using System.Threading;
using System.Threading.Tasks;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        /// <summary>
        /// Retrieves all active permissions.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of active permissions.</returns>
        [HttpGet("active")]
        [RequiredPermission("PERMISSION_VIEW")]
        public async Task<ActionResult<ApiResponse<List<PermissionDto>>>> GetActivePermissions(CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.GetActivePermissionsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Retrieves all permissions (active and inactive).
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of permissions.</returns>
        [HttpGet]
        [RequiredPermission("PERMISSION_VIEW")]
        public async Task<ActionResult<ApiResponse<List<PermissionDto>>>> GetAllPermissions(CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.GetAllPermissionsAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Retrieves permission details by its code.
        /// </summary>
        /// <param name="permissionCode">Unique permission code.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the permission details.</returns>
        [HttpGet("{permissionCode}")]
        [RequiredPermission("PERMISSION_VIEW")]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> GetByCode(string permissionCode, CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.GetByCodeAsync(permissionCode, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }
    }
}

