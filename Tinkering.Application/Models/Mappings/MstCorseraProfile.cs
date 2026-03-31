using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class MstCorseraProfile : Profile
    {
        public MstCorseraProfile()
        {

            CreateMap<CreateMstCourseRequest, Mst_Course>();

            CreateMap<Mst_Course, CourseInfoResponse>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseID))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : string.Empty))
                .ForMember(dest => dest.LevelName, opt => opt.MapFrom(src => src.Level != null ? src.Level.LevelName : string.Empty))
                .ForMember(dest => dest.LayoutType, opt => opt.MapFrom(src => src.LayoutType ?? string.Empty));

            // Course Reference mappings
            CreateMap<Cor_CourseReference, CourseReferenceResponse>()
                .ForMember(dest => dest.ReferenceId, opt => opt.MapFrom(src => src.ReferenceID))
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseID))
                .ForMember(dest => dest.FileId, opt => opt.MapFrom(src => src.FileId))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.OrderIdx, opt => opt.MapFrom(src => src.OrderIdx))
                .ForMember(dest => dest.FileName, opt => opt.MapFrom(src => src.File != null ? src.File.FileName : string.Empty))
                .ForMember(dest => dest.OriginalFileName, opt => opt.MapFrom(src => src.File != null ? src.File.OriginalFileName : string.Empty))
                .ForMember(dest => dest.ContentType, opt => opt.MapFrom(src => src.File != null ? src.File.ContentType : string.Empty))
                .ForMember(dest => dest.SizeBytes, opt => opt.MapFrom(src => src.File != null ? src.File.SizeBytes : 0))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.File != null ? src.File.Url : null))
                .ForMember(dest => dest.CreateDTime, opt => opt.MapFrom(src => src.CreateDTime));

            CreateMap<CourseReferenceItem, Cor_CourseReference>()
                .ForMember(dest => dest.FileId, opt => opt.MapFrom(src => src.FileId))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.OrderIdx, opt => opt.MapFrom(src => src.OrderIdx))
                .ForMember(dest => dest.ReferenceID, opt => opt.Ignore())
                .ForMember(dest => dest.CourseID, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.File, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdDTime, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDTime, opt => opt.Ignore())
                .ForMember(dest => dest.CreateBy, opt => opt.Ignore())
                .ForMember(dest => dest.FlagActive, opt => opt.Ignore());
        }
    }
}