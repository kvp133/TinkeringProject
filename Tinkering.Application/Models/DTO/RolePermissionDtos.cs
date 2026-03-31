using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    /// <summary>
    /// Represents a role with its assigned permissions.
    /// </summary>
    public class RolePermissionDto
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
    }

    /// <summary>
    /// Request to assign a set of permissions to a role.
    /// </summary>
    public class MapRolePermissionRequest
    {
        [Required(ErrorMessage = "RoleId là bắt buộc")]
        public string RoleId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh sách PermissionCode là bắt buộc")]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 PermissionCode")]
        public List<string> PermissionCodes { get; set; } = new List<string>();
    }
}

