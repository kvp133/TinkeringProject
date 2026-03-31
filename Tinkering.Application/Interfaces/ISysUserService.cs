using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;
using Microsoft.AspNetCore.Http;

namespace Tinkering.Application.Services
{
    public interface ISysUserService
    {
        Task<PagedResult<SysUserResponse>> GetPagedAsync(PagedRequest request, UserFilterRequest? filter = null, CancellationToken cancellationToken = default);
        Task<SysUserResponse?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task<SysUserResponse> CreateAsync(SysUserCreateRequest request, CancellationToken cancellationToken = default);
        Task<SysUserResponse> UpdateAsync(string id, SysUserUpdateRequest request, CancellationToken cancellationToken = default);
        Task<SysUserResponse> UpdateSelfAsync(ClaimsPrincipal user, SysUserSelfUpdateRequest request, CancellationToken cancellationToken = default);
        Task DeleteAsync(string id, CancellationToken cancellationToken = default);
        Task ChangePasswordAsync(string id, SysUserChangePasswordRequest request, CancellationToken cancellationToken = default);
        Task<SysUserResponse> GetCurrentAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
        Task<SysUserResponse> ChangeAvatarAsync(ClaimsPrincipal user, IFormFile file, CancellationToken cancellationToken = default);
        Task<SysUserResponse> ChangeAvatarByIdAsync(string id, IFormFile file, CancellationToken cancellationToken = default);
        Task<InstructorProfileResponse?> GetInstructorProfileBySlugAsync(string slug, CancellationToken cancellationToken = default);
    }
}
