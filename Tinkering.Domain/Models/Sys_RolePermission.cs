using System;

namespace Tinkering.Domain.Models
{
    public class Sys_RolePermission : IBaseModel
    {
        public string PermissionCode { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;

        // Audit fields
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}