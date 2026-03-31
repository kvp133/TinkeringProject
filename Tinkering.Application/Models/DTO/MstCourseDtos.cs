using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Tinkering.Domain.Models.Common;
using Tinkering.Domain.Models;
using System.ComponentModel.DataAnnotations;
namespace Tinkering.Application.Models.DTO
{
    public class CreateMstCourseRequest
    {
        public string CourseTitle { get; set; } = string.Empty;
        public int StockPrice { get; set; }
        public int SalePrice { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }
        public long CategoryID { get; set; }
        public long LevelID { get; set; }
        public string LayoutType { get; set; } = string.Empty;
        public string SkillJson { get; set; } = string.Empty;
        public string Hook { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public long ImageFileId { get; set; }
        public List<CreateMstCourseModuleRequest> CourseModules { get; set; } = new List<CreateMstCourseModuleRequest>();
        public List<CreateMstLessonRequest> Lessons { get; set; } = new List<CreateMstLessonRequest>();
        public List<CreateCorLessonPartVideoRequest> LessonPartVideos { get; set; } = new List<CreateCorLessonPartVideoRequest>();
        public List<CreateCorLessonPartTheoryRequest> LessonPartTheories { get; set; } = new List<CreateCorLessonPartTheoryRequest>();
        public List<CreateCorLessonPartCodeRequest> LessonPartCodes { get; set; } = new List<CreateCorLessonPartCodeRequest>();
        public List<CreateCorLessonPartCodeTestCaseRequest> LessonPartCodeTestCases { get; set; } = new List<CreateCorLessonPartCodeTestCaseRequest>();
        public List<CreateCorLessonPartQuizRequest> LessonPartQuizzes { get; set; } = new List<CreateCorLessonPartQuizRequest>();
        public List<CreateCorLessonPartQuizOptionRequest> LessonPartQuizOptions { get; set; } = new List<CreateCorLessonPartQuizOptionRequest>();
    }

    /// <summary>
    /// Request model for creating a complete course with file uploads
    /// </summary>
    
    public class CreateMstCourseModuleRequest
    {
        public int OrderIdx { get; set; } // Sort by orderIdx
        public string CourseModuleTitle { get; set; } = string.Empty; // Title
        public string TempModuleId { get; set; } = string.Empty; // Temporary ID for frontend reference
    }
    public class CreateMstLessonRequest
    {
        public int OrderIdx { get; set; } // Sort by index
        public string TempModuleId { get; set; } = string.Empty; // Reference to temp module ID
        public string Description { get; set; } = string.Empty; // Description
        public string LayoutType { get; set; } = string.Empty; // Layout Type
        public string LessonTitle { get; set; } = string.Empty; // Title
        public string TempLessonId { get; set; } = string.Empty; // Temporary ID for frontend reference
    }

    public class CreateCorLessonPartRequest
    {
        public long LessonId { get; set; }

        public LessonPartType Type { get; set; }

        /// <summary>
        /// Duration in seconds for this lesson part (if applicable)
        /// </summary>
        public int? DurationSeconds { get; set; }

