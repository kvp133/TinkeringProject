using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Tinkering.Application.Models.DTO
{
    #region Internal Models for ReportService

    /// <summary>
    /// Internal model for course author information
    /// </summary>
    internal sealed class CourseAuthorInfo
    {
        public long CourseId { get; set; }
        public long? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? AuthorId { get; set; }
    }

    /// <summary>
    /// Internal model for category author scoring
    /// </summary>
    internal sealed class CategoryAuthorScore
    {
        public long? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalCourses { get; set; }
        public double Score { get; set; }
    }

    /// <summary>
    /// Internal context for learner progress calculations
    /// </summary>
    internal sealed class LearnerProgressContext
    {
        public Dictionary<long, double> CompletionPercentages { get; } = new();
        public HashSet<long> CompletedCourseIds { get; } = new();
        public double TotalLearningSeconds { get; set; }
    }

    #endregion
    public class CourseStatisticResponse
    {
        public long CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public int TotalEnrollments { get; set; }
        public int TotalLessons { get; set; }
        public int TotalVideos { get; set; }
        public int TotalTheories { get; set; }
        public int TotalCodes { get; set; }
        public int TotalQuizzes { get; set; }
    }

    public class LearnerCourseProgressItem
    {
        public long CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public double CompletionPercentage { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class LearnerCategoryStatistic
    {
        public long CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TotalCourses { get; set; }
        public int CompletedCourses { get; set; }
    }

    public class LearnerDashboardResponse
    {
        public string UserId { get; set; } = string.Empty;
        public int TotalEnrolledCourses { get; set; }
        public int TotalCompletedCourses { get; set; }
        public int ActiveCourses { get; set; }
        public double AverageCompletionPercentage { get; set; }
        public double TotalLearningHours { get; set; }
        public List<LearnerCourseProgressItem> RecentCourses { get; set; } = new();
        public List<LearnerCourseProgressItem> TopCoursesInProgress { get; set; } = new();
        public List<LearnerCategoryStatistic> CategoryStatistics { get; set; } = new();
    }

    public class ManagerMetricCard
    {
        public double CurrentValue { get; set; }
        public double PreviousValue { get; set; }
        public double PercentageChange { get; set; }
    }

    public class ManagerDashboardSummaryResponse
    {
        public ManagerMetricCard CourseRegistrationsLast30Days { get; set; } = new();
        public ManagerMetricCard MonthlyRevenue { get; set; } = new();
        public ManagerMetricCard NewLearners { get; set; } = new();
        public ManagerMetricCard InactiveUsers { get; set; } = new();
    }

    public class RevenueTrendPoint
    {
        public DateTime Date { get; set; }
        public long TotalRevenue { get; set; }
    }

    public class RevenueTrendResponse
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<RevenueTrendPoint> Points { get; set; } = new();
        public long TotalRevenue => Points.Sum(p => p.TotalRevenue);
    }

    public class MonthlyRevenuePoint
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public long TotalRevenue { get; set; }
    }

    public class MonthlyRevenueResponse
    {
        public int Year { get; set; }
        public List<MonthlyRevenuePoint> Points { get; set; } = new();
        public long TotalRevenue => Points.Sum(p => p.TotalRevenue);
    }

    public class YearlyRevenuePoint
    {
        public int Year { get; set; }
        public long TotalRevenue { get; set; }
    }

    public class YearlyRevenueResponse
    {
        public int FromYear { get; set; }
        public int ToYear { get; set; }
        public List<YearlyRevenuePoint> Points { get; set; } = new();
        public long TotalRevenue => Points.Sum(p => p.TotalRevenue);
    }

    public class RegistrationTrendPoint
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int NewLearners { get; set; }
    }

    public class RegistrationTrendResponse
    {
        public List<RegistrationTrendPoint> Points { get; set; } = new();
    }

    public class YearlyRegistrationPoint
    {
        public int Year { get; set; }
        public int NewLearners { get; set; }
    }

    public class YearlyRegistrationTrendResponse
    {
        public int FromYear { get; set; }
        public int ToYear { get; set; }
        public List<YearlyRegistrationPoint> Points { get; set; } = new();
        public int TotalLearners => Points.Sum(p => p.NewLearners);
    }

    public class InstructorDashboardResponse
    {
        public string UserId { get; set; } = string.Empty;
        public int TotalCoursesCreated { get; set; }
        public int TotalCoursesPending { get; set; }
        public int TotalCoursesPublished { get; set; }
        public int TotalCoursesRejected { get; set; }
    }

    public class CourseEnrollmentTrendPoint
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int EnrollmentCount { get; set; }
    }

    public class CourseEnrollmentTrendResponse
    {
        public List<CourseEnrollmentTrendPoint> Points { get; set; } = new();
        public int TotalEnrollments => Points.Sum(p => p.EnrollmentCount);
    }

    public class HRDashboardResponse
    {
        public int TotalUsers { get; set; }
        public int TotalActiveUsers { get; set; }
        public int TotalInactiveUsers { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalModerators { get; set; }
    }

    public class RoleRegistrationStatistic
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int RegistrationCountInMonth { get; set; }
        public int TotalRegistrationCount { get; set; }
    }

    public class RoleRegistrationByMonthResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<RoleRegistrationStatistic> RoleStatistics { get; set; } = new();
        public int TotalRegistrationsInMonth => RoleStatistics.Sum(r => r.RegistrationCountInMonth);
        public int TotalRegistrationsAllTime => RoleStatistics.Sum(r => r.TotalRegistrationCount);
    }

    public class TopEnrolledCourseItem
    {
        public long CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public int EnrollmentCount { get; set; }
        public string CourseImageUrl { get; set; } = string.Empty;
        public string LevelName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }

    public class TopEnrolledCoursesResponse
    {
        public string UserId { get; set; } = string.Empty;
        public int TopCount { get; set; }
        public List<TopEnrolledCourseItem> Courses { get; set; } = new();
        public int TotalCourses { get; set; }
    }

    public class TopCourseMetricItem
    {
        public long CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public long TotalRevenue { get; set; }
        public int TotalEnrollments { get; set; }
    }

    public class TopCoursesReportResponse
    {
        public string Type { get; set; } = string.Empty;
        public int TopCount { get; set; }
        public List<TopCourseMetricItem> Items { get; set; } = new();
    }

    public class CategoryPieSegment
    {
        public long? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public long TotalRevenue { get; set; }
        public int TotalEnrollments { get; set; }
        public double Percentage { get; set; }
    }

    public class CategoryPieReportResponse
    {
        public string Type { get; set; } = string.Empty;
        public List<CategoryPieSegment> Items { get; set; } = new();
        public double TotalValue { get; set; }
    }

    public class CategoryTopAuthorItem
    {
        public long? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public int TotalEnrollments { get; set; }
        public int TotalCourses { get; set; }
        public double AverageRating { get; set; }
    }

    public class InstructorRevenueItem
    {
        public string OrderNo { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public string LearnerName { get; set; } = string.Empty;
        public long SalePrice { get; set; }
        public long PlatformFee { get; set; }
        public long InstructorFee { get; set; }
        public string StatusOrder { get; set; } = string.Empty;
    }

    public class InstructorRevenueStatisticsResponse
    {
        public string UserId { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<InstructorRevenueItem> RevenueItems { get; set; } = new();
        // Totals from current page only
        public long TotalSalePrice => RevenueItems.Sum(r => r.SalePrice);
        public long TotalPlatformFee => RevenueItems.Sum(r => r.PlatformFee);
        public long TotalInstructorFee => RevenueItems.Sum(r => r.InstructorFee);
        public int TotalOrders => RevenueItems.Count;
        // Totals from all orders (across all pages)
        public long AllTotalSalePrice { get; set; }
        public long AllTotalPlatformFee { get; set; }
        public long AllTotalInstructorFee { get; set; }
        // Pagination info
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}