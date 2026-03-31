using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.Mappings
{
    public class LocationProfile : Profile
    {
        public LocationProfile() 
        {
            CreateMap<Mst_Province,MstProviceDtos>();
            CreateMap<Mst_Ward,MstWardDtos>();
        }
    }
}
