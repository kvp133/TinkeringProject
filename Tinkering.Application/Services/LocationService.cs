using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly IMapper _mapper;
        private readonly ILocationRepository _locationRepository;
        public LocationService(IMapper mapper, ILocationRepository locationRepository)
        {
            _mapper = mapper;
            _locationRepository = locationRepository;
        }

        public async Task<ApiResponse<List<MstProviceDtos>>> GetAllProvinceActiveAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _locationRepository.GetAllProvinceAsync(cancellationToken);
                var model = _mapper.Map<List<MstProviceDtos>>(entity);
                return ApiResponse<List<MstProviceDtos>>.Success(model, "Lấy danh sách tỉnh/thành phố thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MstProviceDtos>>.Error($"Lỗi lấy danh sách tỉnh thành phố: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<List<MstWardDtos>>> GetByProvinceCodeActiveAsync(string id, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _locationRepository.GetAllWardByIdAsync(id,cancellationToken);
                var model = _mapper.Map<List<MstWardDtos>>(entity);
                return ApiResponse<List<MstWardDtos>>.Success(model, "Lấy danh sách xã thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MstWardDtos>>.Error($"Lỗi lấy danh sách xã: {ex.Message}", 500);
            }
        }
    }
}
