using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    [Table("Mst_Administrative_Units")]
    public class Mst_Administrative_Units : IBaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(255)]
        public string FullNameEn { get; set; } = string.Empty;

        [StringLength(255)]
        public string ShortName { get; set; } = string.Empty;

        [StringLength(255)]
        public string ShortNameEn { get; set; } = string.Empty;

        [StringLength(255)]
        public string CodeName { get; set; } = string.Empty;

        [StringLength(255)]
        public string CodeNameEn { get; set; } = string.Empty;

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}