        public LessonPartStatus Status { get; set; } = LessonPartStatus.Pending;
    }
    public class CreateCorLessonPartVideoRequest
    {
        public long VideoId { get; set; }
        public string TempLessonId { get; set; } = string.Empty; // Reference to temp lesson ID
        public bool AllowSeek { get; set; } = true;
        public bool RequireCompleteWatch { get; set; } = false;
    }   
    public class CreateCorLessonPartTheoryRequest
    {
        public long FileId { get; set; }
        public string TempLessonId { get; set; } = string.Empty; // Reference to temp lesson ID
        public string Title { get; set; } = string.Empty;
    }
    public class CreateCorLessonPartCodeRequest
    {
        public string TempLessonId { get; set; } = string.Empty; // Reference to temp lesson ID
        public string Description { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = string.Empty; // e.g., c, cpp, java, python
        public string StarterCode { get; set; } = string.Empty;
        public string SolutionTemplate { get; set; } = string.Empty;
        public int TimeLimitMs { get; set; } = 2000;
        public int MemoryLimitMb { get; set; } = 256;
        public string TempCodeId { get; set; } = string.Empty; // Temporary ID for frontend reference
    }
    public class CreateCorLessonPartCodeTestCaseRequest
    {
        public string TempCodeId { get; set; } = string.Empty; // Reference to temp code ID
        public string LanguageCode { get; set; } = string.Empty; // e.g., c, cpp, java, python
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public bool IsSample { get; set; }
        public int OrderIdx { get; set; }
    }
    public class CreateCorLessonPartQuizRequest
    {
        public string TempLessonId { get; set; } = string.Empty; // Reference to temp lesson ID
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool AllowMultiple { get; set; }
        public string TempQuizId { get; set; } = string.Empty; // Temporary ID for frontend reference
    }
    public class CreateCorLessonPartQuizOptionRequest
    {
        public string TempQuizId { get; set; } = string.Empty; // Reference to temp quiz ID
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIdx { get; set; }
    }
    public enum LessonPartStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
    public enum LessonPartType
    {
        Quiz = 0,
        Theory = 1,
        Code = 2,
        Video = 3
    }

    // ========== NEW DTOs FOR 3 SEPARATE APIs ==========

    /// <summary>
    /// Request model for saving basic course information (API 1)
    /// </summary>
    public class SaveCourseInfoRequest
    {
        public long? CourseId { get; set; } // Null for create, existing ID for update
        public string CourseTitle { get; set; } = string.Empty;
   
        public int StockPrice { get; set; }

        public int SalePrice { get; set; }
        public string Summary { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }
        [Required(ErrorMessage = "Category ID không được để trống")]
        public long CategoryID { get; set; }
        [Required(ErrorMessage = "Level ID không được để trống")]
        public long LevelID { get; set; }
        public string LayoutType { get; set; } = string.Empty;
        public string SkillJson { get; set; } = string.Empty;
        public string Hook { get; set; } = string.Empty;
        [Required(ErrorMessage = "Slug không được để trống")]
        public string Slug { get; set; } = string.Empty;
        public long ImageFileId { get; set; }
        public string? ImageUrl { get; set; }
    }

    /// <summary>
    /// Request model for saving course modules and lessons (API 2)
    /// </summary>
    public class SaveCourseModulesLessonsRequest
    {
        public long CourseId { get; set; }
        public List<SaveCourseModuleRequest> CourseModules { get; set; } = new List<SaveCourseModuleRequest>();
        public List<SaveLessonRequest> Lessons { get; set; } = new List<SaveLessonRequest>();
    }

    public class SaveCourseModuleRequest
    {
        public long? CourseModuleId { get; set; } // Null for create, existing ID for update
        public int OrderIdx { get; set; }
        public string CourseModuleTitle { get; set; } = string.Empty;
        public string TempModuleId { get; set; } = string.Empty; // For frontend reference
    }

    public class SaveLessonRequest
    {
        public long? LessonId { get; set; } // Null for create, existing ID for update
        public int OrderIdx { get; set; }
        public string TempModuleId { get; set; } = string.Empty; // Reference to temp module ID
        public string Description { get; set; } = string.Empty;
        public string LayoutType { get; set; } = string.Empty;
        public string LessonTitle { get; set; } = string.Empty;
        public string TempLessonId { get; set; } = string.Empty; // For frontend reference
    }

    /// <summary>
    /// Request model for saving lesson parts (API 3)
    /// </summary>
    public class SaveLessonPartsRequest
    {
        public long CourseId { get; set; }
        public List<SaveLessonPartVideoRequest> LessonPartVideos { get; set; } = new List<SaveLessonPartVideoRequest>();
        public List<SaveLessonPartTheoryRequest> LessonPartTheories { get; set; } = new List<SaveLessonPartTheoryRequest>();
        
        // LessonPartCodeGroups - Each group represents one LessonPart with Type=Code
        // Each group contains multiple codes (Cor_LessonPartCode) and test cases (Cor_LessonPartCodeTestCase)
        public List<LessonPartCodeGroupRequest> LessonPartCodeGroups { get; set; } = new List<LessonPartCodeGroupRequest>();
        
