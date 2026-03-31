using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    /// <summary>
    /// Represents a role exposed via the API layer.
    /// </summary>
    public class RoleDto
    {
        /// <summary>
        /// Role identifier.
        /// </summary>
        public string Id { get; set; } = string.Empty;
        /// <summary>
        /// Role name.
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Optional role description.
        /// </summary>
        public string? Description { get; set; }
        /// <summary>
        /// UTC timestamp when the role was created.
        /// </summary>
        public DateTime CreateDTime { get; set; }
        /// <summary>
        /// User who created the role.
        /// </summary>
        public string CreateBy { get; set; } = string.Empty;
        /// <summary>
        /// UTC timestamp when the role was last updated.
        /// </summary>
        public DateTime? LogUpdDTime { get; set; }
        /// <summary>
        /// User who last updated the role.
        /// </summary>
        public string? LogUpdBy { get; set; }
        /// <summary>
        /// Indicates whether the role is active.
        /// </summary>
        public bool FlagActive { get; set; }
        /// <summary>
        /// Optional list of permissions assigned to this role.
        /// </summary>
        public List<PermissionDto>? Permissions { get; set; }
    }

    /// <summary>
    /// Request to create a role.
    /// </summary>
    public class CreateRoleRequest
    {
        [Required]
        [StringLength(256, ErrorMessage = "Tên role không được vượt quá 256 ký tự")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// Request to update an existing role.
    /// </summary>
    public class UpdateRoleRequest
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required]
        [StringLength(256, ErrorMessage = "Tên role không được vượt quá 256 ký tự")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
        public string? Description { get; set; }

        public bool FlagActive { get; set; } = true;
    }
}

