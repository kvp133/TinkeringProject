using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Models.Mappings
{
    public class PayOrderProfile : Profile
    {
        public PayOrderProfile()
        {
            CreateMap<Pay_Order, PayOrderResponse>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseID))
                .ForMember(dest => dest.CourseSlug, opt => opt.MapFrom(src => src.Course != null ? src.Course.Slug : string.Empty))
                .ForMember(dest => dest.CreateDTimeUTC, opt => opt.MapFrom(src => src.CreateDTime));
            CreateMap<CreatePayOrderRequest, Pay_Order>();
            CreateMap<UpdatePayOrderRequest, Pay_Order>();
            CreateMap<DeletePayOrderRequest, Pay_Order>();
            CreateMap<PagedResult<Pay_Order>, PagedResult<PayOrderResponse>>()
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Data));
        }
    }
}
