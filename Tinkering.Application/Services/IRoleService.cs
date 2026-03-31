using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Services
{
    public interface IRoleService
    {
        /// <summary>
        /// Retrieves all roles (not paginated).
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of roles.</returns>
        Task<ApiResponse<List<RoleDto>>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all active roles.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of active roles.</returns>
        Task<ApiResponse<List<RoleDto>>> GetActiveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a paginated list of roles with optional active filter.
        /// </summary>
        /// <param name="request">Pagination and search options.</param>
        /// <param name="flagActive">Optional filter by active status.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a paged list of roles.</returns>
        Task<ApiResponse<PagedResult<RoleDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default);
        
        /// <summary>
        /// Retrieves role details by id with an option to include permissions.
        /// </summary>
        /// <param name="id">Role identifier.</param>
        /// <param name="includePermissions">Whether to include role permissions in the response.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the role details.</returns>
        Task<ApiResponse<RoleDto>> GetByIdAsync(string id, bool includePermissions = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new role.
        /// </summary>
        /// <param name="request">Role creation payload.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the created role.</returns>
        Task<ApiResponse<RoleDto>> CreateAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing role.
        /// </summary>
        /// <param name="request">Role update payload.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the updated role.</returns>
        Task<ApiResponse<RoleDto>> UpdateAsync(UpdateRoleRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes a role by setting it inactive.
        /// </summary>
        /// <param name="id">Role identifier.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response indicating the result.</returns>
        Task<ApiResponse> DeleteAsync(string id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Assigns a set of permissions to a role (replace strategy).
        /// </summary>
        /// <param name="request">Mapping request with permission codes.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the role and assigned permissions.</returns>
        Task<ApiResponse<RolePermissionDto>> MapRolePermissionsAsync(MapRolePermissionRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Assigns a role to multiple users (each user will only have this one role after the operation).
        /// </summary>
        /// <param name="request">Mapping request with user ids.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response indicating the result.</returns>
        Task<ApiResponse> MapUsersToRoleAsync(MapUsersToRoleRequest request, CancellationToken cancellationToken = default);
    }
}

