using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        /// <summary>
        /// Retrieves a paginated list of roles with optional active filter.
        /// </summary>
        /// <param name="request">Pagination and search options.</param>
        /// <param name="flagActive">Optional filter by active status.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a paged list of roles.</returns>
        [HttpGet]
        [RequiredPermission("ROLE_VIEW")]
        public async Task<ActionResult<ApiResponse<PagedResult<RoleDto>>>> GetPaged(
            [FromQuery] PagedRequest request,
            [FromQuery] bool? flagActive = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _roleService.GetPagedAsync(request, flagActive, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Retrieves all active roles.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of active roles.</returns>
        [HttpGet("active")]
        [RequiredPermission("ROLE_VIEW")]
        public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetActive(CancellationToken cancellationToken = default)
        {
            var result = await _roleService.GetActiveAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Retrieves all roles (not paginated).
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of roles.</returns>
        [HttpGet("all")]
        [RequiredPermission("ROLE_VIEW")]
        public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var result = await _roleService.GetAllAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Retrieves role details by id with an option to include permissions.
        /// </summary>
        /// <param name="id">Role identifier.</param>
        /// <param name="includePermissions">Whether to include role permissions in the response.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the role details.</returns>
        [HttpGet("{id}")]
        [RequiredPermission("ROLE_VIEW")]
        public async Task<ActionResult<ApiResponse<RoleDto>>> GetById(
            string id,
            [FromQuery] bool includePermissions = false,
            CancellationToken cancellationToken = default)
        {
            var result = await _roleService.GetByIdAsync(id, includePermissions, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Creates a new role.
        /// </summary>
        /// <param name="request">Role creation payload.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the created role.</returns>
        [HttpPost]
        [RequiredPermission("ROLE_CREATE")]
        public async Task<ActionResult<ApiResponse<RoleDto>>> Create(
            [FromBody] CreateRoleRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<RoleDto>.BadRequest("Dữ liệu không hợp lệ", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _roleService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Updates an existing role.
        /// </summary>
        /// <param name="id">Role identifier in the route; must match the request body.</param>
        /// <param name="request">Role update payload.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the updated role.</returns>
        [HttpPut("{id}")]
        [RequiredPermission("ROLE_UPDATE")]
        public async Task<ActionResult<ApiResponse<RoleDto>>> Update(
            string id,
            [FromBody] UpdateRoleRequest request,
            CancellationToken cancellationToken = default)
        {
            if (id != request.Id)
            {
                return BadRequest(ApiResponse<RoleDto>.BadRequest("Id trong URL không khớp với id trong body"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<RoleDto>.BadRequest("Dữ liệu không hợp lệ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _roleService.UpdateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Soft-deletes a role by setting it inactive.
        /// </summary>
        /// <param name="id">Role identifier.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response indicating the result.</returns>
        [HttpDelete("{id}")]
        [RequiredPermission("ROLE_DELETE")]
        public async Task<ActionResult<ApiResponse>> Delete(string id, CancellationToken cancellationToken = default)
        {
            var result = await _roleService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Assigns a set of permissions to a role (replace strategy).
        /// </summary>
        /// <param name="roleId">Role identifier in the route; must match the request body.</param>
        /// <param name="request">Mapping request with permission codes.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the role with assigned permissions.</returns>
        [HttpPost("{roleId}/permissions")]
        [RequiredPermission("ROLE_ASSIGN")]
        public async Task<ActionResult<ApiResponse<RolePermissionDto>>> MapRolePermissions(
            string roleId,
            [FromBody] MapRolePermissionRequest request,
            CancellationToken cancellationToken = default)
        {
            if (roleId != request.RoleId)
            {
                return BadRequest(ApiResponse<RolePermissionDto>.BadRequest("RoleId trong URL không khớp với RoleId trong body"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<RolePermissionDto>.BadRequest("Dữ liệu không hợp lệ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _roleService.MapRolePermissionsAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Assigns a role to multiple users.
        /// </summary>
        /// <param name="roleId">Role identifier in the route; must match the request body.</param>
        /// <param name="request">Mapping request with user ids.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response indicating the result.</returns>
        [HttpPost("{roleId}/users")]
        [RequiredPermission("ROLE_ASSIGN")]
        public async Task<ActionResult<ApiResponse>> MapUsersToRole(
            string roleId,
            [FromBody] MapUsersToRoleRequest request,
            CancellationToken cancellationToken = default)
        {
            if (roleId != request.RoleId)
            {
                return BadRequest(ApiResponse.BadRequest("RoleId trong URL không khớp với RoleId trong body"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.BadRequest("Dữ liệu không hợp lệ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _roleService.MapUsersToRoleAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        
    }
}

