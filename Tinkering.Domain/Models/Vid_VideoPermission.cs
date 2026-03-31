using System;

namespace Tinkering.Domain.Models
{
    public class Vid_VideoPermission : IBaseModel
    {
        public long VideoPermissionId { get; set; }
        public long VideoId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public VideoPermissionType PermissionType { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Mst_Video? Video { get; set; }

        // Audit fields from IBaseModel
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;

        public enum VideoPermissionType
        {
            View = 1,
            Download = 2,
            Edit = 3,
            Delete = 4
        }
    }
}
