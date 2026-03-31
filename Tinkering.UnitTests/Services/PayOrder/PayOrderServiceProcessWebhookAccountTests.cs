using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Net.payOS.Types;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Constants;
using Tinkering.Domain.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;
using Vid_VideoPermission = Tinkering.Domain.Models.Vid_VideoPermission;

namespace Tinkering.UnitTests.Services.PayOrder
{
    /// <summary>
    /// UT-ProcessWebhook: Matrix-based tests for PayOrderService.ProcessWebhookAsync.
    /// </summary>
    public class PayOrderServiceProcessWebhookAccountTests
    {
        private const long ValidOrderId = 100L;
        private const string ValidOrderCode = "123456";
        private const string ValidUserId = "user-1";
        private const long ValidCourseId = 200L;
        private const string ValidSignature = "valid-signature";

        private static PayOSWebhookRequest CreateSuccessWebhookRequest()
        {
            return new PayOSWebhookRequest
            {
                code = "00",
                desc = "Success",
                success = true,
                data = new PayOSWebhookData
                {
                    orderCode = 123456,
                    amount = 100000,
                    description = "Test Course",
                    code = "00",
                    desc = "Success"
                },
                signature = ValidSignature
            };
        }

        private static WebhookType CreateWebhookType(PayOSWebhookRequest request)
        {
            WebhookData webhookData;
            if (request.data != null)
            {
                webhookData = new WebhookData(
                    request.data?.orderCode ?? 0,
                    (int?)(request.data?.amount) ?? 0,
                    request.data.description ?? string.Empty,
                    request.data.accountNumber ?? string.Empty,
                    request.data.reference ?? string.Empty,
                    request.data.transactionDateTime ?? string.Empty,
                    request.data.currency ?? string.Empty,
                    request.data.paymentLinkId ?? string.Empty,
                    request.data.code ?? string.Empty,
                    request.data.desc ?? string.Empty,
                    request.data.counterAccountBankId ?? string.Empty,
                    request.data.counterAccountName ?? string.Empty,
                    request.data.counterAccountNumber ?? string.Empty,
                    request.data.virtualAccountNumber ?? string.Empty,
                    request.data.virtualAccountName ?? string.Empty,
                    request.signature ?? string.Empty);
            }
            else
            {
                webhookData = new WebhookData(
                    0,
                    0,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    request.signature ?? string.Empty);
            }

            return new WebhookType(
                request.code ?? "00",
                request.desc ?? "Success",
                request.success,
                webhookData,
                request.signature ?? string.Empty);
        }

        private static PayOSWebhookRequest CreateFailedWebhookRequest()
        {
            return new PayOSWebhookRequest
            {
                code = "01",
                desc = "Failed",
                success = false,
                data = new PayOSWebhookData
                {
                    orderCode = 123456,
                    amount = 100000,
                    description = "Test Course",
                    code = "01",
                    desc = "Failed"
                },
                signature = ValidSignature
            };
        }

        [Fact(DisplayName = "UTCID01 - Normal - Success webhook → enroll user and update order")]
        public async Task ProcessWebhook_UTCID01_SuccessWebhook()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var transactionRepo = mocks.TransactionRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var courseRepo = mocks.CourseRepo;
            var payOSService = mocks.PayOSService;
            var mapper = mocks.Mapper;
            var videoService = mocks.VideoService;
            var elasticService = mocks.ElasticService;
            var emailService = mocks.EmailService;
            var notificationService = mocks.NotificationService;
            var courseModuleRepo = mocks.CourseModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;

