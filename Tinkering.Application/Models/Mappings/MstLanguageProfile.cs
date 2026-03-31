using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class MstLanguageProfile : Profile
    {
        public MstLanguageProfile()
        {
            // Mst_Language to MstLanguageDto
            CreateMap<Mst_Language, MstLanguageDto>();

            // CreateMstLanguageRequest to Mst_Language
            CreateMap<CreateMstLanguageRequest, Mst_Language>()
                .ForMember(dest => dest.CreateDTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.LogUpdDTime, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdBy, opt => opt.Ignore());

            // UpdateMstLanguageRequest to Mst_Language
            CreateMap<UpdateMstLanguageRequest, Mst_Language>()
                .ForMember(dest => dest.CreateDTime, opt => opt.Ignore())
                .ForMember(dest => dest.CreateBy, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdDTime, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}
