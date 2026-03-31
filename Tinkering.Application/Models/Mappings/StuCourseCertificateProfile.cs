using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class StuCourseCertificateProfile : Profile
    {
        public StuCourseCertificateProfile()
        {
            // Map from Entity to Response DTO
            CreateMap<Stu_CourseCertificate, StuCourseCertificateResponse>()
                .ForMember(dest => dest.Course, opt => opt.MapFrom(src => src.Course != null 
                    ? new CertificateCourseInfo
                    {
                        CourseID = src.Course.CourseID,
                        CourseTitle = src.Course.CourseTitle,
                        Slug = src.Course.Slug,
                        Status = (CourseStatusDto)src.Course.Status
                    } 
                    : null));
        }
    }
}

