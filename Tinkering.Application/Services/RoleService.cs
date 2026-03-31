using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRolePermissionRepository _rolePermissionRepo;
        private readonly IBaseRepository<Sys_Permission> _permissionRepo;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;

        public RoleService(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IRolePermissionRepository rolePermissionRepo,
            IBaseRepository<Sys_Permission> permissionRepo,
            IMapper mapper,
            ICurrentUserService currentUser)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _rolePermissionRepo = rolePermissionRepo;
            _permissionRepo = permissionRepo;
            _mapper = mapper;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Retrieves all roles (not paginated).
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of roles.</returns>
        public async Task<ApiResponse<List<RoleDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var roles = await _roleManager.Roles.ToListAsync(cancellationToken);
                var mapped = _mapper.Map<List<RoleDto>>(roles);
                return ApiResponse<List<RoleDto>>.Success(mapped, "Lấy danh sách role thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<RoleDto>>.Error($"Lỗi lấy danh sách role: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Retrieves all active roles.
        /// </summary>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a list of active roles.</returns>
        public async Task<ApiResponse<List<RoleDto>>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var roles = await _roleManager.Roles
                    .Where(r => r.FlagActive)
                    .ToListAsync(cancellationToken);
                var mapped = _mapper.Map<List<RoleDto>>(roles);
                return ApiResponse<List<RoleDto>>.Success(mapped, "Lấy danh sách role active thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<RoleDto>>.Error($"Lỗi lấy danh sách role active: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of roles with optional active filter.
        /// </summary>
        /// <param name="request">Pagination and search options.</param>
        /// <param name="flagActive">Optional filter by active status.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing a paged list of roles.</returns>
        public async Task<ApiResponse<PagedResult<RoleDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _roleManager.Roles.AsQueryable();

                if (flagActive.HasValue)
                {
                    query = query.Where(r => r.FlagActive == flagActive.Value);
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(r => r.Name.Contains(request.SearchTerm) || 
                                           (r.Description != null && r.Description.Contains(request.SearchTerm)));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "name":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.Name)
                                : query.OrderBy(x => x.Name);
                            break;
                        case "createdtime":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderBy(x => x.Name);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.Name);
                }

                var skip = (request.PageNumber - 1) * request.PageSize;
                var roles = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var mapped = _mapper.Map<List<RoleDto>>(roles);
                var result = new PagedResult<RoleDto>
                {
                    Data = mapped,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return ApiResponse<PagedResult<RoleDto>>.Success(result, "Lấy danh sách role phân trang thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<RoleDto>>.Error($"Lỗi lấy danh sách role phân trang: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Retrieves role details by id with an option to include permissions.
        /// </summary>
        /// <param name="id">Role identifier.</param>
        /// <param name="includePermissions">Whether to include role permissions in the response.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the role details.</returns>
        public async Task<ApiResponse<RoleDto>> GetByIdAsync(string id, bool includePermissions = false, CancellationToken cancellationToken = default)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return ApiResponse<RoleDto>.NotFound($"Không tìm thấy Role với id {id}");
                }

                var roleDto = _mapper.Map<RoleDto>(role);

                if (includePermissions)
                {
                    var rolePermissions = await _rolePermissionRepo.GetByRoleIdAsync(id, cancellationToken);
                    var permissionCodes = rolePermissions.Select(rp => rp.PermissionCode).ToList();
                    
                    if (permissionCodes.Any())
                    {
                        var permissions = await _permissionRepo.FindAsync(
                            p => permissionCodes.Contains(p.PermissionCode) && p.FlagActive, 
                            cancellationToken);
                        roleDto.Permissions = _mapper.Map<List<PermissionDto>>(permissions);
                    }
                    else
                    {
                        roleDto.Permissions = new List<PermissionDto>();
                    }
                }

                return ApiResponse<RoleDto>.Success(roleDto, "Lấy chi tiết role thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RoleDto>.Error($"Lỗi lấy chi tiết role: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Creates a new role.
        /// </summary>
        /// <param name="request">Role creation payload.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the created role.</returns>
        public async Task<ApiResponse<RoleDto>> CreateAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if role name already exists
                var existingRole = await _roleManager.FindByNameAsync(request.Name);
                if (existingRole != null)
                {
                    return ApiResponse<RoleDto>.Error($"Role với tên '{request.Name}' đã tồn tại", 409);
                }

                var currentUser = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId() ?? "System";
                var role = new ApplicationRole
                {
                    Name = request.Name,
                    Description = request.Description,
                    CreateBy = currentUser,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };

                var result = await _roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return ApiResponse<RoleDto>.Error($"Lỗi tạo role: {errors}", 400);
                }

                var roleDto = _mapper.Map<RoleDto>(role);
                return ApiResponse<RoleDto>.Success(roleDto, "Tạo role thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RoleDto>.Error($"Lỗi tạo role: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Updates an existing role.
        /// </summary>
        /// <param name="request">Role update payload.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the updated role.</returns>
        public async Task<ApiResponse<RoleDto>> UpdateAsync(UpdateRoleRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(request.Id);
                if (role == null)
                {
                    return ApiResponse<RoleDto>.NotFound($"Không tìm thấy Role với id {request.Id}");
                }

                // Check if name changed and new name already exists
                if (role.Name != request.Name)
                {
                    var existingRole = await _roleManager.FindByNameAsync(request.Name);
                    if (existingRole != null && existingRole.Id != request.Id)
                    {
                        return ApiResponse<RoleDto>.Error($"Role với tên '{request.Name}' đã tồn tại", 409);
                    }
                }

                var currentUser = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId();
                role.Name = request.Name;
                role.Description = request.Description;
                role.FlagActive = request.FlagActive;
                role.LogUpdBy = currentUser;
                role.LogUpdDTime = DateTime.UtcNow;

                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return ApiResponse<RoleDto>.Error($"Lỗi cập nhật role: {errors}", 400);
                }

                var roleDto = _mapper.Map<RoleDto>(role);
                return ApiResponse<RoleDto>.Success(roleDto, "Cập nhật role thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RoleDto>.Error($"Lỗi cập nhật role: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Soft-deletes a role by setting it inactive.
        /// </summary>
        /// <param name="id">Role identifier.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response indicating the result.</returns>
        public async Task<ApiResponse> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return ApiResponse.NotFound($"Không tìm thấy Role với id {id}");
                }

                // Soft delete: Set FlagActive = false
                var currentUser = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId();
                role.FlagActive = false;
                role.LogUpdBy = currentUser;
                role.LogUpdDTime = DateTime.UtcNow;

                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return ApiResponse.Error($"Lỗi xóa role: {errors}", 400);
                }

                return ApiResponse.Success("Xóa role thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.Error($"Lỗi xóa role: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Assigns a set of permissions to a role (replace strategy).
        /// </summary>
        /// <param name="request">Mapping request with permission codes.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response containing the role and assigned permissions.</returns>
        public async Task<ApiResponse<RolePermissionDto>> MapRolePermissionsAsync(MapRolePermissionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate role exists
                var role = await _roleManager.FindByIdAsync(request.RoleId);
                if (role == null)
                {
                    return ApiResponse<RolePermissionDto>.NotFound($"Không tìm thấy Role với id {request.RoleId}");
                }

                if (!role.FlagActive)
                {
                    return ApiResponse<RolePermissionDto>.Error("Không thể gán permission cho role đã bị vô hiệu hóa", 400);
                }

                // Validate all permission codes exist and are active
                var distinctCodes = request.PermissionCodes.Distinct().ToList();
                foreach (var code in distinctCodes)
                {
                    var permission = await _permissionRepo.GetByIdAsync(code);
                    if (permission == null)
                    {
                        return ApiResponse<RolePermissionDto>.Error($"Không tìm thấy Permission với code '{code}'", 404);
                    }
                    if (!permission.FlagActive)
                    {
                        return ApiResponse<RolePermissionDto>.Error($"Permission '{code}' đã bị vô hiệu hóa", 400);
                    }
                }

                // Replace strategy: Remove all old, add new
                var currentUser = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId() ?? "System";
                await _rolePermissionRepo.ReplaceRolePermissionsAsync(request.RoleId, distinctCodes, currentUser);

                // Get updated permissions
                var permissions = await _permissionRepo.FindAsync(
                    p => distinctCodes.Contains(p.PermissionCode) && p.FlagActive);
                var permissionDtos = _mapper.Map<List<PermissionDto>>(permissions);

                var result = new RolePermissionDto
                {
                    RoleId = role.Id,
                    RoleName = role.Name ?? "",
                    Permissions = permissionDtos
                };

                return ApiResponse<RolePermissionDto>.Success(result, "Gán permissions cho role thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RolePermissionDto>.Error($"Lỗi gán permissions cho role: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Assigns a role to multiple users.
        /// </summary>
        /// <param name="request">Mapping request with user ids.</param>
        /// <param name="cancellationToken">Token to observe while waiting for the task to complete.</param>
        /// <returns>API response indicating the result.</returns>
        public async Task<ApiResponse> MapUsersToRoleAsync(MapUsersToRoleRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate role exists
                var role = await _roleManager.FindByIdAsync(request.RoleId);
                if (role == null)
                {
                    return ApiResponse.NotFound($"Không tìm thấy Role với id {request.RoleId}");
                }

                if (!role.FlagActive)
                {
                    return ApiResponse.Error("Không thể gán users cho role đã bị vô hiệu hóa", 400);
                }

                var userIds = request.UserIds.Distinct().ToList();
                var users = new List<ApplicationUser>();
                var notFoundUsers = new List<string>();

                foreach (var userId in userIds)
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user == null)
                    {
                        notFoundUsers.Add(userId);
                    }
                    else if (user.FlagActive)
                    {
                        users.Add(user);
                    }
                }

                if (notFoundUsers.Any())
                {
                    return ApiResponse.Error($"Không tìm thấy users với ids: {string.Join(", ", notFoundUsers)}", 404);
                }

                if (!users.Any())
                {
                    return ApiResponse.Error("Không có user nào hợp lệ để gán role", 400);
                }

                // Enforce single-role per user: remove existing roles then add this role
                foreach (var user in users)
                {
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    if (currentRoles.Any())
                    {
                        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                        if (!removeResult.Succeeded)
                        {
                            var errors = string.Join(", ", removeResult.Errors.Select(e => e.Description));
                            return ApiResponse.Error($"Lỗi bỏ role cũ của user {user.Email}: {errors}", 400);
                        }
                    }

                    var addResult = await _userManager.AddToRoleAsync(user, role.Name!);
                    if (!addResult.Succeeded)
                    {
                        var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                        return ApiResponse.Error($"Lỗi gán role cho user {user.Email}: {errors}", 400);
                    }
                }

                return ApiResponse.Success($"Gán role '{role.Name}' cho {users.Count} user(s) thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.Error($"Lỗi gán users cho role: {ex.Message}", 500);
            }
        }
        
    }
}