        // LessonPartQuizGroups - Each group represents one LessonPart with Type=Quiz
        // Each group contains multiple questions (Cor_LessonPartQuiz)
        public List<LessonPartQuizGroupRequest> LessonPartQuizGroups { get; set; } = new List<LessonPartQuizGroupRequest>();
    }

    public class SaveLessonPartVideoRequest
    {
        public long? LessonPartVideoId { get; set; } // Null for create, existing ID for update
        public long VideoId { get; set; }
        public long LessonId { get; set; } // Use real lesson id
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool AllowSeek { get; set; } = true;
        public bool RequireCompleteWatch { get; set; } = false;
    }

    public class SaveLessonPartTheoryRequest
    {
        public long? LessonPartTheoryId { get; set; } // Null for create, existing ID for update
        public long FileId { get; set; }
        public long LessonId { get; set; } // Use real lesson id
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class SaveLessonPartCodeTestCaseRequest
    {
        public long? LessonPartCodeTestCaseId { get; set; } // Null for create, existing ID for update
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public bool IsSample { get; set; }
        public int OrderIdx { get; set; }
    }

    /// <summary>
    /// Represents a Code LessonPart group - one LessonPart (Type=Code) containing multiple codes and test cases
    /// 1 Lesson can have multiple LessonPartCodeGroups
    /// 1 LessonPartCodeGroup represents 1 LessonPart with Type=Code
    /// </summary>
    public class LessonPartCodeGroupRequest
    {
        public long? LessonPartId { get; set; } // Null for create, existing ID for update
        public long LessonId { get; set; } // Use real lesson id
        public int OrderIdx { get; set; } // Order of this LessonPart within the Lesson
        public string Title { get; set; } = string.Empty; // Title of the LessonPart
        public string TempLessonPartId { get; set; } = string.Empty; // Temporary ID for frontend reference
        
        // List of codes (Cor_LessonPartCode) for this LessonPart - different languages
        public List<LessonPartCodeItemRequest> Codes { get; set; } = new List<LessonPartCodeItemRequest>();
        
        // List of test cases (Cor_LessonPartCodeTestCase) for this LessonPart
        public List<SaveLessonPartCodeTestCaseRequest> TestCases { get; set; } = new List<SaveLessonPartCodeTestCaseRequest>();
    }
    
    /// <summary>
    /// Represents a single code item within a LessonPartCodeGroup
    /// </summary>
    public class LessonPartCodeItemRequest
    {
        public long? LessonPartCodeId { get; set; } // Null for create, existing ID for update
        public string Description { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = string.Empty; // e.g., c, cpp, java, python
        public string StarterCode { get; set; } = string.Empty;
        public string SolutionTemplate { get; set; } = string.Empty;
        public int TimeLimitMs { get; set; } = 2000;
        public int MemoryLimitMb { get; set; } = 256;
        public string TempCodeId { get; set; } = string.Empty; // Temporary ID for frontend reference
    }

    /// <summary>
    /// Represents a Quiz LessonPart group - one LessonPart (Type=Quiz) containing multiple questions
    /// 1 Lesson can have multiple LessonPartQuizGroups
    /// 1 LessonPartQuizGroup represents 1 LessonPart with Type=Quiz
    /// </summary>
    public class LessonPartQuizGroupRequest
    {
        public long? LessonPartId { get; set; } // Null for create, existing ID for update
        public long LessonId { get; set; } // Use real lesson id
        public int OrderIdx { get; set; } // Order of this LessonPart within the Lesson
        public string Title { get; set; } = string.Empty; // Title of the LessonPart
        public string TempLessonPartId { get; set; } = string.Empty; // Temporary ID for frontend reference
        
        // List of questions (Cor_LessonPartQuiz) for this LessonPart
        public List<LessonPartQuizQuestionRequest> Questions { get; set; } = new List<LessonPartQuizQuestionRequest>();
    }
    
