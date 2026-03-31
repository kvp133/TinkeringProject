using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tinkering.Infrastructure.Models
{
    [Table("Sys_Role")]
    public class ApplicationRole : IdentityRole, IBaseModel
    {
        public string? Description { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public bool FlagActive { get; set; } = true;
    }
}
