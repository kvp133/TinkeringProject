using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    public class Mst_Lesson : IBaseModel
    {
        [Key]
        public long LessonID { get; set; }
        public int OrderIdx { get; set; } // Sort by index
        public long ModuleID { get; set; } // Moulde Index
        public string Description { get; set; } // Description
        public string LayoutType { get; set; } // Layout Type
        public string LessonTitle { get; set; } // Title
        public DateTime? LogUpdDTime { get; set ; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; }
        public bool FlagActive { get; set; } = true;

        // Navigation
        public virtual ICollection<Cor_LessonPart> LessonParts { get; set; } = new List<Cor_LessonPart>();
    }
}
