using System;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Domain.Models
{
    public class Mst_Language : IBaseModel
    {
        [Key]
        public string LanguageCode { get; set; } = string.Empty; // e.g., c, cpp, java, python
        public string Name { get; set; } = string.Empty; // Display name
        public int? Judge0LanguageId { get; set; } // Optional mapping to Judge0

        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}


