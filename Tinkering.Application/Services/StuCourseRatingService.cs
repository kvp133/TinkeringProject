using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.Application.Services
{
    public class StuCourseRatingService : IStuCourseRatingService
    {
        private readonly IBaseRepository<Stu_CourseRating> _ratingRepository;
        private readonly IBaseRepository<Stu_CourseEnrollment> _enrollmentRepository;
        private readonly IMstCourseRepository _courseRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public StuCourseRatingService(
            IBaseRepository<Stu_CourseRating> ratingRepository,
            IBaseRepository<Stu_CourseEnrollment> enrollmentRepository,
            IMstCourseRepository courseRepository,
            UserManager<ApplicationUser> userManager,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _ratingRepository = ratingRepository;
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
            _userManager = userManager;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CourseRatingResponse>> CreateOrUpdateRatingAsync(
            CreateCourseRatingRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<CourseRatingResponse>.Unauthorized("Bạn cần đăng nhập để đánh giá khóa học");
                }

                // Kiểm tra khóa học có tồn tại không
                var course = await _courseRepository.GetByIdAsync(request.CourseID, cancellationToken);
                if (course == null || !course.FlagActive)
                {
                    return ApiResponse<CourseRatingResponse>.NotFound("Khóa học không tồn tại");
                }

                // Kiểm tra user đã enroll khóa học chưa
                var enrollment = await _enrollmentRepository
                    .Query()
                    .FirstOrDefaultAsync(
                        e => e.UserId == userId && 
                             e.CourseID == request.CourseID && 
                             e.FlagActive,
                        cancellationToken);

                if (enrollment == null)
                {
                    return ApiResponse<CourseRatingResponse>.BadRequest(
                        "Bạn cần đăng ký khóa học trước khi đánh giá");
                }

                // Kiểm tra xem user đã đánh giá khóa học này chưa
                var existingRating = await _ratingRepository
                    .Query()
                    .FirstOrDefaultAsync(
                        r => r.UserId == userId && 
                             r.CourseID == request.CourseID && 
                             r.FlagActive,
                        cancellationToken);

                Stu_CourseRating rating;
                bool isUpdate = false;

                if (existingRating != null)
                {
                    // Cập nhật đánh giá hiện tại
                    existingRating.Rating = request.Rating;
                    existingRating.RatingDate = DateTime.UtcNow;
                    existingRating.LogUpdDTime = DateTime.UtcNow;
                    existingRating.LogUpdBy = userId;

                    rating = await _ratingRepository.UpdateAsync(existingRating, cancellationToken);
                    isUpdate = true;
                }
                else
                {
                    // Tạo đánh giá mới
                    rating = _mapper.Map<Stu_CourseRating>(request);
                    rating.UserId = userId;
                    rating.CreateBy = userId;
                    rating.CreateDTime = DateTime.UtcNow;

                    rating = await _ratingRepository.AddAsync(rating, cancellationToken);
                }

                // Lấy thông tin user để trả về response
                var user = await _userManager.FindByIdAsync(userId);
                var response = _mapper.Map<CourseRatingResponse>(rating);
                
                if (user != null)
                {
                    response.FullName = $"{user.FirstName} {user.LastName}".Trim();
                    response.AvatarUrl = user.AvatarUrl;
                }

                var message = isUpdate 
                    ? "Cập nhật đánh giá khóa học thành công" 
                    : "Đánh giá khóa học thành công";

                return ApiResponse<CourseRatingResponse>.Success(response, message);
            }
            catch (Exception ex)
            {
                return ApiResponse<CourseRatingResponse>.Error(
                    $"Lỗi khi đánh giá khóa học: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<CourseRatingSummaryResponse>> GetCourseRatingsAsync(
            GetCourseRatingsRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Kiểm tra khóa học có tồn tại không
                var course = await _courseRepository.GetByIdAsync(request.CourseID, cancellationToken);
                if (course == null || !course.FlagActive)
                {
                    return ApiResponse<CourseRatingSummaryResponse>.NotFound("Khóa học không tồn tại");
                }

                // Tạo PagedRequest cho repository
                var pagedRequest = new PagedRequest
                {
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    SortBy = request.SortBy ?? "ratingdate",
                    SortDescending = request.SortDescending
                };

                // Lấy tất cả ratings của khóa học để tính thống kê
                var allRatings = await _ratingRepository
                    .Query()
                    .Where(r => r.CourseID == request.CourseID && r.FlagActive)
                    .ToListAsync(cancellationToken);

                // Tính toán thống kê
                var totalRatings = allRatings.Count;
                var averageRating = totalRatings > 0 
                    ? allRatings.Average(r => r.Rating) 
                    : 0;

                var ratingDistribution = new Dictionary<int, int>();
                for (int i = 1; i <= 5; i++)
                {
                    ratingDistribution[i] = allRatings.Count(r => r.Rating == i);
                }

                // Lấy ratings có phân trang
                var pagedRatings = await _ratingRepository.GetPagedAsync(
                    pagedRequest,
                    r => r.CourseID == request.CourseID && r.FlagActive,
                    cancellationToken);

                // Map sang DTO và lấy thông tin user
                var ratingResponses = new List<CourseRatingResponse>();
                foreach (var rating in pagedRatings.Data)
                {
                    var response = _mapper.Map<CourseRatingResponse>(rating);
                    
                    // Lấy thông tin user
                    var user = await _userManager.FindByIdAsync(rating.UserId);
                    if (user != null)
                    {
                        response.FullName = $"{user.FirstName} {user.LastName}".Trim();
                        if (string.IsNullOrWhiteSpace(response.FullName))
                        {
                            response.FullName = user.UserName ?? "Người dùng";
                        }
                        response.AvatarUrl = user.AvatarUrl;
                    }
                    else
                    {
                        response.FullName = "Người dùng";
                    }

                    ratingResponses.Add(response);
                }

                var summary = new CourseRatingSummaryResponse
                {
                    Ratings = ratingResponses,
                    TotalCount = pagedRatings.TotalCount,
                    PageNumber = pagedRatings.PageNumber,
                    PageSize = pagedRatings.PageSize,
                    TotalPages = pagedRatings.TotalPages,
                    HasPreviousPage = pagedRatings.HasPreviousPage,
                    HasNextPage = pagedRatings.HasNextPage,
                    AverageRating = Math.Round(averageRating, 2),
                    RatingDistribution = ratingDistribution
                };

                return ApiResponse<CourseRatingSummaryResponse>.Success(
                    summary, 
                    "Lấy danh sách đánh giá thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CourseRatingSummaryResponse>.Error(
                    $"Lỗi khi lấy danh sách đánh giá: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<CourseRatingResponse?>> GetMyRatingForCourseAsync(
            long courseId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<CourseRatingResponse?>.Unauthorized("Bạn cần đăng nhập");
                }

                var rating = await _ratingRepository
                    .Query()
                    .FirstOrDefaultAsync(
                        r => r.UserId == userId && 
                             r.CourseID == courseId && 
                             r.FlagActive,
                        cancellationToken);

                if (rating == null)
                {
                    return ApiResponse<CourseRatingResponse?>.Success(
                        null, 
                        "Bạn chưa đánh giá khóa học này");
                }

                var response = _mapper.Map<CourseRatingResponse>(rating);
                var user = await _userManager.FindByIdAsync(userId);
                
                if (user != null)
                {
                    response.FullName = $"{user.FirstName} {user.LastName}".Trim();
                    response.AvatarUrl = user.AvatarUrl;
                }

                return ApiResponse<CourseRatingResponse?>.Success(
                    response, 
                    "Lấy đánh giá của bạn thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CourseRatingResponse?>.Error(
                    $"Lỗi khi lấy đánh giá: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse> DeleteMyRatingAsync(
            long courseId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse.Unauthorized("Bạn cần đăng nhập");
                }

                var rating = await _ratingRepository
                    .Query()
                    .FirstOrDefaultAsync(
                        r => r.UserId == userId && 
                             r.CourseID == courseId && 
                             r.FlagActive,
                        cancellationToken);

                if (rating == null)
                {
                    return ApiResponse.NotFound("Không tìm thấy đánh giá để xóa");
                }

                // Soft delete
                rating.FlagActive = false;
                rating.LogUpdDTime = DateTime.UtcNow;
                rating.LogUpdBy = userId;

                await _ratingRepository.UpdateAsync(rating, cancellationToken);

                return ApiResponse.Success("Xóa đánh giá thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse.Error($"Lỗi khi xóa đánh giá: {ex.Message}", 500);
            }
        }
    }
}

