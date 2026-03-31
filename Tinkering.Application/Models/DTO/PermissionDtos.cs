using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    /// <summary>
    /// Represents a permission exposed via the API layer.
    /// </summary>
    public class PermissionDto
    {
        /// <summary>
        /// Unique code of the permission.
        /// </summary>
        public string PermissionCode { get; set; } = string.Empty;
        /// <summary>
        /// Human-readable name of the permission.
        /// </summary>
        public string PermissionName { get; set; } = string.Empty;
        /// <summary>
        /// UTC timestamp when the permission was created.
        /// </summary>
        public DateTime CreateDTime { get; set; }
        /// <summary>
        /// User who created the permission.
        /// </summary>
        public string CreateBy { get; set; } = string.Empty;
        /// <summary>
        /// Indicates whether the permission is active.
        /// </summary>
        public bool FlagActive { get; set; }
    }
}

