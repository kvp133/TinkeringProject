using System;

namespace Tinkering.Application.Models.DTO
{
    public class MstLanguageDto
    {
        public string LanguageCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? Judge0LanguageId { get; set; }
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; }
    }

    public class CreateMstLanguageRequest
    {
        public string LanguageCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? Judge0LanguageId { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }

    public class UpdateMstLanguageRequest
    {
        public string LanguageCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? Judge0LanguageId { get; set; }
        public string? LogUpdBy { get; set; }
        public bool FlagActive { get; set; }
    }
}
