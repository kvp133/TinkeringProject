using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class StuTheoryCompletionProfile : Profile
    {
        public StuTheoryCompletionProfile()
        {
            CreateMap<Stu_TheoryCompletion, StuTheoryCompletionDto>();
            CreateMap<StuTheoryCompletionRequest, Stu_TheoryCompletion>();
        }
    }
}