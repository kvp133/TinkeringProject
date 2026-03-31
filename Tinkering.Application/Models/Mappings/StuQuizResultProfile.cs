using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class StuQuizResultProfile : Profile
    {
        public StuQuizResultProfile()
        {
            CreateMap<Stu_QuizResult, StuQuizResultDto>()
                .ForMember(dest => dest.Score, opt => opt.Ignore())
                .ForMember(dest => dest.IncorrectQuestionIds, opt => opt.Ignore())
                .AfterMap((src, dest, context) =>
                {
                    // Score và IncorrectQuestionIds sẽ được set từ context.Items trong service
                    if (context.Items.ContainsKey("Score"))
                    {
                        dest.Score = (int)context.Items["Score"];
                    }
                    if (context.Items.ContainsKey("IncorrectQuestionIds"))
                    {
                        dest.IncorrectQuestionIds = (List<long>)context.Items["IncorrectQuestionIds"];
                    }
                });
            // Mapping removed: StuQuizResultRequest structure changed, now creating Stu_QuizResult manually in service
            // CreateMap<StuQuizResultRequest, Stu_QuizResult>();
            CreateMap<Stu_QuizResultOption, StuQuizResultOptionDto>();
            CreateMap<StuQuizResultOptionRequest, Stu_QuizResultOption>();
        }
    }
}