using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.MstLevel;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Services
{
    public class MstLevelService : IMstLevelService
    {
        private readonly IBaseRepository<Mst_Level> _repo;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;

        public MstLevelService(IBaseRepository<Mst_Level> repo, IMapper mapper, ICurrentUserService currentUser)
        {
            _repo = repo;
            _mapper = mapper;
            _currentUser = currentUser;
        }

        public async Task<ApiResponse<List<MstLevelDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _repo.GetAllAsync(cancellationToken);
                var mapped = _mapper.Map<List<MstLevelDto>>(data);
                return ApiResponse<List<MstLevelDto>>.Success(mapped, "Lấy danh sách level thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MstLevelDto>>.Error($"Lỗi lấy danh sách level: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<List<MstLevelDto>>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _repo.FindAsync(x => x.FlagActive, cancellationToken);
                var mapped = _mapper.Map<List<MstLevelDto>>(data);
                return ApiResponse<List<MstLevelDto>>.Success(mapped, "Lấy danh sách level đang hoạt động thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MstLevelDto>>.Error($"Lỗi lấy danh sách level đang hoạt động: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstLevelDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _repo.GetByIdAsync(id, cancellationToken);
                if (item == null)
                {
                    return ApiResponse<MstLevelDto>.NotFound($"Không tìm thấy Level với id {id}");
                }
                var mapped = _mapper.Map<MstLevelDto>(item);
                return ApiResponse<MstLevelDto>.Success(mapped, "Lấy chi tiết level thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<MstLevelDto>.Error($"Lỗi lấy chi tiết level: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstLevelDto>> CreateAsync(CreateMstLevelRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = _mapper.Map<Mst_Level>(request);
                entity.CreateBy = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId() ?? "System";
                entity.CreateDTime = DateTime.UtcNow;
                var created = await _repo.AddAsync(entity, cancellationToken);
                var mapped = _mapper.Map<MstLevelDto>(created);
                return ApiResponse<MstLevelDto>.Success(mapped, "Tạo level thành công");
            }
            catch (InvalidOperationException ex)
            {
                // Business/conflict (e.g., duplicate name)
                return ApiResponse<MstLevelDto>.Error(ex.Message, 409);
            }
            catch (DbUpdateException ex)
            {
                return ApiResponse<MstLevelDto>.Error($"Lỗi cơ sở dữ liệu: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse<MstLevelDto>.Error($"Lỗi tạo level: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstLevelDto>> UpdateAsync(UpdateMstLevelRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = _mapper.Map<Mst_Level>(request);
                entity.LogUpdBy = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId();
                entity.LogUpdDTime = DateTime.UtcNow;
                var updated = await _repo.UpdateAsync(entity, cancellationToken);
                var mapped = _mapper.Map<MstLevelDto>(updated);
                return ApiResponse<MstLevelDto>.Success(mapped, "Cập nhật level thành công");
            }
            catch (KeyNotFoundException ex)
            {
                return ApiResponse<MstLevelDto>.NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return ApiResponse<MstLevelDto>.Error(ex.Message, 409);
            }
            catch (DbUpdateException ex)
            {
                return ApiResponse<MstLevelDto>.Error($"Lỗi cơ sở dữ liệu: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse<MstLevelDto>.Error($"Lỗi cập nhật level: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id, cancellationToken);
                if (existing == null)
                {
                    return ApiResponse.NotFound($"Không tìm thấy Level với id {id}");
                }

                await _repo.RemoveAsync(existing, cancellationToken);
                return ApiResponse.Success("Xóa level thành công");
            }
            catch (DbUpdateException ex)
            {
                return ApiResponse.Error($"Lỗi cơ sở dữ liệu: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse.Error($"Không thể xóa level", 500);
            }
        }

        public async Task<ApiResponse<PagedResult<MstLevelDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // Create predicate for flagActive filter
                System.Linq.Expressions.Expression<System.Func<Mst_Level, bool>>? predicate = null;
                if (flagActive.HasValue)
                {
                    predicate = x => x.FlagActive == flagActive.Value;
                }

                var pagedResult = await _repo.GetPagedAsync(request, predicate, cancellationToken);
                var mappedData = _mapper.Map<List<MstLevelDto>>(pagedResult.Data);

                var result = new PagedResult<MstLevelDto>
                {
                    Data = mappedData,
                    TotalCount = pagedResult.TotalCount,
                    PageNumber = pagedResult.PageNumber,
                    PageSize = pagedResult.PageSize
                };

                return ApiResponse<PagedResult<MstLevelDto>>.Success(result, "Lấy danh sách level phân trang thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<MstLevelDto>>.Error($"Lỗi lấy danh sách level phân trang: {ex.Message}", 500);
            }
        }
    }
}


