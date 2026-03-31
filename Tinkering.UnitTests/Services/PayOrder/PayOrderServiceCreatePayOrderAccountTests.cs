using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;
using Vid_VideoPermission = Tinkering.Domain.Models.Vid_VideoPermission;

namespace Tinkering.UnitTests.Services.PayOrder
{
    /// <summary>
    /// UT-CreatePayOrder: Matrix-based tests for PayOrderService.CreatePayOrderAsync.
    /// </summary>
    public class PayOrderServiceCreatePayOrderAccountTests
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const long FreeCourseId = 200L;
        private const string ValidUserId = "user-1";
        private const string ValidEmail = "user@example.com";

        [Fact(DisplayName = "UTCID01 - Normal - Free course → enroll immediately")]
        public async Task CreatePayOrder_UTCID01_FreeCourse()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var courseRepo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var elasticService = mocks.ElasticService;
            var videoService = mocks.VideoService;
            var courseModuleRepo = mocks.CourseModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;
            var lessonPartVideoRepo = mocks.LessonPartVideoRepo;

            var course = new Mst_Course
            {
                CourseID = FreeCourseId,
                CourseTitle = "Free Course",
                Status = Mst_Course.CourseStatus.Published,
                FlagActive = true,
                SalePrice = 0
            };

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            courseRepo.Setup(r => r.GetByIdAsync(FreeCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            enrollmentRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CourseEnrollment>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_CourseEnrollment e, CancellationToken _) => e);
            elasticService.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            elasticService.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            videoService.Setup(v => v.GrantVideoPermissionAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Vid_VideoPermission.VideoPermissionType>(), It.IsAny<DateTime?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mocks.EmailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            courseModuleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_CourseModule>());
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Lesson>());
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(new List<Cor_LessonPart>()).AsQueryable());
            lessonPartVideoRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Cor_LessonPartVideo, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Cor_LessonPartVideo>());

            var request = new CreatePayOrderRequest { CourseId = FreeCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.Status.Should().Be("FreeCourse");
            result.Data.TotalAmount.Should().Be(0);
            enrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Stu_CourseEnrollment>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Normal - Paid course → create order with PayOS")]
        public async Task CreatePayOrder_UTCID02_PaidCourse()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var transactionRepo = mocks.TransactionRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var courseRepo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var payOSService = mocks.PayOSService;
            var mapper = mocks.Mapper;
            var emailService = mocks.EmailService;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Paid Course",
                Status = Mst_Course.CourseStatus.Published,
                FlagActive = true,
                SalePrice = 100000
            };

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            var payOrder = new Pay_Order
            {
                OrderId = 1,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                TotalAmount = 100000,
                CourseTitleSnapshot = "Paid Course",
                UnitPrice = 100000,
                Quantity = 1,
                LineTotal = 100000,
                CreateBy = ValidUserId,
                CreateDTime = DateTime.UtcNow,
                FlagActive = true
            };

            var payOSResponse = new ApiResponse<PayOSPaymentResponse>
            {
                IsSuccess = true,
                Data = new PayOSPaymentResponse
                {
                    Code = "00",
                    Message = "Success",
                    Data = new PayOSPaymentData
                    {
                        PaymentId = "payment-123",
                        CheckoutUrl = "https://payos.vn/checkout",
                        QrCode = "qr-code-image",
                        Currency = "VND",
                        AccountNumber = "1234567890",
                        Bin = "970415"
                    }
                }
            };

            var payOrderResponse = new PayOrderResponse
            {
                OrderId = 1,
                OrderCode = "payment-123",
                CourseId = ValidCourseId,
                TotalAmount = 100000,
                Status = "Pending",
                CheckoutUrl = "https://payos.vn/checkout",
                QrCodeImage = "qr-code-image",
                Currency = "VND",
                AccountNumber = "1234567890",
                Bin = "970415",
                CourseTitleSnapshot = "Paid Course"
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            courseRepo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.AddAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Pay_Order order, CancellationToken _) =>
                {
                    order.OrderId = 1;
                    return order;
                });
            orderRepo.Setup(r => r.UpdateAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(payOrder);
            transactionRepo.Setup(r => r.AddAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Pay_Transaction t, CancellationToken _) => t);
            orderRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            payOSService.Setup(p => p.CreatePaymentAsync(It.IsAny<PayOSPaymentRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(payOSResponse);
            mapper.Setup(m => m.Map<PayOrderResponse>(It.IsAny<Pay_Order>())).Returns(payOrderResponse);
            emailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
            result.Data!.OrderCode.Should().Be("payment-123");
            result.Data.CheckoutUrl.Should().Be("https://payos.vn/checkout");
            orderRepo.Verify(r => r.AddAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>()), Times.Once);
            payOSService.Verify(p => p.CreatePaymentAsync(It.IsAny<PayOSPaymentRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - User not logged in → error(500)")]
        public async Task CreatePayOrder_UTCID03_UserNotLoggedIn()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var orderRepo = mocks.OrderRepo;

            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Email not provided → error(500)")]
        public async Task CreatePayOrder_UTCID04_EmailNotProvided()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var orderRepo = mocks.OrderRepo;

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns((string?)null);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("email");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Email not confirmed → error(500)")]
        public async Task CreatePayOrder_UTCID05_EmailNotConfirmed()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var orderRepo = mocks.OrderRepo;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = false
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("xác thực email");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal - Already enrolled → error(500)")]
        public async Task CreatePayOrder_UTCID06_AlreadyEnrolled()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var orderRepo = mocks.OrderRepo;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("đã đăng kí");
        }

        [Fact(DisplayName = "UTCID07 - Abnormal - Already has order → error(500)")]
        public async Task CreatePayOrder_UTCID07_AlreadyHasOrder()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var orderRepo = mocks.OrderRepo;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("đã tạo đơn hàng");
        }

        [Fact(DisplayName = "UTCID08 - Abnormal - Course not found → error(500)")]
        public async Task CreatePayOrder_UTCID08_CourseNotFound()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var orderRepo = mocks.OrderRepo;
            var courseRepo = mocks.CourseRepo;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            courseRepo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = NonExistentCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("không tồn tại");
        }

        [Fact(DisplayName = "UTCID09 - Abnormal - Course not published → error(500)")]
        public async Task CreatePayOrder_UTCID09_CourseNotPublished()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var orderRepo = mocks.OrderRepo;
            var courseRepo = mocks.CourseRepo;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Draft Course",
                Status = Mst_Course.CourseStatus.Draft,
                FlagActive = true,
                SalePrice = 100000
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            courseRepo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("không được mua");
        }

        [Fact(DisplayName = "UTCID10 - Boundary - CourseId = 0 → course not found")]
        public async Task CreatePayOrder_UTCID10_ZeroCourseId()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var orderRepo = mocks.OrderRepo;
            var courseRepo = mocks.CourseRepo;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            courseRepo.Setup(r => r.GetByIdAsync(0, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = 0 };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID11 - Exception - Database failure → error(500)")]
        public async Task CreatePayOrder_UTCID11_DatabaseFailure()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var orderRepo = mocks.OrderRepo;

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
        }

        [Fact(DisplayName = "UTCID12 - Exception - PayOS service failure → error(500)")]
        public async Task CreatePayOrder_UTCID12_PayOSFailure()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var orderRepo = mocks.OrderRepo;
            var courseRepo = mocks.CourseRepo;
            var payOSService = mocks.PayOSService;

            var user = new ApplicationUser
            {
                Id = ValidUserId,
                Email = ValidEmail,
                EmailConfirmed = true
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Paid Course",
                Status = Mst_Course.CourseStatus.Published,
                FlagActive = true,
                SalePrice = 100000
            };

            currentUser.Setup(c => c.GetUserId()).Returns(ValidUserId);
            currentUser.Setup(c => c.GetEmail()).Returns(ValidEmail);
            userMgr.Setup(u => u.FindByIdAsync(ValidUserId)).ReturnsAsync(user);
            courseRepo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            enrollmentRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.AnyAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            orderRepo.Setup(r => r.AddAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Pay_Order order, CancellationToken _) =>
                {
                    order.OrderId = 1;
                    return order;
                });
            payOSService.Setup(p => p.CreatePaymentAsync(It.IsAny<PayOSPaymentRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ApiResponse<PayOSPaymentResponse>
                {
                    IsSuccess = false,
                    Message = "PayOS service unavailable"
                });
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var request = new CreatePayOrderRequest { CourseId = ValidCourseId };

            // ACT
            var result = await svc.CreatePayOrderAsync(request, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("PayOS");
        }
    }
}

