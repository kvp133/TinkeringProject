using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using System.Security.Claims;
using Tinkering.Application.Services;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;
using Microsoft.AspNetCore.Http;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Yêu cầu đăng nhập
    public class UserController : ControllerBase
    {
        private readonly ISysUserService _userService;

        public UserController(ISysUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [RequiredPermission("USER_GETUSER")]
        public async Task<IActionResult> GetUsers([FromQuery] PagedRequest request, [FromQuery] UserFilterRequest? filter, CancellationToken cancellationToken)
        {
            if (filter == null)
            {
                filter = new UserFilterRequest();
            }
            // Nếu FlagActive không có value, service sẽ tìm cả 2 trạng thái (true và false)
            var result = await _userService.GetPagedAsync(request, filter, cancellationToken);
            return Ok(ApiResponse<PagedResult<SysUserResponse>>.Success(result));
        }

        [HttpGet("profile")]
        [RequiredPermission("USER_GETPROFILE")]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var firstName = User.FindFirst("FirstName")?.Value;
            var lastName = User.FindFirst("LastName")?.Value;
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            var permissions = User.FindAll("Permission").Select(c => c.Value).ToList();

            var profileData = new
            {
                UserId = userId,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Roles = roles,
                Permissions = permissions
            };

            return Ok(ApiResponse<object>.Success(profileData, "Profile retrieved successfully"));
        }

        [AllowAnonymous]
        [HttpGet("instructor-profile/by-name/{slug}")]
        public async Task<IActionResult> GetInstructorProfileByName([FromRoute] string slug, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return BadRequest(ApiResponse<InstructorProfileResponse>.BadRequest("Slug không được để trống"));
            }

            try
            {
                var profile = await _userService.GetInstructorProfileBySlugAsync(slug, cancellationToken);
                if (profile == null)
                {
                    return NotFound(ApiResponse<InstructorProfileResponse>.NotFound("Không tìm thấy giảng viên"));
                }

                return Ok(ApiResponse<InstructorProfileResponse>.Success(profile, "Lấy thông tin giảng viên thành công"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<InstructorProfileResponse>.BadRequest(ex.Message));
            }
        }

        [HttpGet("me")]
        [RequiredPermission("USER_GETME")]
        public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
        {
            try
            {
                var me = await _userService.GetCurrentAsync(User, cancellationToken);
                return Ok(ApiResponse<SysUserResponse>.Success(me, "Lấy thông tin người dùng thành công"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse.NotFound(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.Error($"Lỗi lấy thông tin user: {ex.Message}"));
            }
        }

        [RequiredPermission("USER_GETBYID")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
        {
            var user = await _userService.GetByIdAsync(id, cancellationToken);
            if (user == null) return NotFound(ApiResponse.NotFound("User not found"));
            return Ok(ApiResponse<SysUserResponse>.Success(user));
        }

        [RequiredPermission("USER_CREATE")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SysUserCreateRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse.Error(errors));
            }
            var created = await _userService.CreateAsync(request, cancellationToken);
            return Ok(ApiResponse<SysUserResponse>.Success(created, "User created"));
        }

        [RequiredPermission("USER_UPDATE")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] SysUserUpdateRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse.Error(errors));
            }
            var updated = await _userService.UpdateAsync(id, request, cancellationToken);
            return Ok(ApiResponse<SysUserResponse>.Success(updated, "User updated"));
        }

        [RequiredPermission("USER_DELETE")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
        {
            await _userService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResponse.Success("User deleted"));
        }

        [HttpPost("{id}/change-password")]
        [RequiredPermission("USER_CHANGEPASSWORD")]
        public async Task<IActionResult> ChangePassword([FromRoute] string id, [FromBody] SysUserChangePasswordRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse.Error(errors));
            }

            try
            {
                await _userService.ChangePasswordAsync(id, request, cancellationToken);
                return Ok(ApiResponse.Success("Đổi mật khẩu thành công"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse.NotFound(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse.BadRequest(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.InternalServerError($"Lỗi khi đổi mật khẩu: {ex.Message}"));
            }
        }

        [HttpPut("me")]
        [RequiredPermission("USER_UPDATEME")]
        public async Task<IActionResult> UpdateMe([FromBody] SysUserSelfUpdateRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse.Error(errors));
            }
            var updated = await _userService.UpdateSelfAsync(User, request, cancellationToken);
            return Ok(ApiResponse<SysUserResponse>.Success(updated, "Profile updated"));
        }

        [HttpPost("me/avatar")]
        [RequestSizeLimit(104857600)] // 100MB
        [Consumes("multipart/form-data")]
        [RequiredPermission("USER_CHANGEMYAVTAR")]
        public async Task<IActionResult> ChangeMyAvatar([FromForm] global::Tinkering.Application.Models.DTO.UploadAvatarRequest request, CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0) return BadRequest(ApiResponse.BadRequest("File rỗng"));
            var updated = await _userService.ChangeAvatarAsync(User, request.File, cancellationToken);
            return Ok(ApiResponse<SysUserResponse>.Success(updated, "Avatar updated"));
        }

        [HttpPost("{id}/avatar")]
        [RequestSizeLimit(104857600)] // 100MB
        [Consumes("multipart/form-data")]
        [RequiredPermission("USER_CHANGEUSERAVTAR")]
        public async Task<IActionResult> ChangeUserAvatar([FromRoute] string id, [FromForm] global::Tinkering.Application.Models.DTO.UploadAvatarRequest request, CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0) return BadRequest(ApiResponse.BadRequest("File rỗng"));
            var updated = await _userService.ChangeAvatarByIdAsync(id, request.File, cancellationToken);
            return Ok(ApiResponse<SysUserResponse>.Success(updated, "Avatar updated"));
        }
    }
}
