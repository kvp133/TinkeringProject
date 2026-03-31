using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    /// <summary>
    /// Assigns a single role to multiple users.
    /// </summary>
    public class MapUsersToRoleRequest
    {
        [Required(ErrorMessage = "RoleId là bắt buộc")]
        public string RoleId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh sách UserId là bắt buộc")]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 UserId")]
        public List<string> UserIds { get; set; } = new List<string>();
    }

    /// <summary>
    /// Assigns multiple roles to a single user.
    /// </summary>
    public class MapUserToRolesRequest
    {
        [Required(ErrorMessage = "UserId là bắt buộc")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh sách RoleId là bắt buộc")]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 RoleId")]
        public List<string> RoleIds { get; set; } = new List<string>();
    }

    /// <summary>
    /// Batch mapping: multiple users with multiple roles.
    /// </summary>
    public class MapUsersRolesRequest
    {
        [Required(ErrorMessage = "Danh sách mapping là bắt buộc")]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 mapping")]
        public List<UserRoleMapping> Mappings { get; set; } = new List<UserRoleMapping>();
    }

    public class UserRoleMapping
    {
        [Required(ErrorMessage = "UserId là bắt buộc")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh sách RoleId là bắt buộc")]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 RoleId")]
        public List<string> RoleIds { get; set; } = new List<string>();
    }

    public class MapUsersRolesResponse
    {
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<UserRoleResult> Results { get; set; } = new List<UserRoleResult>();
    }

    public class UserRoleResult
    {
        public string UserId { get; set; } = string.Empty;
        public string? UserEmail { get; set; }
        public List<string> AssignedRoles { get; set; } = new List<string>();
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}

