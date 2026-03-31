using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class StuCourseRatingProfile : Profile
    {
        public StuCourseRatingProfile()
        {
            // Map from Entity to Response DTO
            CreateMap<Stu_CourseRating, CourseRatingResponse>()
                .ForMember(dest => dest.FullName, opt => opt.Ignore()) // Will be set manually in service
                .ForMember(dest => dest.AvatarUrl, opt => opt.Ignore()); // Will be set manually in service

            // Map from Request DTO to Entity
            CreateMap<CreateCourseRatingRequest, Stu_CourseRating>()
                .ForMember(dest => dest.RatingId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.RatingDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.HelpfulCount, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdDTime, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CreateBy, opt => opt.Ignore())
                .ForMember(dest => dest.FlagActive, opt => opt.MapFrom(src => true));
        }
    }
}

