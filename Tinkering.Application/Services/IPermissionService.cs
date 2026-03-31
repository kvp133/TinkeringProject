using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Services
{
    public interface IPermissionService
    {
        /// <summary>
        /// Retrieves all active permissions.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the list of active permissions.</returns>
        Task<ApiResponse<List<PermissionDto>>> GetActivePermissionsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all permissions.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the list of permissions.</returns>
        Task<ApiResponse<List<PermissionDto>>> GetAllPermissionsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a permission by its code.
        /// </summary>
        /// <param name="permissionCode">Unique permission code.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the permission details.</returns>
        Task<ApiResponse<PermissionDto>> GetByCodeAsync(string permissionCode, CancellationToken cancellationToken = default);
    }
}

