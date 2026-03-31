using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Models;

namespace Tinkering.Application.Models.Mappings
{
    /// <summary>
    /// AutoMapper profile for mapping role models and requests.
    /// </summary>
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<ApplicationRole, RoleDto>();
            CreateMap<CreateRoleRequest, ApplicationRole>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedName, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdDTime, opt => opt.Ignore())
                .ForMember(dest => dest.LogUpdBy, opt => opt.Ignore())
                .ForMember(dest => dest.FlagActive, opt => opt.Ignore());
        }
    }
}

