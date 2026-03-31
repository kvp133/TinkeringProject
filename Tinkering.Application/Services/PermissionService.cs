using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.Application.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IBaseRepository<Sys_Permission> _repo;
        private readonly IMapper _mapper;

        public PermissionService(IBaseRepository<Sys_Permission> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        /// <summary>
        /// Retrieves all active permissions.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the list of active permissions.</returns>
        public async Task<ApiResponse<List<PermissionDto>>> GetActivePermissionsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _repo.FindAsync(x => x.FlagActive, cancellationToken);
                var mapped = _mapper.Map<List<PermissionDto>>(data);
                return ApiResponse<List<PermissionDto>>.Success(mapped, "Lấy danh sách permission active thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<PermissionDto>>.Error($"Lỗi lấy danh sách permission active: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Retrieves all permissions.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the list of permissions.</returns>
        public async Task<ApiResponse<List<PermissionDto>>> GetAllPermissionsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _repo.GetAllAsync(cancellationToken);
                var mapped = _mapper.Map<List<PermissionDto>>(data);
                return ApiResponse<List<PermissionDto>>.Success(mapped, "Lấy danh sách tất cả permission thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<PermissionDto>>.Error($"Lỗi lấy danh sách permission: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Retrieves a permission by its code.
        /// </summary>
        /// <param name="permissionCode">Unique permission code.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the permission details.</returns>
        public async Task<ApiResponse<PermissionDto>> GetByCodeAsync(string permissionCode, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(permissionCode))
                {
                    return ApiResponse<PermissionDto>.BadRequest("PermissionCode không được để trống");
                }

                var item = await _repo.GetByIdAsync(permissionCode, cancellationToken);
                if (item == null)
                {
                    return ApiResponse<PermissionDto>.NotFound($"Không tìm thấy Permission với code {permissionCode}");
                }

                var mapped = _mapper.Map<PermissionDto>(item);
                return ApiResponse<PermissionDto>.Success(mapped, "Lấy chi tiết permission thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PermissionDto>.Error($"Lỗi lấy chi tiết permission: {ex.Message}", 500);
            }
        }
    }
}

