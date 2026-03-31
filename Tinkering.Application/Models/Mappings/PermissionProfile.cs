using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    /// <summary>
    /// AutoMapper profile for mapping permission entities to DTOs.
    /// </summary>
    public class PermissionProfile : Profile
    {
        public PermissionProfile()
        {
            CreateMap<Sys_Permission, PermissionDto>();
        }
    }
}

