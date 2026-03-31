using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class StuVideoProgressProfile : Profile
    {
        public StuVideoProgressProfile()
        {
            CreateMap<Stu_VideoProgress, StuVideoProgressDto>();
            CreateMap<StuVideoProgressRequest, Stu_VideoProgress>();
        }
    }
}