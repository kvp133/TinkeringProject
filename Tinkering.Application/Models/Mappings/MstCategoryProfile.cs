using AutoMapper;
using Tinkering.Application.Models.MstCategory;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class MstCategoryProfile : Profile
    {
        public MstCategoryProfile()
        {
            CreateMap<Mst_Category, MstCategoryDto>();
            CreateMap<CreateMstCategoryRequest, Mst_Category>();
            CreateMap<UpdateMstCategoryRequest, Mst_Category>();
        }
    }
}
