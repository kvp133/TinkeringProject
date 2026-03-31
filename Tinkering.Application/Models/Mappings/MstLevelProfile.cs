using AutoMapper;
using Tinkering.Application.Models.MstLevel;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class MstLevelProfile : Profile
    {
        public MstLevelProfile()
        {
            CreateMap<Mst_Level, MstLevelDto>();
            CreateMap<CreateMstLevelRequest, Mst_Level>();
            CreateMap<UpdateMstLevelRequest, Mst_Level>();
        }
    }
}


