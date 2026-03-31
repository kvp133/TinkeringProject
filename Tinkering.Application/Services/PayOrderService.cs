using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Interfaces;
using System.Text.Json;
using System.Linq;
using System.Linq.Expressions;
using Tinkering.Utils;
using Tinkering.Domain.Models.Common;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;
using Tinkering.Constants;

namespace Tinkering.Application.Services
{
    public class PayOrderService : IPayOrderService
    {
        private readonly IBaseRepository<Pay_Order> _repo;
        private readonly IBaseRepository<Pay_Transaction> _transactionRepo;
        private readonly IBaseRepository<Stu_CourseEnrollment> _enrollmentRepo;
        private readonly IMstCourseRepository _courseRepo;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        private readonly IPayOSService _payOSService;
        private readonly IPayOrderNotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IVideoRepository _videoRepo;
        private readonly IVideoService _videoService;
        private readonly IEmailService _emailService;
        private readonly IBaseRepository<Mst_CourseModule> _repoCourseModule;
        private readonly IBaseRepository<Mst_Lesson> _repoLesson;
        private readonly IBaseRepository<Cor_LessonPart> _repoLessonPart;
        private readonly IBaseRepository<Cor_LessonPartVideo> _repoLessonPartVideo;
        private readonly IElasticService _elasticService;
        public PayOrderService(
            IBaseRepository<Pay_Order> repo,
            IBaseRepository<Pay_Transaction> transactionRepo,
            IBaseRepository<Stu_CourseEnrollment> enrollmentRepo,
            IMstCourseRepository courseRepo,
            IMapper mapper,
            ICurrentUserService currentUser,
            IPayOSService payOSService,
            IPayOrderNotificationService notificationService,
            UserManager<ApplicationUser> userManager,
            IVideoRepository videoRepo,
            IVideoService videoService,
            IEmailService emailService,
            IBaseRepository<Mst_CourseModule> repoCourseModule,
            IBaseRepository<Mst_Lesson> repoLesson,
            IBaseRepository<Cor_LessonPart> repoLessonPart,
            IBaseRepository<Cor_LessonPartVideo> repoLessonPartVideo,
            IElasticService elasticService)
        {
            _repo = repo;
            _transactionRepo = transactionRepo;
            _enrollmentRepo = enrollmentRepo;
            _courseRepo = courseRepo;
            _mapper = mapper;
            _currentUser = currentUser;
            _payOSService = payOSService;
            _notificationService = notificationService;
            _userManager = userManager;
            _videoRepo = videoRepo;
            _videoService = videoService;
            _emailService = emailService;
            _repoCourseModule = repoCourseModule;
            _repoLesson = repoLesson;
            _repoLessonPart = repoLessonPart;
            _repoLessonPartVideo = repoLessonPartVideo;
            _elasticService = elasticService;
        }        
        public async Task<ApiResponse<PayOrderResponse>> CreatePayOrderAsync(CreatePayOrderRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _repo.BeginTransactionAsync(cancellationToken);

                if (_currentUser.GetUserId() == null)
                {
                    throw new Exception("Người dùng chưa đăng nhập");
                }
                if (_currentUser.GetEmail() == null)
                {
                    throw new Exception("Người dùng phải thêm email để đăng kí khóa học");
                }
                var user = await _userManager.FindByIdAsync(_currentUser.GetUserId() ?? string.Empty);
                if (user == null)
                {
                    throw new Exception("Người dùng không tồn tại");
                }
                if (!user.EmailConfirmed)
                {
                    throw new Exception("Người dùng phải xác thực email để đăng kí khóa học");
                }
                if (user.Email == null)
                {
                    throw new Exception("Người dùng phải thêm email để đăng kí khóa học");
                }
                var currentUserId = _currentUser.GetUserId() ?? string.Empty;
                var isEnrolled = await _enrollmentRepo.AnyAsync(x => x.UserId == currentUserId && x.CourseID == request.CourseId, cancellationToken);
                if (isEnrolled)
                {
                    throw new Exception("Bạn đã đăng kí khóa học này");
                }
                // Kiểm tra xem user đã có order cho khóa học này chưa
                var existingOrder = await _repo.AnyAsync(x => x.UserId == currentUserId && x.CourseID == request.CourseId, cancellationToken);
                if (existingOrder)
                {
                    throw new Exception("Bạn đã tạo đơn hàng cho khóa học này");
                }
                // Chỉ được mua khóa học ở trạng thái Active và Published
                var course = await _courseRepo.GetByIdAsync(request.CourseId, cancellationToken);
                if (course == null)
                {
                    throw new Exception("Khóa học không tồn tại");
                }
                if (!course.FlagActive || course.Status != Mst_Course.CourseStatus.Published)
                {
                    throw new Exception("Khóa học không được mua hoặc không tồn tại");
                }

                // Nếu khóa học miễn phí, enroll ngay và bỏ qua PayOS
                if (course.SalePrice <= 0)
                {
                    var enrollment = new Stu_CourseEnrollment
                    {
                        UserId = currentUserId,
                        CourseID = request.CourseId,
                        IsFavorite = false,
                        CreateBy = currentUserId,
                        CreateDTime = DateTime.UtcNow,
                        FlagActive = true
                    };
                    await _enrollmentRepo.AddAsync(enrollment, cancellationToken);
                    await _repo.CommitTransactionAsync(cancellationToken);

                    await TrackOrderBehaviorAsync(currentUserId, course, cancellationToken);
                    await GrantVideoPermissionsAsync(course.CourseID, currentUserId, cancellationToken);

                    var freeResponse = new PayOrderResponse
                    {
                        OrderId = 0,
                        OrderCode = string.Empty,
                        TotalAmount = 0,
                        Status = "FreeCourse",
                        CourseTitleSnapshot = course.CourseTitle
                    };

                    await SendPaymentSuccessEmailAsync(currentUserId, course.CourseID, freeResponse, cancellationToken);

                    return ApiResponse<PayOrderResponse>.Success(freeResponse, "Khóa học miễn phí, bạn đã được ghi danh thành công");
                }

                var payOrder = new Pay_Order
                {
                    UserId = currentUserId,
                    CourseID = request.CourseId,
                    TotalAmount = course.SalePrice,
                    CourseTitleSnapshot = course.CourseTitle,
                    UnitPrice = course.SalePrice,
                    Quantity = 1,
                    LineTotal = course.SalePrice,
                    CreateBy = currentUserId,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };
                await _repo.AddAsync(payOrder, cancellationToken);
                // Tạo thanh toán với PayOS
                var payOSRequest = new PayOSPaymentRequest
                {
                    OrderId = (int)payOrder.OrderId,
                    Amount = payOrder.TotalAmount,
                    Description = payOrder.CourseTitleSnapshot,
                    ReturnUrl = "https://tinkering.vn/payment/success",
                    CancelUrl = "https://tinkering.vn/payment/cancel"
                };

                var payOSResponse = await _payOSService.CreatePaymentAsync(payOSRequest, cancellationToken);
                if (!payOSResponse.IsSuccess)
                {
                    throw new Exception(payOSResponse.Message);
                }

                // Update Pay_Order với thông tin từ PayOS
                payOrder.OrderCode = payOSResponse.Data?.Data?.PaymentId ?? payOrder.OrderId.ToString();
                payOrder.CheckoutUrl = payOSResponse.Data?.Data?.CheckoutUrl;
                payOrder.QrCodeImage = payOSResponse.Data?.Data?.QrCode;
                await _repo.UpdateAsync(payOrder, cancellationToken);

                // Tạo Pay_Transaction để track transaction từ PayOS
                // Note: Transaction sẽ được flush vào DB transaction khi CommitTransactionAsync được gọi
                var transaction = new Pay_Transaction
                {
                    OrderId = payOrder.OrderId,
                    Provider = "PayOS",
                    ProviderTransactionCode = payOSResponse.Data?.Data?.PaymentId ?? payOrder.OrderId.ToString(),
                    Amount = payOrder.TotalAmount,
                    Status = Constants.TransactionStatus.Pending,
                    CreateBy = _currentUser.GetUserId() ?? string.Empty,
                    CreateDTime = DateTime.UtcNow,
                    FlagActive = true
                };

                await _transactionRepo.AddAsync(transaction, cancellationToken);

                // Commit transaction - cả Pay_Order và Pay_Transaction sẽ được commit cùng lúc
                await _repo.CommitTransactionAsync(cancellationToken);
                var payOrderResponse = _mapper.Map<PayOrderResponse>(payOrder);
                payOrderResponse.Currency = payOSResponse.Data?.Data?.Currency ?? string.Empty;
                payOrderResponse.AccountNumber = payOSResponse.Data?.Data?.AccountNumber ?? string.Empty;
                payOrderResponse.Bin = payOSResponse.Data?.Data?.Bin ?? string.Empty;
                
                return ApiResponse<PayOrderResponse>.Success(payOrderResponse, "Tạo đơn hàng thanh toán thành công");
            }
            catch (Exception ex)
            {
                await _repo.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<PayOrderResponse>.Error(ex.Message, 500);
            }
        }

