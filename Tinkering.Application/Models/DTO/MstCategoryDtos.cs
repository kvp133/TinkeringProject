using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.MstCategory
{
    public class MstCategoryDto
    {
        public long CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool FlagActive { get; set; }
        public DateTime CreateDTime { get; set; }
        public DateTime? LogUpdDTime { get; set; }
    }

    public class CreateMstCategoryRequest
    {
        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;
    }

    public class UpdateMstCategoryRequest
    {
        [Required]
        public long CategoryID { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        public bool FlagActive { get; set; } = true;
    }
}
