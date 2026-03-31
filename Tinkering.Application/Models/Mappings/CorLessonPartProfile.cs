using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class CorLessonPartProfile : Profile
    {
        public CorLessonPartProfile()
        {
            CreateMap<Cor_LessonPart, CorLessonPartDto>()
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type.ToString()));
            CreateMap<CorLessonPartRequest, Cor_LessonPart>();
            CreateMap<Cor_LessonPart, CorLessonPartResponse>()
                .ForMember(dest => dest.Videos, opt => opt.Ignore())
                .ForMember(dest => dest.Theories, opt => opt.Ignore())
                .ForMember(dest => dest.Codes, opt => opt.Ignore())
                .ForMember(dest => dest.Quizzes, opt => opt.Ignore());

            CreateMap<Cor_LessonPartVideo, CorLessonPartVideoDto>()
                .ForMember(dest => dest.LessonPartId, opt => opt.MapFrom(src => src.LessonPartId))
                .ForMember(dest => dest.LessonId, opt => opt.MapFrom(src => src.LessonPart != null ? src.LessonPart.LessonId : 0))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.LessonPart != null ? src.LessonPart.Title : string.Empty))
                .ForMember(dest => dest.OrderIdx, opt => opt.MapFrom(src => src.LessonPart != null ? src.LessonPart.OrderIdx : 0))
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore())
                .ForMember(dest => dest.PositionSeconds, opt => opt.Ignore())
                .ForMember(dest => dest.DurationSeconds, opt => opt.Ignore());

            CreateMap<Cor_LessonPartTheory, CorLessonPartTheoryDto>()
                .ForMember(dest => dest.LessonId, opt => opt.MapFrom(src => src.LessonPart != null ? src.LessonPart.LessonId : 0))
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore())
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore());

            CreateMap<Cor_LessonPartCode, CorLessonPartCodeDto>()
                .ForMember(dest => dest.LessonId, opt => opt.MapFrom(src => src.LessonPart != null ? src.LessonPart.LessonId : 0))
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore())
                .ForMember(dest => dest.CodeTestCases, opt => opt.Ignore());

            CreateMap<Cor_LessonPartCodeTestCase, CorLessonPartCodeTestCaseDto>()
                .ForMember(dest => dest.LessonPartCodeTestCaseId, opt => opt.MapFrom(src => src.TestCaseId));

            CreateMap<Cor_LessonPartQuiz, CorLessonPartQuizDto>()
                .ForMember(dest => dest.LessonId, opt => opt.MapFrom(src => src.LessonPart != null ? src.LessonPart.LessonId : 0))
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore())
                .ForMember(dest => dest.Score, opt => opt.Ignore())
                .ForMember(dest => dest.QuizOptions, opt => opt.MapFrom(src => src.Options));

            CreateMap<Cor_LessonPartQuizOption, CorLessonPartQuizOptionDto>()
                .ForMember(dest => dest.LessonPartQuizOptionId, opt => opt.MapFrom(src => src.OptionId));
        }
    }
}