        private async Task TrackOrderBehaviorAsync(string userId, Mst_Course course, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId) || course == null)
            {
                return;
            }

            try
            {
                await _elasticService.RecordUserBehaviorAsync(new UserBehaviorEventDto
                {
                    UserId = userId,
                    Action = UserBehaviorAction.RegisterCourse,
                    CourseId = course.CourseID,
                    CategoryId = course.CategoryID,
                    LevelId = course.LevelID
                }, cancellationToken);
            }
            catch
            {
                // Ignore logging errors to avoid blocking order creation
            }
        }

        private async Task GrantVideoPermissionsAsync(long courseId, string userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            var modules = await _repoCourseModule.FindAsync(x => x.CourseID == courseId, cancellationToken);
            var moduleIds = modules.Select(m => m.CourseModuleID).ToList();
            if (!moduleIds.Any())
            {
                return;
            }

            var lessons = await _repoLesson.FindAsync(x => moduleIds.Contains(x.ModuleID), cancellationToken);
            var lessonIds = lessons.Select(l => l.LessonID).ToList();
            if (!lessonIds.Any())
            {
                return;
            }

            var lessonParts = await _repoLessonPart.Query()
                .Where(x => lessonIds.Contains(x.LessonId) && x.Type == Cor_LessonPart.LessonPartType.Video)
                .Include(x => x.Video)
                .ToListAsync(cancellationToken);

            var videoIds = lessonParts
                .Where(x => x.Video != null)
                .Select(x => x.Video!.VideoId)
                .Distinct()
                .ToList();

            foreach (var videoId in videoIds)
            {
                try
                {
                    await _videoService.GrantVideoPermissionAsync(
                        videoId,
                        userId,
                        Vid_VideoPermission.VideoPermissionType.View,
                        null,
                        null,
                        cancellationToken);
                }
                catch
                {
                    // Ignore individual video failures
                }
            }
        }

        private async Task SendPaymentSuccessEmailAsync(string userId, long courseId, PayOrderResponse orderResponse, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || string.IsNullOrEmpty(user.Email))
                {
                    return;
                }

                var course = await _courseRepo.GetByIdAsync(courseId, cancellationToken);
                if (course == null)
                {
                    return;
                }

                var courseLink = $"https://tinkering.vn/courses/{course.Slug}";
                var formattedAmount = orderResponse.TotalAmount.ToString("N0");
                var userName = user.LastName ?? user.FirstName ?? "Bạn";

                var emailContent = CUtils.SafeFormatter.Html(
                    EmailTemplates.PaymentSuccessTemplate,
                    orderResponse.CourseTitleSnapshot ?? "Khóa học",
                    userName,
                    orderResponse.OrderCode ?? orderResponse.OrderId.ToString(),
                    formattedAmount,
                    courseLink
                );

                await _emailService.SendAsync(
                    user.Email,
                    $"Thanh toán thành công - {orderResponse.CourseTitleSnapshot}",
                    emailContent,
                    userName,
                    null,
                    cancellationToken
                );
            }
            catch
            {
                // Ignore email errors to avoid impacting main flow
            }
        }

        public async Task<ApiResponse<PayOrderResponse>> GetPayOrderByIdAsync(long orderId, CancellationToken cancellationToken = default)
        {
            try
            {
                // learner thì tầm nhìn dữ liệu chỉ là của chính mình còn Manager thì tầm nhìn dữ liệu là tất cả
                if (_currentUser.GetUserId() != null && _currentUser.GetUserId() != (await _repo.GetByIdAsync(orderId, cancellationToken))?.UserId)
                {
                    throw new Exception("Bạn không có quyền xem đơn hàng này");
                }
                else
                {
                    var payOrder = await _repo.GetByIdAsync(orderId, cancellationToken);
                    if (payOrder == null)
                    {
                        return ApiResponse<PayOrderResponse>.NotFound($"Không tìm thấy đơn hàng với id {orderId}");
                    }
                    return ApiResponse<PayOrderResponse>.Success(_mapper.Map<PayOrderResponse>(payOrder), "Lấy đơn hàng thanh toán thành công");
                }
            }
            catch (Exception ex)
            {
                return ApiResponse<PayOrderResponse>.Error(ex.Message, 500);
            }
        }

        public async Task<ApiResponse<PagedResult<PayOrderResponse>>> GetPayOrdersAsync(PagedRequest request,string? status = null, long? courseId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUserId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return ApiResponse<PagedResult<PayOrderResponse>>.Unauthorized("Bạn cần đăng nhập để xem danh sách đơn hàng thanh toán");
                }

                var currentUser = await _userManager.FindByIdAsync(currentUserId);
                if (currentUser == null)
                {
                    return ApiResponse<PagedResult<PayOrderResponse>>.Unauthorized("Không tìm thấy thông tin người dùng");
                }

                var roles = await _userManager.GetRolesAsync(currentUser);
                var isManager = roles.Any(role =>
                    role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                    role.Equals("Manager", StringComparison.OrdinalIgnoreCase));

                Expression<Func<Pay_Order, bool>>? predicate = null;
                var hasStatus = !string.IsNullOrEmpty(status);
                var hasCourse = courseId.HasValue;

                if (hasStatus && hasCourse)
                {
                    var normalizedStatus = status!;
                    var normalizedCourseId = courseId!.Value;
                    predicate = isManager
                        ? (x => x.Status == normalizedStatus && x.CourseID == normalizedCourseId)
                        : (x => x.UserId == currentUserId && x.Status == normalizedStatus && x.CourseID == normalizedCourseId);
                }
                else if (hasStatus)
                {
                    var normalizedStatus = status!;
                    predicate = isManager
                        ? (x => x.Status == normalizedStatus)
                        : (x => x.UserId == currentUserId && x.Status == normalizedStatus);
                }
                else if (hasCourse)
                {
                    var normalizedCourseId = courseId!.Value;
                    predicate = isManager
                        ? (x => x.CourseID == normalizedCourseId)
                        : (x => x.UserId == currentUserId && x.CourseID == normalizedCourseId);
                }
                else if (!isManager)
                {
                    predicate = x => x.UserId == currentUserId;
                }
                
                var pagedResult = await _repo.GetPagedAsync(request, predicate, cancellationToken);
                return ApiResponse<PagedResult<PayOrderResponse>>.Success(_mapper.Map<PagedResult<PayOrderResponse>>(pagedResult), "Lấy danh sách đơn hàng thanh toán thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<PagedResult<PayOrderResponse>>.Error(ex.Message, 500);
            }
        }

        public async Task<ApiResponse<bool>> ProcessWebhookAsync(PayOSWebhookRequest webhookRequest, string signature, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validate webhook data
                if (webhookRequest.data == null)
                {
                    return ApiResponse<bool>.Error("Dữ liệu webhook không hợp lệ", 200);
                }

                // Convert PayOSWebhookRequest to WebhookType and verify using PayOS SDK
                var webhookType = _payOSService.ConvertToWebhookType(webhookRequest);
                var verifyResult = _payOSService.VerifyPaymentWebhook(webhookType);
                if (!verifyResult.IsSuccess || !verifyResult.Data)
                {
                    return ApiResponse<bool>.Error("Signature không hợp lệ", 200);
                }

                var orderCode = webhookRequest.data.orderCode.ToString();
                
                // Tìm Pay_Order theo OrderCode
                var orders = await _repo.FindAsync(x => x.OrderCode == orderCode, cancellationToken);
                var payOrder = orders.FirstOrDefault();
                
                if (payOrder == null)
                {
                    return ApiResponse<bool>.Error($"Không tìm thấy đơn hàng với OrderCode {orderCode}", 200);
                }

                await _repo.BeginTransactionAsync(cancellationToken);

                try
                {
                    // Tìm Pay_Transaction theo OrderId
                    var transactions = await _transactionRepo.FindAsync(x => x.OrderId == payOrder.OrderId, cancellationToken);
                    var transaction = transactions.FirstOrDefault();

                    // Xác định trạng thái dựa trên webhook
                    var isSuccess = webhookRequest.success && webhookRequest.code == "00" && webhookRequest.data.code == "00";
                    var orderStatus = isSuccess ? "Paid" : "Failed";
                    var transactionStatus = isSuccess ? Constants.TransactionStatus.Succeeded : Constants.TransactionStatus.Failed;

                    // Cập nhật Pay_Order
                    payOrder.Status = orderStatus;
                    payOrder.LogUpdBy = "PayOS_Webhook";
                    payOrder.LogUpdDTime = DateTime.UtcNow;
                    await _repo.UpdateAsync(payOrder, cancellationToken);

                    // Cập nhật Pay_Transaction nếu tồn tại
                    if (transaction != null)
                    {
                        transaction.Status = transactionStatus;
                        transaction.RawPayloadJson = JsonSerializer.Serialize(webhookRequest);
                        transaction.LogUpdBy = "PayOS_Webhook";
                        transaction.LogUpdDTime = DateTime.UtcNow;
                        await _transactionRepo.UpdateAsync(transaction, cancellationToken);
                    }
                    else
                    {
                        // Tạo transaction mới nếu chưa tồn tại
                        transaction = new Pay_Transaction
                        {
                            OrderId = payOrder.OrderId,
                            Provider = "PayOS",
                            ProviderTransactionCode = orderCode,
                            Amount = payOrder.TotalAmount,
                            Status = transactionStatus,
                            RawPayloadJson = JsonSerializer.Serialize(webhookRequest),
                            CreateBy = "PayOS_Webhook",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        await _transactionRepo.AddAsync(transaction, cancellationToken);
                    }

                    // Nếu thanh toán thành công, enroll user vào course
                    if (isSuccess)
                    {
                        // Kiểm tra xem user đã enroll chưa
                        var existingEnrollments = await _enrollmentRepo.FindAsync(
                            x => x.UserId == payOrder.UserId && x.CourseID == payOrder.CourseID,
                            cancellationToken);

                        if (!existingEnrollments.Any())
                        {
                            var enrollment = new Stu_CourseEnrollment
                            {
                                UserId = payOrder.UserId,
                                CourseID = payOrder.CourseID,
                                IsFavorite = false,
                                CreateBy = payOrder.UserId,
                                CreateDTime = DateTime.UtcNow,
                                FlagActive = true
                            };
                            await _enrollmentRepo.AddAsync(enrollment, cancellationToken);
                        }
                    }
                    
                    if (isSuccess)
                    {
                        await GrantVideoPermissionsAsync(payOrder.CourseID, payOrder.UserId, cancellationToken);
                    }

                    await _repo.CommitTransactionAsync(cancellationToken);

                    if (isSuccess)
                    {
                        var webhookOrderResponse = _mapper.Map<PayOrderResponse>(payOrder);
                        await SendPaymentSuccessEmailAsync(payOrder.UserId, payOrder.CourseID, webhookOrderResponse, cancellationToken);
                    }
                    var courseInfo = await _courseRepo.GetByIdAsync(payOrder.CourseID, cancellationToken);
                    if (courseInfo != null)
                    {
                        await TrackOrderBehaviorAsync(payOrder.UserId, courseInfo, cancellationToken);
                    }
                    // Gửi SignalR notification nếu thanh toán thành công
                    if (isSuccess)
                    {
                        try
                        {
                            await _notificationService.SendPaymentSuccessNotificationAsync(
                                payOrder.UserId,
                                payOrder.OrderId,
                                payOrder.OrderCode ?? payOrder.OrderId.ToString(),
                                payOrder.CourseID,
                                payOrder.CourseTitleSnapshot ?? "Khóa học",
                                payOrder.TotalAmount
                            );
                        }
                        catch
                        {
                            // Log nhưng không throw để không ảnh hưởng đến flow chính
                            // SignalR error không nên làm fail webhook processing
                        }
                    }
                    
                    return ApiResponse<bool>.Success(true, "Xử lý webhook thành công");
                }
                catch (Exception)
                {
                    await _repo.RollbackTransactionAsync(cancellationToken);
                    throw;
                }
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error($"Lỗi xử lý webhook: {ex.Message}", 200);
            }
        }
    }
}