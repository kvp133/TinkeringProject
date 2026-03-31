using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    public class Mst_CourseModule : IBaseModel
    {
        [Key]
        public long CourseModuleID { get; set; }
        public int OrderIdx { get; set; } // Sort by orderIdx
        public long CourseID { get; set; } // Course ID
        public string CourseModuleTitle { get; set; } // Title
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; }
        public bool FlagActive { get; set; } = true;
    }
}