            var order = new Pay_Order
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                TotalAmount = 100000,
                Status = "Pending",
                CourseTitleSnapshot = "Test Course"
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course"
            };

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);
            var orderResponse = new PayOrderResponse
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                CourseId = ValidCourseId,
                TotalAmount = 100000,
                Status = "Paid"
            };

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order> { order });
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            transactionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Transaction, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Transaction>());
            orderRepo.Setup(r => r.UpdateAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(order);
            transactionRepo.Setup(r => r.AddAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Pay_Transaction t, CancellationToken _) => t);
            enrollmentRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CourseEnrollment>());
            enrollmentRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CourseEnrollment>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_CourseEnrollment e, CancellationToken _) => e);
            videoService.Setup(v => v.GrantVideoPermissionAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Vid_VideoPermission.VideoPermissionType>(), It.IsAny<DateTime?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            orderRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            mapper.Setup(m => m.Map<PayOrderResponse>(order)).Returns(orderResponse);
            courseRepo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            emailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            elasticService.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            notificationService.Setup(n => n.SendPaymentSuccessNotificationAsync(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(Task.CompletedTask);
            courseModuleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_CourseModule>());
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Lesson>());
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(new List<Cor_LessonPart>()).AsQueryable());

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().BeTrue();
            orderRepo.Verify(r => r.UpdateAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>()), Times.Once);
            enrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Stu_CourseEnrollment>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID02 - Normal - Failed webhook → update order to Failed")]
        public async Task ProcessWebhook_UTCID02_FailedWebhook()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var transactionRepo = mocks.TransactionRepo;
            var payOSService = mocks.PayOSService;

            var order = new Pay_Order
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                TotalAmount = 100000,
                Status = "Pending"
            };

            var webhookRequest = CreateFailedWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order> { order });
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            transactionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Transaction, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Transaction>());
            orderRepo.Setup(r => r.UpdateAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(order);
            transactionRepo.Setup(r => r.AddAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Pay_Transaction t, CancellationToken _) => t);
            orderRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().BeTrue();
            orderRepo.Verify(r => r.UpdateAsync(It.Is<Pay_Order>(o => o.Status == "Failed"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact(DisplayName = "UTCID03 - Abnormal - Invalid webhook data → error(200)")]
        public async Task ProcessWebhook_UTCID03_InvalidWebhookData()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;

            var webhookRequest = new PayOSWebhookRequest
            {
                code = "00",
                desc = "Success",
                success = true,
                data = null,
                signature = ValidSignature
            };

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("không hợp lệ");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal - Invalid signature → error(200)")]
        public async Task ProcessWebhook_UTCID04_InvalidSignature()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var payOSService = mocks.PayOSService;

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = false, Data = false });

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, "invalid-signature", CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("Signature");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal - Order not found → error(200)")]
        public async Task ProcessWebhook_UTCID05_OrderNotFound()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var payOSService = mocks.PayOSService;

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order>());

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("Không tìm thấy đơn hàng với OrderCode 123456");
        }

        [Fact(DisplayName = "UTCID06 - Normal - Success webhook with existing transaction → update transaction")]
        public async Task ProcessWebhook_UTCID06_SuccessWithExistingTransaction()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var transactionRepo = mocks.TransactionRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var courseRepo = mocks.CourseRepo;
            var payOSService = mocks.PayOSService;
            var mapper = mocks.Mapper;
            var videoService = mocks.VideoService;
            var elasticService = mocks.ElasticService;
            var emailService = mocks.EmailService;
            var notificationService = mocks.NotificationService;
            var courseModuleRepo = mocks.CourseModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;

            var order = new Pay_Order
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                TotalAmount = 100000,
                Status = "Pending",
                CourseTitleSnapshot = "Test Course"
            };

            var transaction = new Pay_Transaction
            {
                TransactionId = 1,
                OrderId = ValidOrderId,
                Provider = "PayOS",
                ProviderTransactionCode = ValidOrderCode,
                Amount = 100000,
                Status = Constants.TransactionStatus.Pending
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course"
            };

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);
            var orderResponse = new PayOrderResponse
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                CourseId = ValidCourseId,
                TotalAmount = 100000,
                Status = "Paid"
            };

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order> { order });
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            transactionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Transaction, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Transaction> { transaction });
            orderRepo.Setup(r => r.UpdateAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(order);
            transactionRepo.Setup(r => r.UpdateAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>())).ReturnsAsync(transaction);
            enrollmentRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CourseEnrollment>());
            enrollmentRepo.Setup(r => r.AddAsync(It.IsAny<Stu_CourseEnrollment>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Stu_CourseEnrollment e, CancellationToken _) => e);
            videoService.Setup(v => v.GrantVideoPermissionAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Vid_VideoPermission.VideoPermissionType>(), It.IsAny<DateTime?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            orderRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            mapper.Setup(m => m.Map<PayOrderResponse>(order)).Returns(orderResponse);
            courseRepo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            emailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            elasticService.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            notificationService.Setup(n => n.SendPaymentSuccessNotificationAsync(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(Task.CompletedTask);
            courseModuleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_CourseModule>());
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Lesson>());
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(new List<Cor_LessonPart>()).AsQueryable());

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            transactionRepo.Verify(r => r.UpdateAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
            transactionRepo.Verify(r => r.AddAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID07 - Normal - Success webhook with existing enrollment → skip enrollment")]
        public async Task ProcessWebhook_UTCID07_SuccessWithExistingEnrollment()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var transactionRepo = mocks.TransactionRepo;
            var enrollmentRepo = mocks.EnrollmentRepo;
            var courseRepo = mocks.CourseRepo;
            var payOSService = mocks.PayOSService;
            var mapper = mocks.Mapper;
            var videoService = mocks.VideoService;
            var elasticService = mocks.ElasticService;
            var emailService = mocks.EmailService;
            var notificationService = mocks.NotificationService;
            var courseModuleRepo = mocks.CourseModuleRepo;
            var lessonRepo = mocks.LessonRepo;
            var lessonPartRepo = mocks.LessonPartRepo;

            var order = new Pay_Order
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                TotalAmount = 100000,
                Status = "Pending",
                CourseTitleSnapshot = "Test Course"
            };

            var existingEnrollment = new Stu_CourseEnrollment
            {
                EnrollmentId = 1,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                FlagActive = true
            };

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CourseTitle = "Test Course"
            };

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);
            var orderResponse = new PayOrderResponse
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                CourseId = ValidCourseId,
                TotalAmount = 100000,
                Status = "Paid"
            };

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order> { order });
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            transactionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Transaction, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Transaction>());
            orderRepo.Setup(r => r.UpdateAsync(It.IsAny<Pay_Order>(), It.IsAny<CancellationToken>())).ReturnsAsync(order);
            transactionRepo.Setup(r => r.AddAsync(It.IsAny<Pay_Transaction>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Pay_Transaction t, CancellationToken _) => t);
            enrollmentRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Stu_CourseEnrollment, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Stu_CourseEnrollment> { existingEnrollment });
            videoService.Setup(v => v.GrantVideoPermissionAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Vid_VideoPermission.VideoPermissionType>(), It.IsAny<DateTime?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            orderRepo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            mapper.Setup(m => m.Map<PayOrderResponse>(order)).Returns(orderResponse);
            courseRepo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            emailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            elasticService.Setup(e => e.RecordUserBehaviorAsync(It.IsAny<UserBehaviorEventDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            notificationService.Setup(n => n.SendPaymentSuccessNotificationAsync(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(Task.CompletedTask);
            courseModuleRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_CourseModule, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_CourseModule>());
            lessonRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Mst_Lesson, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(new List<Mst_Lesson>());
            lessonPartRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_LessonPart>(new List<Cor_LessonPart>()).AsQueryable());

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            enrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Stu_CourseEnrollment>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact(DisplayName = "UTCID08 - Boundary - Empty orderCode → order not found")]
        public async Task ProcessWebhook_UTCID08_EmptyOrderCode()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var payOSService = mocks.PayOSService;
            var orderRepo = mocks.OrderRepo;

            var webhookRequest = new PayOSWebhookRequest
            {
                code = "00",
                desc = "Success",
                success = true,
                data = new PayOSWebhookData
                {
                    orderCode = 0,
                    amount = 100000,
                    description = "Test Course",
                    code = "00",
                    desc = "Success"
                },
                signature = ValidSignature
            };

            var webhookType = CreateWebhookType(webhookRequest);

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order>());

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("Không tìm thấy đơn hàng với OrderCode 0");
        }

        [Fact(DisplayName = "UTCID09 - Exception - Database failure → error(200)")]
        public async Task ProcessWebhook_UTCID09_DatabaseFailure()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var payOSService = mocks.PayOSService;
            var orderRepo = mocks.OrderRepo;

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(200);
            result.Message.Should().Contain("Lỗi");
        }

        [Fact(DisplayName = "UTCID10 - Exception - Transaction rollback on error → error(200)")]
        public async Task ProcessWebhook_UTCID10_TransactionRollback()
        {
            // ARRANGE
            var mocks = PayOrderServiceTestHelper.Create();
            var svc = mocks.Service;
            var orderRepo = mocks.OrderRepo;
            var transactionRepo = mocks.TransactionRepo;
            var payOSService = mocks.PayOSService;

            var order = new Pay_Order
            {
                OrderId = ValidOrderId,
                OrderCode = ValidOrderCode,
                UserId = ValidUserId,
                CourseID = ValidCourseId,
                TotalAmount = 100000,
                Status = "Pending"
            };

            var webhookRequest = CreateSuccessWebhookRequest();
            var webhookType = CreateWebhookType(webhookRequest);

            payOSService.Setup(p => p.ConvertToWebhookType(webhookRequest)).Returns(webhookType);
            payOSService.Setup(p => p.VerifyPaymentWebhook(webhookType))
                .Returns(new ApiResponse<bool> { IsSuccess = true, Data = true });
            orderRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Order, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Pay_Order> { order });
            orderRepo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            transactionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Pay_Transaction, bool>>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));
            orderRepo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            // ACT
            var result = await svc.ProcessWebhookAsync(webhookRequest, ValidSignature, CancellationToken.None);

            // ASSERT
            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(200);
            orderRepo.Verify(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}

