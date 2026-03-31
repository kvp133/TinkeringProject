namespace Tinkering.Application.Models.DTO
{
    public class StuCourseCertificateResponse
    {
        public long CertificateId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public long CourseID { get; set; }
        public string CertificateCode { get; set; } = string.Empty;
        public string? CertificateUrl { get; set; }
        public DateTime IssuedDate { get; set; }
        public CertificateCourseInfo? Course { get; set; }
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; }
    }

    public class CertificateCourseInfo
    {
        public long CourseID { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public CourseStatusDto Status { get; set; }
    }

    public class CertificateFilterRequest
    {
        public bool? FlagActive { get; set; }
    }
}