    /// <summary>
    /// Represents a single quiz question within a LessonPartQuizGroup
    /// </summary>
    public class LessonPartQuizQuestionRequest
    {
        public long? LessonPartQuizId { get; set; } // Null for create, existing ID for update
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool AllowMultiple { get; set; }
        public int OrderIdx { get; set; }
        public string TempQuizId { get; set; } = string.Empty; // Temporary ID for frontend reference (used by Options)
        
        // List of options for this question
        public List<SaveLessonPartQuizOptionRequest> Options { get; set; } = new List<SaveLessonPartQuizOptionRequest>();
    }

    public class SaveLessonPartQuizOptionRequest
    {
        public long? LessonPartQuizOptionId { get; set; } // Null for create, existing ID for update
        public string TempQuizId { get; set; } = string.Empty; // Reference to temp quiz ID
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIdx { get; set; }
    }

    // ========== RESPONSE DTOs ==========

    /// <summary>
    /// Response model for course information
    /// </summary>
    public class CourseInfoResponse
    {
        public long CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public int StockPrice { get; set; }
        public int SalePrice { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }
        public long CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public long LevelID { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public string LayoutType { get; set; } = string.Empty;
        public string SkillJson { get; set; } = string.Empty;
        public string Hook { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public CourseStatusDto Status { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = string.Empty;
        public string? Remark { get; set; }
        public DateTime? PendingDTime { get; set; }
        public string? PendingBy { get; set; }
        public DateTime? PublishDTime { get; set; }
        public string? PublishBy { get; set; }
        public DateTime? UnpublishDTime { get; set; }
        public string? UnpublishBy { get; set; }
        public DateTime? ApproveDTime { get; set; }
        public string? ApproveBy { get; set; }
        public DateTime? RejectDTime { get; set; }
        public int EnrollmentCount { get; set; }
        public double AverageRating { get; set; }
    }

    /// <summary>
    /// Response model for course information with enrollment status
    /// </summary>
    public class CourseInfoWithEnrollmentResponse : CourseInfoResponse
    {
        public bool IsEnrolled { get; set; }
        public string CreateByName { get; set; } = string.Empty;
        public string PendingByName { get; set; } = string.Empty;
        public string PublishByName { get; set; } = string.Empty;
        public string UnpublishByName { get; set; } = string.Empty;
        public string ApproveByName { get; set; } = string.Empty;
        public string RejectByName { get; set; } = string.Empty;
        public int TotalRatings { get; set; }
        public string AvatarUrl { set; get; } = string.Empty;
    }

    /// <summary>
    /// Response model for course information with enrollment progress (completion percentage)
    /// </summary>
    public class CourseInfoWithProgressResponse : CourseInfoResponse
    {
        public DateTime EnrollmentDate { get; set; }
        public double CompletionPercentage { get; set; }
    }

    /// <summary>
    /// Request model for getting paginated courses with filters
    /// </summary>
    public class GetCoursesRequest : PagedRequest
    {
        public long? CategoryID { get; set; }
        public long? LevelID { get; set; }
        public bool? IsEnrolled { get; set; } // null = all, true = enrolled, false = not enrolled
        public LearnerCourseProgressFilter? ProgressFilter { get; set; }
        public bool? FlagActive { get; set; }
    }

    public enum CourseStatusDto
    {
        Draft = 0,
        Pending = 1,
        Published = 2,
        Approved = 3,
        Unpublished = 4
    }

    public enum LearnerCourseProgressFilter
    {
        All = 0,
        Studying = 1,
        Completed = 2
    }

    /// <summary>
    /// Request model for publishing course with price
    /// </summary>
    public class PublishCourseRequest
    {
        [Required(ErrorMessage = "Giá gốc không được để trống")]
        public int StockPrice { get; set; }

        [Required(ErrorMessage = "Giá bán không được để trống")]
        public int SalePrice { get; set; }
    }

    /// <summary>
    /// Request model for saving course references (attached files/documents)
    /// </summary>
    public class SaveCourseReferencesRequest
    {
        [Required(ErrorMessage = "Course ID không được để trống")]
        public long CourseId { get; set; }

        /// <summary>
        /// Danh sách tài liệu đính kèm
        /// </summary>
        [Required(ErrorMessage = "Danh sách file không được để trống")]
        public List<CourseReferenceItem> References { get; set; } = new List<CourseReferenceItem>();
    }

    public class CourseReferenceItem
    {
        [Required(ErrorMessage = "File ID không được để trống")]
        public long FileId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [MaxLength(500, ErrorMessage = "Tiêu đề không được vượt quá 500 ký tự")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        public string? Description { get; set; }

        public int OrderIdx { get; set; } = 0;
    }

    /// <summary>
    /// Response model for course reference file
    /// </summary>
    public class CourseReferenceResponse
    {
        public long ReferenceId { get; set; }
        public long CourseId { get; set; }
        public long FileId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int OrderIdx { get; set; }
        
        // File information
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public string? Url { get; set; }
        public DateTime CreateDTime { get; set; }
    }

    /// <summary>
    /// Response model for get course references
    /// </summary>
    public class GetCourseReferencesResponse
    {
        public long CourseId { get; set; }
        public List<CourseReferenceResponse> References { get; set; } = new List<CourseReferenceResponse>();
    }

    /// <summary>
    /// Response for SaveLessonPartsAsync
    /// </summary>
    public class SaveLessonPartsResponse
    {
        public long CourseId { get; set; }
        public List<LessonPartVideoResponse> Videos { get; set; } = new List<LessonPartVideoResponse>();
        public List<LessonPartTheoryResponse> Theories { get; set; } = new List<LessonPartTheoryResponse>();
        public List<LessonPartCodeResponse> Codes { get; set; } = new List<LessonPartCodeResponse>();
        public List<LessonPartCodeTestCaseResponse> CodeTestCases { get; set; } = new List<LessonPartCodeTestCaseResponse>();
        public List<LessonPartQuizResponse> Quizzes { get; set; } = new List<LessonPartQuizResponse>();
        public List<LessonPartQuizOptionResponse> QuizOptions { get; set; } = new List<LessonPartQuizOptionResponse>();
    }

    public class LessonPartVideoResponse
    {
        public long LessonPartVideoId { get; set; } // Primary key
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long VideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int OrderIdx { get; set; }
        public bool AllowSeek { get; set; }
        public bool RequireCompleteWatch { get; set; }
    }

    public class LessonPartTheoryResponse
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long LessonPartTheoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public long FileId { get; set; }
        public int OrderIdx { get; set; }
    }

    public class LessonPartCodeResponse
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long LessonPartCodeId { get; set; } // Primary key (part of composite key)
        public string LanguageCode { get; set; } = string.Empty; // Primary key (part of composite key)
        public string Description { get; set; } = string.Empty;
        public string StarterCode { get; set; } = string.Empty;
        public string SolutionTemplate { get; set; } = string.Empty;
        public int TimeLimitMs { get; set; }
        public int MemoryLimitMb { get; set; }
        public int OrderIdx { get; set; }
    }

    public class LessonPartCodeTestCaseResponse
    {
        public long LessonPartCodeTestCaseId { get; set; } // Primary key (TestCaseId)
        public long LessonPartId { get; set; }
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public bool IsSample { get; set; }
        public int OrderIdx { get; set; }
    }

    public class LessonPartQuizResponse
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long LessonPartQuizId { get; set; } // Primary key
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool AllowMultiple { get; set; }
        public int OrderIdx { get; set; }
    }

