using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.MstCategory;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Services
{
    public class MstCategoryService : IMstCategoryService
    {
        private readonly IBaseRepository<Mst_Category> _repo;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;

        public MstCategoryService(IBaseRepository<Mst_Category> repo, IMapper mapper, ICurrentUserService currentUser)
        {
            _repo = repo;
            _mapper = mapper;
            _currentUser = currentUser;
        }

        public async Task<ApiResponse<List<MstCategoryDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _repo.GetAllAsync(cancellationToken);
                var mapped = _mapper.Map<List<MstCategoryDto>>(data);
                return ApiResponse<List<MstCategoryDto>>.Success(mapped, "Lấy danh sách category thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MstCategoryDto>>.Error($"Lỗi lấy danh sách category: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<List<MstCategoryDto>>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _repo.FindAsync(x => x.FlagActive, cancellationToken);
                var mapped = _mapper.Map<List<MstCategoryDto>>(data);
                return ApiResponse<List<MstCategoryDto>>.Success(mapped, "Lấy danh sách category đang hoạt động thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MstCategoryDto>>.Error($"Lỗi lấy danh sách category đang hoạt động: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstCategoryDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _repo.GetByIdAsync(id, cancellationToken);
                if (item == null)
                {
                    return ApiResponse<MstCategoryDto>.NotFound($"Không tìm thấy Category với id {id}");
                }
                var mapped = _mapper.Map<MstCategoryDto>(item);
                return ApiResponse<MstCategoryDto>.Success(mapped, "Lấy chi tiết category thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<MstCategoryDto>.Error($"Lỗi lấy chi tiết category: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstCategoryDto>> CreateAsync(CreateMstCategoryRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = _mapper.Map<Mst_Category>(request);
                entity.CreateBy = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId() ?? "System";
                entity.CreateDTime = DateTime.UtcNow;
                var created = await _repo.AddAsync(entity, cancellationToken);
                var mapped = _mapper.Map<MstCategoryDto>(created);
                return ApiResponse<MstCategoryDto>.Success(mapped, "Tạo category thành công");
            }
            catch (InvalidOperationException ex)
            {
                // Business/conflict (e.g., duplicate name)
                return ApiResponse<MstCategoryDto>.Error(ex.Message, 409);
            }
            catch (DbUpdateException ex)
            {
                return ApiResponse<MstCategoryDto>.Error($"Lỗi cơ sở dữ liệu: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse<MstCategoryDto>.Error($"Lỗi tạo category: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstCategoryDto>> UpdateAsync(UpdateMstCategoryRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = _mapper.Map<Mst_Category>(request);
                entity.LogUpdBy = _currentUser.GetUserName() ?? _currentUser.GetEmail() ?? _currentUser.GetUserId();
                entity.LogUpdDTime = DateTime.UtcNow;
                var updated = await _repo.UpdateAsync(entity, cancellationToken);
                var mapped = _mapper.Map<MstCategoryDto>(updated);
                return ApiResponse<MstCategoryDto>.Success(mapped, "Cập nhật category thành công");
            }
            catch (KeyNotFoundException ex)
            {
                return ApiResponse<MstCategoryDto>.NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return ApiResponse<MstCategoryDto>.Error(ex.Message, 409);
            }
            catch (DbUpdateException ex)
            {
                return ApiResponse<MstCategoryDto>.Error($"Lỗi cơ sở dữ liệu: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse<MstCategoryDto>.Error($"Lỗi cập nhật category: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id, cancellationToken);
                if (existing == null)
                {
                    return ApiResponse.NotFound($"Không tìm thấy Category với id {id}");
                }

                await _repo.RemoveAsync(existing, cancellationToken);
                return ApiResponse.Success("Xóa category thành công");
            }
            catch (DbUpdateException ex)
            {
                return ApiResponse.Error($"Lỗi cơ sở dữ liệu: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse.Error($"Không thể xóa lĩnh vực", 500);
            }
        }

        public async Task<ApiResponse<PagedResult<MstCategoryDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default)
        {
            try
            {
                // Create predicate for flagActive filter
                System.Linq.Expressions.Expression<System.Func<Mst_Category, bool>>? predicate = null;
                if (flagActive.HasValue)
                {
                    predicate = x => x.FlagActive == flagActive.Value;
                }

                var pagedResult = await _repo.GetPagedAsync(request, predicate, cancellationToken);
                var mappedData = _mapper.Map<List<MstCategoryDto>>(pagedResult.Data);

                var result = new PagedResult<MstCategoryDto>
                {
                    Data = mappedData,
                    TotalCount = pagedResult.TotalCount,
                    PageNumber = pagedResult.PageNumber,
                    PageSize = pagedResult.PageSize
                };

                return ApiResponse<PagedResult<MstCategoryDto>>.Success(result, "Lấy danh sách category phân trang thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<MstCategoryDto>>.Error($"Lỗi lấy danh sách category phân trang: {ex.Message}", 500);
            }
        }
    }
}
