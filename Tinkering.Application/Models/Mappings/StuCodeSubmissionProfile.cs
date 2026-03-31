using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class StuCodeSubmissionProfile : Profile
    {
        public StuCodeSubmissionProfile()
        {
            CreateMap<Stu_CodeSubmission, StuCodeSubmissionDto>()
                .ForMember(dest => dest.TestCaseResults, opt => opt.Ignore())
                .ForMember(dest => dest.SubmittedAt, opt => opt.MapFrom(src => src.CreateDTime));
            CreateMap<StuCodeSubmissionRequest, Stu_CodeSubmission>();
        }
    }
}