    public class LessonPartQuizOptionResponse
    {
        public long LessonPartQuizOptionId { get; set; } // Primary key (OptionId)
        public long LessonPartQuizId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIdx { get; set; }
    }

    /// <summary>
    /// Response for SaveCourseModulesLessonsAsync
    /// </summary>
    public class SaveModulesLessonsResponse
    {
        public long CourseId { get; set; }
        public List<ModuleResponseItem> Modules { get; set; } = new List<ModuleResponseItem>();
        public List<LessonResponseItem> Lessons { get; set; } = new List<LessonResponseItem>();
        public bool? IsCompleted { get; set; } // Trạng thái hoàn thành khóa học (chỉ có cho learner)
    }

    public class ModuleResponseItem
    {
        public long CourseModuleId { get; set; }
        public int OrderIdx { get; set; }
        public string CourseModuleTitle { get; set; } = string.Empty;
        public bool? IsCompleted { get; set; } // Trạng thái hoàn thành module (chỉ có cho learner)
    }

    public class LessonResponseItem
    {
        public long LessonId { get; set; }
        public long ModuleId { get; set; }
        public int OrderIdx { get; set; }
        public string LessonTitle { get; set; } = string.Empty;
        public string LayoutType { get; set; } = string.Empty;
        public bool? IsCompleted { get; set; } // Trạng thái hoàn thành lesson (chỉ có cho learner)
    }

