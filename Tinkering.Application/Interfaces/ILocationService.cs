using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Services
{
    public interface ILocationService
    {
        public Task<ApiResponse<List<MstProviceDtos>>> GetAllProvinceActiveAsync(CancellationToken cancellationToken = default);
        public Task<ApiResponse<List<MstWardDtos>>> GetByProvinceCodeActiveAsync(string id, CancellationToken cancellationToken = default);
    }
}
