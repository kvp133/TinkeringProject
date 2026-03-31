using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    [Table("Mst_Ward")]
    public class Mst_Ward : IBaseModel
    {
        [Key]
        [StringLength(255)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        public string NameEn { get; set; } = string.Empty;

        [StringLength(255)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(255)]
        public string FullNameEn { get; set; } = string.Empty;

        [StringLength(255)]
        public string CodeName { get; set; } = string.Empty;

        [StringLength(255)]
        public string ProvinceCode { get; set; } = string.Empty;

        public int AdministrativeUnitId { get; set; }

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}