    /// <summary>
    /// Response DTO for GetLessonPartsByLessonAsync - grouped by LessonPart
    /// </summary>
    public class GetLessonPartsResponse
    {
        public long? LessonPartId { get; set; }
        public long? CourseId { get; set; }
        public string? CourseTitle { get; set; } = string.Empty;
        public long? ModuleId { get; set; }
        public string? ModuleTitle { get; set; } = string.Empty;
        public long? LessonId { get; set; }
        public string? LessonTitle { get; set; } = string.Empty;
        public List<LessonPartVideoItemResponse> LessonPartVideos { get; set; } = new List<LessonPartVideoItemResponse>();
        public List<LessonPartTheoryItemResponse> LessonPartTheories { get; set; } = new List<LessonPartTheoryItemResponse>();
        public List<LessonPartCodeGroupResponse> LessonPartCodeGroups { get; set; } = new List<LessonPartCodeGroupResponse>();
        public List<LessonPartQuizGroupResponse> LessonPartQuizGroups { get; set; } = new List<LessonPartQuizGroupResponse>();
    }

    public class LessonPartVideoItemResponse
    {
        public long LessonPartVideoId { get; set; }
        public long VideoId { get; set; }
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool AllowSeek { get; set; }
        public bool RequireCompleteWatch { get; set; }
    }

    public class LessonPartTheoryItemResponse
    {
        public long LessonPartTheoryId { get; set; }
        public long FileId { get; set; }
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class LessonPartCodeGroupResponse
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public string TempLessonPartId { get; set; } = string.Empty;
        public List<LessonPartCodeItemResponse> Codes { get; set; } = new List<LessonPartCodeItemResponse>();
        public List<LessonPartCodeTestCaseItemResponse> TestCases { get; set; } = new List<LessonPartCodeTestCaseItemResponse>();
    }

    public class LessonPartCodeItemResponse
    {
        public long LessonPartCodeId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = string.Empty;
        public string LanguageName { get; set; } = string.Empty;
        public string StarterCode { get; set; } = string.Empty;
        public string SolutionTemplate { get; set; } = string.Empty;
        public int TimeLimitMs { get; set; }
        public int MemoryLimitMb { get; set; }
        public string TempCodeId { get; set; } = string.Empty;
    }

    public class LessonPartCodeTestCaseItemResponse
    {
        public long LessonPartCodeTestCaseId { get; set; }
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public bool IsSample { get; set; }
        public int OrderIdx { get; set; }
    }

    public class LessonPartQuizGroupResponse
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public string TempLessonPartId { get; set; } = string.Empty;
        public List<LessonPartQuizQuestionItemResponse> Questions { get; set; } = new List<LessonPartQuizQuestionItemResponse>();
    }

    public class LessonPartQuizQuestionItemResponse
    {
        public long LessonPartQuizId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public bool AllowMultiple { get; set; }
        public int OrderIdx { get; set; }
        public string TempQuizId { get; set; } = string.Empty;
        public List<LessonPartQuizOptionItemResponse> Options { get; set; } = new List<LessonPartQuizOptionItemResponse>();
    }

    public class LessonPartQuizOptionItemResponse
    {
        public long LessonPartQuizOptionId { get; set; }
        public string TempQuizId { get; set; } = string.Empty;
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIdx { get; set; }
    }

}
    


