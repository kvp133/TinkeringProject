using System;

namespace Tinkering.Domain.Models
{
    public class Sys_Permission : IBaseModel
    {
        
        public string PermissionCode { get; set; } = string.Empty;
        public string PermissionName { get; set; } = string.Empty;
        // Audit fields
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = "system";
        public bool FlagActive { get; set; } = true;
    }
}
