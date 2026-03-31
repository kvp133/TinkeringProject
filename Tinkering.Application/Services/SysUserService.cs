using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Linq;
using Tinkering.Application.Models.DTO;
using Tinkering.Constants;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Tinkering.Utils;

namespace Tinkering.Application.Services
{
    public class SysUserService : ISysUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationContextDB _db;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;

        public SysUserService(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ApplicationContextDB db, IFileService fileService, IEmailService emailService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
            _fileService = fileService;
            _emailService = emailService;
        }

        public async Task<PagedResult<SysUserResponse>> GetPagedAsync(PagedRequest request, UserFilterRequest? filter = null, CancellationToken cancellationToken = default)
        {
            var query = _userManager.Users.AsQueryable();
            
            // Filter by FlagActive
            if (filter?.FlagActive.HasValue == true)
            {
                query = query.Where(u => u.FlagActive == filter.FlagActive.Value);
            }
            
            // Filter by EmailConfirmed
            if (filter?.EmailConfirmed.HasValue == true)
            {
                query = query.Where(u => u.EmailConfirmed == filter.EmailConfirmed.Value);
            }
            
            // Filter by RoleName
            if (!string.IsNullOrWhiteSpace(filter?.RoleName))
            {
                var roleName = filter.RoleName.Trim();
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    var userIdsInRole = _db.UserRoles
                        .Where(ur => ur.RoleId == role.Id)
                        .Select(ur => ur.UserId);
                    query = query.Where(u => userIdsInRole.Contains(u.Id));
                }
                else
                {
                    // Role không tồn tại, trả về empty result
                    query = query.Where(u => false);
                }
            }
            
