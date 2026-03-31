using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.MstLevel
{
    public class MstLevelDto
    {
        public long LevelID { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public string OrderIdx { get; set; } = string.Empty;
        public bool FlagActive { get; set; }
        public DateTime CreateDTime { get; set; }
        public DateTime? LogUpdDTime { get; set; }
    }

    public class CreateMstLevelRequest
    {
        [Required]
        [MaxLength(100)]
        public string LevelName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string OrderIdx { get; set; } = string.Empty;
    }

    public class UpdateMstLevelRequest
    {
        [Required]
        public long LevelID { get; set; }

        [Required]
        [MaxLength(100)]
        public string LevelName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string OrderIdx { get; set; } = string.Empty;

        public bool FlagActive { get; set; } = true;
    }
}


