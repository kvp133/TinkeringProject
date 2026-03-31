using Tinkering.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Tinkering.Domain.Models;

namespace Tinkering.WEBAPI.Data
{
    public static class SeedData
    {
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 1000;

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationContextDB>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            // Ensure database is created with retry
            await ExecuteWithRetryAsync(async () =>
            {
                await context.Database.EnsureCreatedAsync();
            });

            //// Seed Roles
            //await SeedRolesAsync(roleManager);

            ////// Seed Permissions
            //await SeedPermissionsAsync(context);

            ////// Seed Role-Permissions mapping
            //await SeedRolePermissionsAsync(context, roleManager);

            ////// Seed Sample Users
            //await SeedSampleUsersAsync(userManager);

            ////// Seed Categories
            //await SeedCategoriesAsync(context);

            ////// Seed Level
            //await SeedLevelsAsync(context);
        }

        private static async Task ExecuteWithRetryAsync(Func<Task> operation, int maxRetries = MaxRetries)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    await operation();
                    return;
                }
                catch (Exception ex) when (IsTransientException(ex) && attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMs * attempt);
                }
            }
            // Last attempt, let exception propagate
            await operation();
        }

        private static bool IsTransientException(Exception ex)
        {
            // Check for common transient database exceptions
            if (ex is DbUpdateException dbEx && dbEx.InnerException != null)
            {
                var innerEx = dbEx.InnerException;
                var innerExType = innerEx.GetType().Name;
                
                // Check for SQL Server exceptions (both System.Data.SqlClient and Microsoft.Data.SqlClient)
                if (innerExType.Contains("SqlException"))
                {
                    // Use reflection to get error number if available
                    var numberProperty = innerEx.GetType().GetProperty("Number");
                    if (numberProperty != null)
                    {
                        var number = (int)(numberProperty.GetValue(innerEx) ?? -1);
                        return number == -2 || // Timeout
                               number == 1205 || // Deadlock
                               number == 2 || // Connection timeout
                               number == 53 || // Network error
                               number == 121 || // Semaphore timeout
                               number == 1222; // Lock timeout
                    }
                }
            }
            
            // Also check for timeout exceptions
            return ex is TimeoutException || 
                   ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase) ||
                   ex.Message.Contains("transient", StringComparison.OrdinalIgnoreCase);
        }

        private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            var roles = new[]
            {
                new ApplicationRole { Name = "Manager", Description = "Quản lý hệ thống", CreateBy = "System",FlagActive = true },
                new ApplicationRole { Name = "Learner", Description = "Người học khóa học", CreateBy = "System",FlagActive = true },
                new ApplicationRole { Name = "Instructor", Description = "Quản lý nội dung khóa học mà mình tạo", CreateBy = "System",FlagActive = true },
                new ApplicationRole { Name = "Moderator", Description = "Có thể xem và kiểm duyệt nội dung.", CreateBy = "System",FlagActive = true },
                new ApplicationRole { Name = "HR", Description = "Có thể quản lý tài khoản", CreateBy = "System",FlagActive = true }
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name!))
                {
                    await roleManager.CreateAsync(role);
                }
            }
        }


        private static async Task SeedSampleUsersAsync(UserManager<ApplicationUser> userManager)
        {
            // Admin User
            await CreateUserIfNotExists(userManager, "manager@gmail.com", "Kiều Việt", "Phước", "Manager@123", "Manager", true);

            // Instructor User
            await CreateUserIfNotExists(userManager, "instructor@gmail.com", "Hoàng Anh", "Quốc", "Instructor@123", "Instructor", false);

            // Instructor User
            await CreateUserIfNotExists(userManager, "instructor2@gmail.com", "Hoàng Anh", "Quốc", "Instructor@123", "Instructor2", false);

            // Learner User
            await CreateUserIfNotExists(userManager, "learner@gmail.com", "Lê Văn", "Đức", "Learner@123", "Learner", false);

            // Learner2 User
            await CreateUserIfNotExists(userManager, "learner2@gmail.com", "Lê Văn", "Đức", "Learner@123", "Learner2", false);

            // Moderator User
            await CreateUserIfNotExists(userManager, "moderator@gmail.com", "Nguyễn Quang", "Minh", "Moderator@123", "Moderator", false);

            // HR User
            await CreateUserIfNotExists(userManager, "hr@gmail.com", "Nguyễn Quang", "Minh", "HumanResource@123", "HR", false);
        }

        private static async Task CreateUserIfNotExists(UserManager<ApplicationUser> userManager,
            string email, string firstName, string lastName, string password, string role, bool isAdmin)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // Lấy phần trước @ của email làm UserName
                var userName = email.Split('@')[0];
                
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    CreateBy = "System",
                    FlagActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
            else
            {
                // Update UserName nếu user đã tồn tại nhưng UserName chưa đúng
                var userName = email.Split('@')[0];
                if (user.UserName != userName)
                {
                    user.UserName = userName;
                    await userManager.UpdateAsync(user);
                }
            }
        }

        private static async Task SeedPermissionsAsync(ApplicationContextDB context)
        {
            var permissions = new[]
            {
                // MstLevelController
                new Sys_Permission { PermissionCode = "MSTLEVEL_GETALL", PermissionName = "Lấy danh sách cấp độ", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTLEVEL_GETALLACTIVE", PermissionName = "Lấy danh sách cấp độ active", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTLEVEL_GETBYID", PermissionName = "Lấy cấp độ theo id", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTLEVEL_GETPAGED", PermissionName = "Lấy cấp độ có phân trang", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTLEVEL_CREATE", PermissionName = "Tạo cấp độ", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTLEVEL_UPDATE", PermissionName = "Cập nhật cấp độ", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTLEVEL_DELETE", PermissionName = "Xóa cấp độ", CreateBy = "System", FlagActive = true },

                // MstCategoryController
                new Sys_Permission { PermissionCode = "MSTCATEGORY_GETALL", PermissionName = "Lấy danh sách danh mục", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCATEGORY_GETALLACTIVE", PermissionName = "Lấy danh sách danh mục active", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCATEGORY_GETBYID", PermissionName = "Lấy danh mục theo id", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCATEGORY_GETPAGED", PermissionName = "Lấy danh mục có phân trang", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCATEGORY_CREATE", PermissionName = "Tạo danh mục", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCATEGORY_UPDATE", PermissionName = "Cập nhật danh mục", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCATEGORY_DELETE", PermissionName = "Xóa danh mục", CreateBy = "System", FlagActive = true },

                // UserController
                new Sys_Permission { PermissionCode = "USER_GETUSER", PermissionName = "Lấy danh sách người dùng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_GETPROFILE", PermissionName = "Lấy thông tin cơ bản của người dùng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_GETME", PermissionName = "Lấy thông tin người dùng hiện tại", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_GETBYID", PermissionName = "Lấy thông tin người dùng theo id", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_CREATE", PermissionName = "Tạo người dùng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_UPDATE", PermissionName = "Cập nhật người dùng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_DELETE", PermissionName = "Xóa người dùng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_CHANGEPASSWORD", PermissionName = "Cập nhật mật khẩu người dùng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_UPDATEME", PermissionName = "Cập nhật thông tin người dùng hiện tại", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_CHANGEMYAVTAR", PermissionName = "Cập nhật ảnh đại diện người dùng hiện tại", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_CHANGEUSERAVTAR", PermissionName = "Cập nhật ảnh đại diện người dùng theo id", CreateBy = "System", FlagActive = true },
                
                // Mst_Course
                new Sys_Permission { PermissionCode = "MSTCOURSE_CREATE", PermissionName = "Tạo khóa học", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_GETBYID", PermissionName = "Lấy thông tin khóa học theo id", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSEMODULE_GETBYID", PermissionName = "Lấy modules và lessons theo id khóa học", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSELESSONPART_GETBYLESSONID", PermissionName = "Lấy lesson parts theo lesson id", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_GETMYCOURSESTEACHER", PermissionName = "Lấy danh sách khóa học do giáo viên hiện tại tạo (phân trang)", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_GETALLNONDRAFT", PermissionName = "Lấy tất cả khóa học không phải Draft (phân trang + search)", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_SUBMIT", PermissionName = "Giáo viên submit khóa học sang Pending", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_APPROVE", PermissionName = "Moderator duyệt khóa học sang trạng thái Approved", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_PUBLISH", PermissionName = "Manager xuất bản khóa học sang trạng thái Published", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_UNPUBLISH", PermissionName = "Manager gỡ xuất bản khóa học sang trạng thái Unpublished", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_REJECT", PermissionName = "Moderator từ chối và chuyển trạng thái về Draft", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_GETBYSLUG", PermissionName = "Lấy thông tin khóa học theo slug", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_RECOMMEND_VIEW", PermissionName = "Xem danh sách khóa học đề xuất", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "MSTCOURSE_DELETE", PermissionName = "Xóa khóa học", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "ROLE_VIEW", PermissionName = "Xem danh sách & chi tiết vai trò", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "ROLE_CREATE", PermissionName = "Tạo mới vai trò", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "ROLE_UPDATE", PermissionName = "Cập nhật vai trò", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "ROLE_DELETE", PermissionName = "Xóa vai trò", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "ROLE_ASSIGN", PermissionName = "Gán permissions hoặc users cho vai trò", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "PERMISSION_VIEW", PermissionName = "Xem danh sách & chi tiết quyền", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "USER_VIEW", PermissionName = "Xem danh sách & thông tin người dùng", CreateBy = "System", FlagActive = true },

                // PayOrderController
                new Sys_Permission { PermissionCode = "PAYORDER_CREATE", PermissionName = "Tạo đơn hàng thanh toán", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "PAYORDER_VIEW", PermissionName = "Xem danh sách & thông tin đơn hàng thanh toán", CreateBy = "System", FlagActive = true },

                // CorLessonPartController
                new Sys_Permission { PermissionCode = "CORLESSONPART_GETBYLESSONID", PermissionName = "Lấy danh sách lesson part theo lesson ID", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_GETBYID", PermissionName = "Lấy chi tiết lesson part theo ID", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_MARKTHEORYCOMPLETION", PermissionName = "Đánh dấu hoàn thành theory", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_UPDATEVIDEOPROGRESS", PermissionName = "Cập nhật tiến độ xem video", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_SUBMITQUIZ", PermissionName = "Gửi kết quả quiz", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_SUBMITCODE", PermissionName = "Gửi code submission", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_RUNCODE", PermissionName = "Chạy thử code (không lưu lịch sử)", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_GETCODEHISTORY", PermissionName = "Lấy lịch sử submit code", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CORLESSONPART_GETQUIZHISTORY", PermissionName = "Lấy lịch sử quiz đã làm", CreateBy = "System", FlagActive = true },

                // StuCourseRatingController
                new Sys_Permission { PermissionCode = "COURSERATING_CREATE", PermissionName = "Tạo/Cập nhật đánh giá khóa học", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "COURSERATING_VIEW", PermissionName = "Xem đánh giá của bản thân", CreateBy = "System", FlagActive = true },
               // new Sys_Permission { PermissionCode = "COURSERATING_DELETE", PermissionName = "Xóa đánh giá của bản thân", CreateBy = "System", FlagActive = true },

                // StuCourseCertificateController
                new Sys_Permission { PermissionCode = "CERTIFICATE_GENERATE", PermissionName = "Tạo chứng chỉ hoàn thành khóa học", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "CERTIFICATE_VIEW", PermissionName = "Xem danh sách chứng chỉ", CreateBy = "System", FlagActive = true },

                // ReportController
                new Sys_Permission { PermissionCode = "REPORT_LEARNER_DASHBOARD", PermissionName = "Xem dashboard học viên hiện tại", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_MANAGER_DASHBOARD", PermissionName = "Xem dashboard tổng quan cho manager", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_MANAGER_REVENUE_TREND", PermissionName = "Xem biểu đồ doanh thu theo ngày", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_MANAGER_REGISTRATION_TREND", PermissionName = "Xem biểu đồ học viên mới theo tháng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_INSTRUCTOR_DASHBOARD", PermissionName = "Xem dashboard instructor hiện tại", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_INSTRUCTOR_ENROLLMENT_TREND", PermissionName = "Xem thống kê đăng ký khóa học theo tháng", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_INSTRUCTOR_TOP_ENROLLED_COURSES", PermissionName = "Xem top khóa học được đăng ký nhiều nhất", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_HR_DASHBOARD", PermissionName = "Xem dashboard HR", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_HR_ROLE_REGISTRATION", PermissionName = "Xem thống kê đăng ký theo role", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_MANAGER_REVENUE_STATISTICS", PermissionName = "Xem thống kê doanh thu của instructor", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_MANAGER_REVENUE_STATISTICS_EXPORT_EXCEL", PermissionName = "Xuất file Excel thống kê doanh thu của instructor", CreateBy = "System", FlagActive = true },
                new Sys_Permission { PermissionCode = "REPORT_MANAGER_REVENUE_STATISTICS_EXPORT_PDF", PermissionName = "Xuất file PDF thống kê doanh thu của instructor", CreateBy = "System", FlagActive = true },
            };

            var permissionsToAdd = new List<Sys_Permission>();
            
            foreach (var permission in permissions)
            {
                if (!await context.Sys_Permissions.AnyAsync(p => p.PermissionCode == permission.PermissionCode))
                {
                    permissionsToAdd.Add(permission);
                }
            }

            if (permissionsToAdd.Any())
            {
                await context.Sys_Permissions.AddRangeAsync(permissionsToAdd);
                await ExecuteWithRetryAsync(async () =>
                {
                    await context.SaveChangesAsync();
                });
            }
        }

        private static async Task SeedRolePermissionsAsync(ApplicationContextDB context, RoleManager<ApplicationRole> roleManager)
        {
            var managerRole = await roleManager.FindByNameAsync("Manager");
            var instructorRole = await roleManager.FindByNameAsync("Instructor");
            var learnerRole = await roleManager.FindByNameAsync("Learner");
            var moderatorRole = await roleManager.FindByNameAsync("Moderator");
            var hrRole = await roleManager.FindByNameAsync("HR");

            // Ensure permissions exist
            var permissionCodes = new[]
            {
                "MSTLEVEL_GETALL",
                "MSTLEVEL_GETALLACTIVE",
                "MSTLEVEL_GETBYID",
                "MSTLEVEL_GETPAGED",
                "MSTLEVEL_CREATE",
                "MSTLEVEL_UPDATE",
                "MSTLEVEL_DELETE",
                "USER_GETUSER",
                "USER_GETPROFILE",
                "USER_GETME",
                "USER_GETBYID",
                "USER_CREATE",
                "USER_UPDATE",
                "USER_DELETE",
                "USER_CHANGEPASSWORD",
                "USER_UPDATEME",
                "USER_CHANGEMYAVTAR",
                "USER_CHANGEUSERAVTAR",
                "MSTCOURSE_CREATE",
                "MSTCOURSEMODULE_GETBYID",
                "MSTCOURSELESSONPART_GETBYLESSONID",
                "MSTCOURSE_GETBYID",
                "MSTCOURSE_GETMYCOURSESTEACHER",
                "MSTCOURSE_GETALLNONDRAFT",
                "MSTCOURSE_SUBMIT",
                "MSTCOURSE_APPROVE",
                "MSTCOURSE_PUBLISH",
                "MSTCOURSE_UNPUBLISH",
                "MSTCOURSE_REJECT",
                "MSTCOURSE_GETBYSLUG",
                "MSTCOURSE_RECOMMEND_VIEW",
                "MSTCOURSE_DELETE",
                "CORLESSONPART_RUNCODE",
                "CORLESSONPART_GETCODEHISTORY",
                "CORLESSONPART_GETQUIZHISTORY",
                "REPORT_MANAGER_REVENUE_STATISTICS",
                "REPORT_MANAGER_REVENUE_STATISTICS_EXPORT_EXCEL",
                "REPORT_MANAGER_REVENUE_STATISTICS_EXPORT_PDF",
            };

            // Manager: ensure baseline permissions
            if (managerRole != null)
            {
                var managerPermissionsToAdd = new List<Sys_RolePermission>();
                
                foreach (var code in permissionCodes)
                {
                    if (!await context.Sys_RolePermissions.AnyAsync(rp => rp.RoleId == managerRole.Id && rp.PermissionCode == code))
                    {
                        managerPermissionsToAdd.Add(new Sys_RolePermission
                        {
                            RoleId = managerRole.Id,
                            PermissionCode = code,
                            CreateBy = "System",
                            FlagActive = true
                        });
                    }
                }
                
                if (managerPermissionsToAdd.Any())
                {
                    await context.Sys_RolePermissions.AddRangeAsync(managerPermissionsToAdd);
                }

                // Manager: add explicit role/permission/user view-management permissions
                var managerExplicitCodes = new[]
                {
                    "ROLE_VIEW","ROLE_CREATE","ROLE_UPDATE","ROLE_DELETE","ROLE_ASSIGN",
                    "PERMISSION_VIEW",
                    "USER_VIEW",
                    "REPORT_MANAGER_DASHBOARD",
                    "REPORT_MANAGER_REVENUE_TREND",
                    "REPORT_MANAGER_REGISTRATION_TREND"
                };

                var managerExplicitPermissionsToAdd = new List<Sys_RolePermission>();
                
                foreach (var code in managerExplicitCodes)
                {
                    if (!await context.Sys_RolePermissions.AnyAsync(rp => rp.RoleId == managerRole.Id && rp.PermissionCode == code))
                    {
                        managerExplicitPermissionsToAdd.Add(new Sys_RolePermission
                        {
                            RoleId = managerRole.Id,
                            PermissionCode = code,
                            CreateBy = "System",
                            FlagActive = true
                        });
                    }
                }
                
                if (managerExplicitPermissionsToAdd.Any())
                {
                    await context.Sys_RolePermissions.AddRangeAsync(managerExplicitPermissionsToAdd);
                }
            }

            // Teacher
            if (instructorRole != null)
            {
                var instructorPerms = new[] {"MSTCOURSE_DELETE","MSTCOURSE_GETBYSLUG","MSTCOURSE_SUBMIT", "MSTCOURSE_GETMYCOURSESTEACHER", "MSTCOURSE_CREATE", "MSTCOURSEMODULE_GETBYID", "MSTCOURSELESSONPART_GETBYLESSONID", "MSTCOURSE_GETBYID", "MSTLEVEL_GETALL", "MSTLEVEL_GETALLACTIVE", "MSTLEVEL_GETBYID", "MSTLEVEL_GETPAGED", "MSTLEVEL_CREATE", "MSTLEVEL_UPDATE", "MSTLEVEL_DELETE", "USER_GETUSER", "USER_GETPROFILE", "USER_GETME", "USER_GETBYID", "USER_CHANGEPASSWORD", "USER_UPDATEME", "USER_CHANGEMYAVTAR", "USER_CHANGEUSERAVTAR", "REPORT_INSTRUCTOR_DASHBOARD", "REPORT_INSTRUCTOR_ENROLLMENT_TREND", "REPORT_INSTRUCTOR_TOP_ENROLLED_COURSES" };
                var instructorPermissionsToAdd = new List<Sys_RolePermission>();
                
                foreach (var code in instructorPerms)
                {
                    if (!await context.Sys_RolePermissions.AnyAsync(rp => rp.RoleId == instructorRole.Id && rp.PermissionCode == code))
                    {
                        instructorPermissionsToAdd.Add(new Sys_RolePermission
                        {
                            RoleId = instructorRole.Id,
                            PermissionCode = code,
                            CreateBy = "System",
                            FlagActive = true
                        });
                    }
                }
                
                if (instructorPermissionsToAdd.Any())
                {
                    await context.Sys_RolePermissions.AddRangeAsync(instructorPermissionsToAdd);
                }
            }
            // HR
            if (hrRole != null)
            {
                var hrPerms = new[] {"MSTCOURSE_GETALLNONDRAFT","MSTCOURSE_APPROVE","MSTCOURSE_REJECT", "MSTLEVEL_GETALLACTIVE", "MSTLEVEL_GETBYID", "MSTLEVEL_GETPAGED", "MSTLEVEL_CREATE", "MSTLEVEL_UPDATE", "MSTLEVEL_DELETE", "USER_GETUSER", "USER_GETPROFILE", "USER_GETME", "USER_GETBYID", "USER_CHANGEPASSWORD", "USER_UPDATEME", "USER_CHANGEMYAVTAR", "USER_CHANGEUSERAVTAR", "REPORT_HR_DASHBOARD", "REPORT_HR_ROLE_REGISTRATION" };
                var hrPermissionsToAdd = new List<Sys_RolePermission>();
                
                foreach (var code in hrPerms)
                {
                    if (!await context.Sys_RolePermissions.AnyAsync(rp => rp.RoleId == hrRole.Id && rp.PermissionCode == code))
                    {
                        hrPermissionsToAdd.Add(new Sys_RolePermission
                        {
                            RoleId = hrRole.Id,
                            PermissionCode = code,
                            CreateBy = "System",
                            FlagActive = true
                        });
                    }
                }
                
                if (hrPermissionsToAdd.Any())
                {
                    await context.Sys_RolePermissions.AddRangeAsync(hrPermissionsToAdd);
                }
            }

            // Content Manager
            if (moderatorRole != null)
            {
                var cmPerms = new[] {"MSTCOURSEMODULE_GETBYID","MSTCOURSELESSONPART_GETBYLESSONID","MSTCOURSE_GETBYID","MSTCOURSE_GETALLNONDRAFT","MSTCOURSE_REJECT",
                    "MSTCOURSE_GETBYSLUG","MSTCOURSE_APPROVE", "MSTLEVEL_GETALL", "MSTLEVEL_GETALLACTIVE", "MSTLEVEL_GETBYID", "MSTLEVEL_GETPAGED", "MSTLEVEL_CREATE", "MSTLEVEL_UPDATE", "MSTLEVEL_DELETE", "USER_GETUSER", "USER_GETPROFILE", "USER_GETME", "USER_GETBYID", "USER_CHANGEPASSWORD", "USER_UPDATEME", "USER_CHANGEMYAVTAR", "USER_CHANGEUSERAVTAR" };
                var moderatorPermissionsToAdd = new List<Sys_RolePermission>();
                
                foreach (var code in cmPerms)
                {
                    if (!await context.Sys_RolePermissions.AnyAsync(rp => rp.RoleId == moderatorRole.Id && rp.PermissionCode == code))
                    {
                        moderatorPermissionsToAdd.Add(new Sys_RolePermission
                        {
                            RoleId = moderatorRole.Id,
                            PermissionCode = code,
                            CreateBy = "System",
                            FlagActive = true
                        });
                    }
                }
                
                if (moderatorPermissionsToAdd.Any())
                {
                    await context.Sys_RolePermissions.AddRangeAsync(moderatorPermissionsToAdd);
                }
            }

            // Student
            if (learnerRole != null)
            {
                var studentPerms = new[] {
                    "PAYORDER_CREATE"
                    ,"MSTLEVEL_GETALL"
                    , "MSTLEVEL_GETALLACTIVE"
                    , "MSTLEVEL_GETBYID"
                    , "MSTLEVEL_GETPAGED"
                    , "MSTLEVEL_CREATE"
                    , "MSTLEVEL_UPDATE"
                    , "MSTLEVEL_DELETE"
                    , "USER_GETUSER"
                    , "USER_GETPROFILE"
                    , "USER_GETME"
                    , "USER_GETBYID"
                    , "USER_CHANGEPASSWORD"
                    , "USER_UPDATEME"
                    , "USER_CHANGEMYAVTAR"
                    , "USER_CHANGEUSERAVTAR" 
                    , "PAYORDER_VIEW"
                    , "MSTCOURSE_GETBYSLUG"
                    , "MSTCOURSE_RECOMMEND_VIEW"
                    , "CORLESSONPART_GETBYLESSONID"
                    , "CORLESSONPART_GETBYID"
                    , "CORLESSONPART_MARKTHEORYCOMPLETION"
                    , "CORLESSONPART_UPDATEVIDEOPROGRESS"
                    , "CORLESSONPART_SUBMITQUIZ"
                    , "CORLESSONPART_SUBMITCODE"
                    , "CORLESSONPART_RUNCODE"
                    , "CORLESSONPART_GETCODEHISTORY"
                    , "CORLESSONPART_GETQUIZHISTORY"
                    , "COURSERATING_CREATE"
                    , "COURSERATING_VIEW"
                    , "COURSERATING_DELETE"
                    , "REPORT_LEARNER_DASHBOARD"
                    , "CERTIFICATE_GENERATE"
                    , "CERTIFICATE_VIEW"
                };
                var learnerPermissionsToAdd = new List<Sys_RolePermission>();
                
                foreach (var code in studentPerms)
                {
                    if (!await context.Sys_RolePermissions.AnyAsync(rp => rp.RoleId == learnerRole.Id && rp.PermissionCode == code))
                    {
                        learnerPermissionsToAdd.Add(new Sys_RolePermission
                        {
                            RoleId = learnerRole.Id,
                            PermissionCode = code,
                            CreateBy = "System",
                            FlagActive = true
                        });
                    }
                }
                
                if (learnerPermissionsToAdd.Any())
                {
                    await context.Sys_RolePermissions.AddRangeAsync(learnerPermissionsToAdd);
                }
            }

            await ExecuteWithRetryAsync(async () =>
            {
                await context.SaveChangesAsync();
            });
        }

        private static async Task SeedCategoriesAsync(ApplicationContextDB context)
        {
            var categories = new[]
            {
                new Mst_Category
                {
                    CategoryName = "Web",
                    CreateBy = "System",
                    FlagActive = true
                },
                new Mst_Category
                {
                    CategoryName = "Mobile",
                    CreateBy = "System",
                    FlagActive = true
                },
                new Mst_Category
                {
                    CategoryName = "Data",
                    CreateBy = "System",
                    FlagActive = true
                },
                new Mst_Category
                {
                    CategoryName = "Game",
                    CreateBy = "System",
                    FlagActive = true
                },
                new Mst_Category
                {
                    CategoryName = "Blockchain",
                    CreateBy = "System",
                    FlagActive = true
                }
            };

            var categoriesToAdd = new List<Mst_Category>();
            
            foreach (var category in categories)
            {
                if (!await context.Mst_Categories.AnyAsync(c => c.CategoryName == category.CategoryName))
                {
                    categoriesToAdd.Add(category);
                }
            }

            if (categoriesToAdd.Any())
            {
                await context.Mst_Categories.AddRangeAsync(categoriesToAdd);
                await ExecuteWithRetryAsync(async () =>
                {
                    await context.SaveChangesAsync();
                });
            }
        }
        private static async Task SeedLevelsAsync(ApplicationContextDB context)
        {
            var levels = new[]
            {
                new Mst_Level { LevelName = "Cơ bản", CreateBy = "System",OrderIdx = "1", FlagActive = true },
                new Mst_Level { LevelName = "Trung cấp", CreateBy = "System",OrderIdx = "2", FlagActive = true },
                new Mst_Level { LevelName = "Nâng cao", CreateBy = "System",OrderIdx = "3", FlagActive = true },
            };
            var levelsToAdd = new List<Mst_Level>();
            
            foreach (var level in levels)
            {
                if (!await context.Mst_Levels.AnyAsync(l => l.LevelName == level.LevelName))
                {
                    levelsToAdd.Add(level);
                }
            }
            
            if (levelsToAdd.Any())
            {
                await context.Mst_Levels.AddRangeAsync(levelsToAdd);
                await ExecuteWithRetryAsync(async () =>
                {
                    await context.SaveChangesAsync();
                });
            }
        }

    }
}