            // Filter by SearchTerm
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                query = query.Where(u =>
                    (u.Email != null && u.Email.ToLower().Contains(term)) ||
                    (u.UserName != null && u.UserName.ToLower().Contains(term)) ||
                    (u.FirstName != null && u.FirstName.ToLower().Contains(term)) ||
                    (u.LastName != null && u.LastName.ToLower().Contains(term))
                );
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                var sortBy = request.SortBy.ToLower();
                var desc = request.SortDescending;
                query = (sortBy) switch
                {
                    "email" => desc ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
                    "username" => desc ? query.OrderByDescending(u => u.UserName) : query.OrderBy(u => u.UserName),
                    "firstname" => desc ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
                    "lastname" => desc ? query.OrderByDescending(u => u.LastName) : query.OrderBy(u => u.LastName),
                    _ => desc ? query.OrderByDescending(u => u.CreateDTime) : query.OrderBy(u => u.CreateDTime)
                };
            }
            else
            {
                query = query.OrderByDescending(u => u.CreateDTime);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var skip = (request.PageNumber - 1) * request.PageSize;
            var users = await query.Skip(skip).Take(request.PageSize).ToListAsync(cancellationToken);

            var responses = new List<SysUserResponse>(users.Count);
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
                responses.Add(MapToResponse(user, roles.ToList(), wardName, provinceName));
            }

            return new PagedResult<SysUserResponse>
            {
                Data = responses,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

        public async Task<SysUserResponse?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;
            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        public async Task<SysUserResponse> CreateAsync(SysUserCreateRequest request, CancellationToken cancellationToken = default)
        {
            var user = new ApplicationUser
            {
                Email = request.Email,
                UserName = request.UserName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                WardId = request.WardId,
                ProvinceId = request.ProvinceId,
                Address = request.Address,
                GovID = request.GovID,
                AvatarUrl = request.AvatarUrl,
                FlagActive = request.FlagActive
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Tạo người dùng thất bại: {errors}");
            }

            // Assign single role (1 user chỉ có 1 role)
            if (!string.IsNullOrWhiteSpace(request.Role))
            {
                var roleName = request.Role.Trim();
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new ApplicationRole { Name = roleName, CreateBy = "system" });
                }
                
                var roleResult = await _userManager.AddToRoleAsync(user, roleName);
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Gán vai trò thất bại: {errors}");
                }
            }

            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        public async Task<SysUserResponse> UpdateAsync(string id, SysUserUpdateRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException($"Không tìm thấy người dùng {id}");

            // Kiểm tra username trùng lặp nếu thay đổi
            if (user.UserName != request.UserName)
            {
                var existingUserByName = await _userManager.FindByNameAsync(request.UserName);
                if (existingUserByName != null && existingUserByName.Id != id)
                {
                    throw new InvalidOperationException($"Username '{request.UserName}' đã tồn tại");
                }
            }

            // Kiểm tra email trùng lặp nếu thay đổi và email không null
            bool emailChanged = false;
            if (!string.IsNullOrWhiteSpace(request.Email) && user.Email != request.Email)
            {
                var existingUserByEmail = await _userManager.FindByEmailAsync(request.Email);
                if (existingUserByEmail != null && existingUserByEmail.Id != id)
                {
                    throw new InvalidOperationException($"Email '{request.Email}' đã tồn tại");
                }
                emailChanged = true;
            }

            // Lưu email cũ để gửi verification nếu cần
            string? oldEmail = user.Email;
            bool wasEmailConfirmed = user.EmailConfirmed;

            user.UserName = request.UserName;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.WardId = request.WardId;
            user.ProvinceId = request.ProvinceId;
            user.Address = request.Address;
            user.GovID = request.GovID;
            user.AvatarUrl = request.AvatarUrl;
            user.FlagActive = request.FlagActive;
            user.Description = request.Description;
            user.Dob = !string.IsNullOrEmpty(request.Dob) ? DateOnly.ParseExact(request.Dob, "yyyy-MM-dd", null) : null;

            // Nếu email thay đổi, cập nhật email và yêu cầu verify lại
            if (emailChanged && !string.IsNullOrWhiteSpace(request.Email))
            {
                user.Email = request.Email;
                user.EmailConfirmed = false;
                
                // Tạo email verification token
                var verificationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                user.EmailVerificationToken = verificationToken;
                user.EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddDays(1);
            }
            else if (request.Email == null && !string.IsNullOrWhiteSpace(oldEmail))
            {
                // Nếu email bị xóa (set về null)
                user.Email = null;
                user.EmailConfirmed = false;
                user.EmailVerificationToken = null;
                user.EmailVerificationTokenExpiryTime = null;
            }
            else if (request.Email == null || string.IsNullOrWhiteSpace(request.Email))
            {
                // Nếu email null hoặc empty, giữ nguyên email hiện tại
                // Không cần làm gì
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Cập nhật người dùng thất bại: {errors}");
            }

            // Gửi email verification nếu email thay đổi
            if (emailChanged && !string.IsNullOrWhiteSpace(user.Email))
            {
                try
                {
                    var titleEmail = AuthConstants.Subjects.EmailVerification;
                    var linkEmailVerificationToken = AuthConstants.Urls.EmailVerificationFormat;
                    var escapedToken = Uri.EscapeDataString(user.EmailVerificationToken!);
                    var formattedLink = string.Format(linkEmailVerificationToken, user.Email, escapedToken);
                    var contentHtml = CUtils.SafeFormatter.Html(EmailTemplates.VerificationTemplate, formattedLink ?? string.Empty, user.LastName ?? string.Empty);
                    
                    await _emailService.SendAsync(
                        user.Email,
                        string.Format(titleEmail, user.LastName ?? ""),
                        contentHtml,
                        user.LastName,
                        null,
                        cancellationToken
                    );
                }
                catch (Exception ex)
                {
                    // Log error nhưng không throw để không làm gián đoạn quá trình update
                    // Email verification có thể được gửi lại sau bằng endpoint send-email-verification
                    throw new InvalidOperationException($"Cập nhật user thành công nhưng không thể gửi email verification: {ex.Message}");
                }
            }

            if (request.Role != null)
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                
                // Remove all existing roles
                if (currentRoles.Any())
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                    {
                        var errors = string.Join(", ", removeResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Xóa vai trò hiện tại thất bại: {errors}");
                    }
                }

                // Add the new role (if provided and not empty)
                var roleName = request.Role.Trim();
                if (!string.IsNullOrWhiteSpace(roleName))
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole { Name = roleName, CreateBy = "system" });
                    }
                    
                    var addResult = await _userManager.AddToRoleAsync(user, roleName);
                    if (!addResult.Succeeded)
                    {
                        var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Gán vai trò thất bại: {errors}");
                    }
                }
            }

            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException($"Không tìm thấy người dùng {id}");
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Xóa người dùng thất bại: {errors}");
            }
        }

        public async Task ChangePasswordAsync(string id, SysUserChangePasswordRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException($"Không tìm thấy người dùng {id}");
            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                // Kiểm tra lỗi cụ thể: mật khẩu hiện tại không đúng
                var passwordMismatchError = result.Errors.FirstOrDefault(e => e.Code == "PasswordMismatch");
                if (passwordMismatchError != null)
                {
                    throw new InvalidOperationException("Mật khẩu hiện tại không chính xác");
                }

                // Các lỗi khác (ví dụ: mật khẩu mới không đáp ứng yêu cầu)
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Đổi mật khẩu thất bại: {errors}");
            }
        }

        public async Task<SysUserResponse> GetCurrentAsync(ClaimsPrincipal userPrincipal, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.GetUserAsync(userPrincipal);
            if (user == null)
            {
                throw new KeyNotFoundException("Không tìm thấy user từ claim. User không tồn tại trong hệ thống.");
            }
            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        public async Task<SysUserResponse> UpdateSelfAsync(ClaimsPrincipal userPrincipal, SysUserSelfUpdateRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.GetUserAsync(userPrincipal) ?? throw new KeyNotFoundException("Không tìm thấy người dùng hiện tại");

            // Kiểm tra email trùng lặp nếu email thay đổi và email không null
            bool emailChanged = false;
            if (!string.IsNullOrWhiteSpace(request.Email) && user.Email != request.Email)
            {
                var existingUserByEmail = await _userManager.FindByEmailAsync(request.Email);
                if (existingUserByEmail != null && existingUserByEmail.Id != user.Id)
                {
                    throw new InvalidOperationException($"Email '{request.Email}' đã tồn tại");
                }
                emailChanged = true;
            }
            // Nếu dob thay đổi, cập nhật dob
            if (!string.IsNullOrEmpty(request.Dob))
            {
                user.Dob = DateOnly.ParseExact(request.Dob, "yyyy-MM-dd", null);
            }

            user.UserName = request.UserName;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.WardId = request.WardId;
            user.ProvinceId = request.ProvinceId;
            user.Address = request.Address;
            user.Sex = request.Sex;
            user.GovID = request.GovID;
            user.AvatarUrl = request.AvatarUrl;
            user.FlagActive = request.FlagActive;
            user.Description = !string.IsNullOrEmpty(request.Description) ? request.Description! : null;

            // Nếu email thay đổi, cập nhật email và yêu cầu verify lại
            if (emailChanged && !string.IsNullOrWhiteSpace(request.Email))
            {
                user.Email = request.Email;
                user.EmailConfirmed = false;
                
                // Tạo email verification token
                var verificationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                user.EmailVerificationToken = verificationToken;
                user.EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddDays(1);
            }

            var result = await _userManager.UpdateAsync(user);
            _db.SaveChanges();
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Cập nhật hồ sơ thất bại: {errors}");
            }

            // Gửi email verification nếu email thay đổi
            if (emailChanged && !string.IsNullOrWhiteSpace(user.Email))
            {
                try
                {
                    var titleEmail = AuthConstants.Subjects.EmailVerification;
                    var linkEmailVerificationToken = AuthConstants.Urls.EmailVerificationFormat;
                    var escapedToken = Uri.EscapeDataString(user.EmailVerificationToken!);
                    var formattedLink = string.Format(linkEmailVerificationToken, user.Email, escapedToken);
                    var contentHtml = CUtils.SafeFormatter.Html(EmailTemplates.VerificationTemplate, formattedLink ?? string.Empty, user.LastName ?? string.Empty);
                    
                    await _emailService.SendAsync(
                        user.Email,
                        string.Format(titleEmail, user.LastName ?? ""),
                        contentHtml,
                        user.LastName,
                        null,
                        cancellationToken
                    );
                }
                catch (Exception ex)
                {
                    // Log error nhưng không throw để không làm gián đoạn quá trình update
                    // Email verification có thể được gửi lại sau bằng endpoint send-email-verification
                    throw new InvalidOperationException($"Cập nhật profile thành công nhưng không thể gửi email verification: {ex.Message}");
                }
            }

            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        private async Task<(string? wardName, string? provinceName)> ResolveLocationNamesAsync(string? wardId, string? provinceId, CancellationToken cancellationToken)
        {
            string? wardName = null;
            string? provinceName = null;
            if (!string.IsNullOrWhiteSpace(wardId))
            {
                wardName = await _db.Mst_Wards.Where(w => w.Code == wardId).Select(w => w.Name).FirstOrDefaultAsync(cancellationToken);
            }
            if (!string.IsNullOrWhiteSpace(provinceId))
            {
                provinceName = await _db.Mst_Provinces.Where(p => p.Code == provinceId).Select(p => p.Name).FirstOrDefaultAsync(cancellationToken);
            }
            return (wardName, provinceName);
        }

        private static SysUserResponse MapToResponse(ApplicationUser user, List<string> roles, string? wardName, string? provinceName)
        {
            return new SysUserResponse
            {
                Id = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                WardId = user.WardId,
                WardName = wardName,
                ProvinceId = user.ProvinceId,
                Sex = user.Sex,
                ProvinceName = provinceName,
                Address = user.Address,
                GovID = user.GovID,
                Dob = user.Dob.ToString(),
                AvatarUrl = user.AvatarUrl,
                Description = user.Description,
                FlagActive = user.FlagActive,
                EmailConfirmed = user.EmailConfirmed,
                Roles = roles
                
            };
        }

        public async Task<SysUserResponse> ChangeAvatarAsync(ClaimsPrincipal userPrincipal, IFormFile file, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.GetUserAsync(userPrincipal) ?? throw new KeyNotFoundException("Không tìm thấy người dùng hiện tại");
            var stored = await _fileService.UploadAsync(file, user.Id, isPrivate: false, description: "avatar", cancellationToken: cancellationToken);
            user.AvatarUrl = stored.Url ?? $"/{stored.StoragePath}";
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Cập nhật ảnh đại diện thất bại: {errors}");
            }
            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        public async Task<SysUserResponse> ChangeAvatarByIdAsync(string id, IFormFile file, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException($"Không tìm thấy người dùng {id}");
            var stored = await _fileService.UploadAsync(file, user.Id, isPrivate: false, description: "avatar", cancellationToken: cancellationToken);
            user.AvatarUrl = stored.Url ?? $"/{stored.StoragePath}";
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Cập nhật ảnh đại diện thất bại: {errors}");
            }
            var roles = await _userManager.GetRolesAsync(user);
            var (wardName, provinceName) = await ResolveLocationNamesAsync(user.WardId, user.ProvinceId, cancellationToken);
            return MapToResponse(user, roles.ToList(), wardName, provinceName);
        }

        public async Task<InstructorProfileResponse?> GetInstructorProfileBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                throw new ArgumentException("Slug không được để trống", nameof(slug));
            }

            var normalizedSlug = NormalizeSlug(slug);
            if (string.IsNullOrWhiteSpace(normalizedSlug))
            {
                throw new ArgumentException("Slug không hợp lệ", nameof(slug));
            }

            var instructorRoleNames = new[] { "Instructor", "Instructor2" };
            var instructorRoleIds = await _db.Roles
                .Where(r => instructorRoleNames.Contains(r.Name))
                .Select(r => r.Id)
                .ToListAsync(cancellationToken);

            IQueryable<ApplicationUser> candidateQuery = _db.Users.AsNoTracking().Where(u => u.FlagActive);
            if (instructorRoleIds.Any())
            {
                candidateQuery =
                    (from user in candidateQuery
                     join userRole in _db.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
                     where instructorRoleIds.Contains(userRole.RoleId)
                     select user).Distinct();
            }

            var candidates = await candidateQuery
                .Select(u => new InstructorProfileCandidate
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Description = u.Description,
                    AvatarUrl = u.AvatarUrl
                })
                .ToListAsync(cancellationToken);

            var matched = candidates.FirstOrDefault(c =>
                NormalizeSlug(GenerateDisplayName(c.FirstName, c.LastName, c.UserName, c.Email)) == normalizedSlug);

            if (matched == null)
            {
                return null;
            }

            var instructorCourses = await _db.Mst_Courses.AsNoTracking()
                .Where(c => c.FlagActive && c.CreateBy == matched.Id && c.Status == Mst_Course.CourseStatus.Published)
                .Join(_db.Mst_Categories.AsNoTracking(), 
                    course => course.CategoryID, 
                    category => category.CategoryID, 
                    (course, category) => new { Course = course, Category = category })
                .Join(_db.Mst_Levels.AsNoTracking(),
                    combined => combined.Course.LevelID,
                    level => level.LevelID,
                    (combined, level) => new
                    {
                        combined.Course.CourseID,
                        combined.Course.CourseTitle,
                        combined.Course.Summary,
                        combined.Course.Duration,
                        combined.Course.ImageUrl,
                        combined.Course.Slug,
                        combined.Course.Rating,
                        combined.Course.SkillJson,
                        combined.Course.PublishDTime,
                        combined.Course.CreateDTime,
                        combined.Course.Hook,
                        combined.Course.SalePrice,
                        CategoryName = combined.Category.CategoryName,
                        LevelName = level.LevelName
                    })
                .ToListAsync(cancellationToken);

            var orderedCourses = instructorCourses
                .OrderByDescending(c => c.PublishDTime ?? c.CreateDTime)
                .ToList();

            var featuredCourses = orderedCourses
                .Take(6)
                .Select(c => new InstructorProfileCourseItem
                {
                    Id = c.CourseID,
                    Title = c.CourseTitle,
                    Description = c.Summary,
                    Duration = FormatDuration(c.Duration),
                    Slug = c.Slug,
                    ThumbnailUrl = string.IsNullOrWhiteSpace(c.ImageUrl) ? null : c.ImageUrl,
                    Hook = c.Hook ?? string.Empty,
                    Price = c.SalePrice,
                    AverageRating = null, // Sẽ được cập nhật sau từ bảng Stu_CourseRating
                    CategoryName = c.CategoryName ?? string.Empty,
                    LevelName = c.LevelName ?? string.Empty
                })
                .ToList();

            var courseIds = instructorCourses.Select(c => c.CourseID).ToList();
            var learnerCount = 0;
            if (courseIds.Count > 0)
            {
                learnerCount = await _db.Stu_CourseEnrollments.AsNoTracking()
                    .Where(e => e.FlagActive && courseIds.Contains(e.CourseID))
                    .Select(e => e.UserId)
                    .Distinct()
                    .CountAsync(cancellationToken);
            }

            // Tính rating trung bình cho từng course từ bảng Stu_CourseRating
            var ratingLookup = new Dictionary<long, double>();
            if (courseIds.Count > 0)
            {
                var ratingStats = await _db.Stu_CourseRatings.AsNoTracking()
                    .Where(r => courseIds.Contains(r.CourseID) && r.FlagActive)
                    .GroupBy(r => r.CourseID)
                    .Select(g => new
                    {
                        CourseId = g.Key,
                        AverageRating = g.Average(x => (double)x.Rating)
                    })
                    .ToListAsync(cancellationToken);

                foreach (var stat in ratingStats)
                {
                    ratingLookup[stat.CourseId] = Math.Round(stat.AverageRating, 2);
                }
            }

            // Cập nhật AverageRating cho từng course
            foreach (var course in featuredCourses)
            {
                if (ratingLookup.TryGetValue(course.Id, out var avgRating))
                {
                    course.AverageRating = avgRating;
                }
                else
                {
                    course.AverageRating = null;
                }
            }

            // Tính rating trung bình tổng thể cho instructor từ tất cả ratings
            var allRatings = await _db.Stu_CourseRatings.AsNoTracking()
                .Where(r => courseIds.Contains(r.CourseID) && r.FlagActive)
                .Select(r => (double)r.Rating)
                .ToListAsync(cancellationToken);

            var rating = allRatings.Count > 0
                ? Math.Round(allRatings.Average(), 1, MidpointRounding.AwayFromZero)
                : 0.0;

            var about = BuildAboutList(matched.Description);
            var title = about.FirstOrDefault() ?? "Giảng viên Tinkering";
            var skills = ExtractSkills(instructorCourses.Select(c => c.SkillJson));

            return new InstructorProfileResponse
            {
                Id = matched.Id,
                Name = GenerateDisplayName(matched.FirstName, matched.LastName, matched.UserName, matched.Email),
                Title = title,
                AvatarUrl = matched.AvatarUrl,
                AvatarInitials = BuildInitials(matched.FirstName, matched.LastName, matched.UserName, matched.Email),
                IsOnline = false,
                Stats = new InstructorProfileStats
                {
                    Learners = learnerCount,
                    Courses = instructorCourses.Count,
                    Rating = Math.Round(rating, 1, MidpointRounding.AwayFromZero)
                },
                About = about,
                Skills = skills,
                Courses = featuredCourses,
                SocialLinks = new InstructorProfileSocialLinks()
            };
        }

        private static string FormatDuration(int durationMinutes)
        {
            if (durationMinutes <= 0)
            {
                return "Tự học theo tiến độ";
            }

            if (durationMinutes < 60)
            {
                return $"{durationMinutes} phút";
            }

            var hours = durationMinutes / 60;
            var minutes = durationMinutes % 60;
            return minutes == 0 ? $"{hours} giờ" : $"{hours} giờ {minutes} phút";
        }

        private static List<string> BuildAboutList(string? description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return new List<string>();
            }

            return description
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();
        }

        private static List<string> ExtractSkills(IEnumerable<string> skillJsons)
        {
            var skills = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var skillJson in skillJsons)
            {
                if (string.IsNullOrWhiteSpace(skillJson))
                {
                    continue;
                }

                try
                {
                    var parsed = JsonSerializer.Deserialize<List<string>>(skillJson);
                    if (parsed == null)
                    {
                        continue;
                    }

                    foreach (var skill in parsed)
                    {
                        if (string.IsNullOrWhiteSpace(skill))
                        {
                            continue;
                        }
                        skills.Add(skill.Trim());
                        if (skills.Count >= 12)
                        {
                            break;
                        }
                    }
                }
                catch (JsonException)
                {
                    // ignore malformed skill json
                }

                if (skills.Count >= 12)
                {
                    break;
                }
            }

            return skills.Take(12).ToList();
        }

        private static string GenerateDisplayName(string? firstName, string? lastName, string? userName, string? email)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                parts.Add(firstName.Trim());
            }
            if (!string.IsNullOrWhiteSpace(lastName))
            {
                parts.Add(lastName.Trim());
            }

            if (parts.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(userName))
                {
                    return userName;
                }
                if (!string.IsNullOrWhiteSpace(email))
                {
                    return email;
                }
                return "Giảng viên";
            }

            return string.Join(" ", parts);
        }

        private static string BuildInitials(string? firstName, string? lastName, string? userName, string? email)
        {
            var initials = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                initials.Append(char.ToUpper(firstName.Trim()[0], CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(lastName))
            {
                initials.Append(char.ToUpper(lastName.Trim()[0], CultureInfo.InvariantCulture));
            }

            if (initials.Length == 0)
            {
                var fallbackSource = userName ?? email ?? "IN";
                initials.Append(char.ToUpper(fallbackSource.Trim()[0], CultureInfo.InvariantCulture));
            }

            return initials.ToString();
        }

        private static string NormalizeSlug(string value)
        {
            var trimmed = value.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return string.Empty;
            }

            var normalized = trimmed.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var ch in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (unicodeCategory == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (char.IsLetterOrDigit(ch))
                {
                    builder.Append(ch);
                }
                else if (char.IsWhiteSpace(ch) || ch == '-' || ch == '_')
                {
                    if (builder.Length == 0 || builder[^1] == '-')
                    {
                        continue;
                    }
                    builder.Append('-');
                }
            }

            var slug = builder.ToString().Trim('-');
            return Regex.Replace(slug, "-{2,}", "-");
        }
    }
}


