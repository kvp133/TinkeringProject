using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.WEBAPI.Middleware;
using Tinkering.Domain.Models.Common;
using Tinkering.Domain.Models;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/mst-courses")]
    public class MstCourseController : ControllerBase
    {
        private readonly IMstCourseService _service;

        public MstCourseController(IMstCourseService service)
        {
            _service = service;
        }

        /// <summary>
        /// PHUOCKV
        /// API : Lưu thông tin khóa học cơ bản (chỉ được thực hiện khi ở trạng thái Draft)
        /// </summary>
        [HttpPost("save-course-info")]
        [RequiredPermission("MSTCOURSE_CREATE")]
        public async Task<ActionResult<ApiResponse<CourseInfoResponse>>> SaveCourseInfo([FromBody] SaveCourseInfoRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.SaveCourseInfoAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV
        /// API : Lưu module khóa học và lesson (chỉ được thực hiện khi ở trạng thái Draft)
        /// </summary>
        [HttpPost("save-modules-lessons")]
        [RequiredPermission("MSTCOURSE_CREATE")]
        public async Task<ActionResult<ApiResponse<SaveModulesLessonsResponse>>> SaveCourseModulesLessons([FromBody] SaveCourseModulesLessonsRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.SaveCourseModulesLessonsAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV
        /// API : Lưu lesson parts (chỉ được thực hiện khi ở trạng thái Draft)
        /// </summary>
        [HttpPost("save-lesson-parts")]
        [RequiredPermission("MSTCOURSE_CREATE")]
        public async Task<ActionResult<ApiResponse<SaveLessonPartsResponse>>> SaveLessonParts([FromBody] SaveLessonPartsRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.SaveLessonPartsAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV
        /// Kiểm tra tính duy nhất của slug
        /// </summary>
        [HttpGet("check-slug-unique")]
        public async Task<ActionResult<ApiResponse<bool>>> CheckSlugUnique([FromQuery] string slug, [FromQuery] long? excludeCourseId = null, CancellationToken cancellationToken = default)
        {
            var result = await _service.CheckSlugUniqueAsync(slug, excludeCourseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV - Lấy thông tin khóa học theo id
        /// </summary>
        [HttpGet("course-info/{courseId:long}")]
        [RequiredPermission("MSTCOURSE_GETBYID")]
        public async Task<ActionResult<ApiResponse<CourseInfoResponse>>> GetCourseInfo([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.GetCourseInfoAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV - Lấy thông tin khóa học theo slug
        /// </summary>
        [HttpGet("course-info-by-slug/{slug}")]
        //[RequiredPermission("MSTCOURSE_GETBYSLUG")]
        public async Task<ActionResult<ApiResponse<CourseInfoWithEnrollmentResponse>>> GetCourseInfoBySlug([FromRoute] string slug, CancellationToken cancellationToken)
        {
            var result = await _service.GetCourseInfoBySlugAsync(slug, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV - Lấy modules và lessons theo id khóa học
        /// </summary>
        [HttpGet("modules-lessons/{courseId:long}")]
        //[RequiredPermission("MSTCOURSEMODULE_GETBYID")]
        public async Task<ActionResult<ApiResponse<SaveModulesLessonsResponse>>> GetModulesLessons([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.GetModulesLessonsAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV - Lấy toàn bộ lesson parts theo lessonId
        /// </summary>
        [HttpGet("lesson/{lessonId:long}/lesson-parts")]
        [RequiredPermission("MSTCOURSELESSONPART_GETBYLESSONID")]
        public async Task<ActionResult<ApiResponse<GetLessonPartsResponse>>> GetLessonPartsByLesson([FromRoute] long lessonId, [FromQuery(Name = "languageCode")] string? languageCode, CancellationToken cancellationToken)
        {
            var result = await _service.GetLessonPartsByLessonAsync(lessonId, languageCode, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách khóa học do giáo viên hiện tại tạo (phân trang)
        /// </summary>
        [HttpGet("my")]
        [RequiredPermission("MSTCOURSE_GETMYCOURSESTEACHER")]
        public async Task<ActionResult<ApiResponse<PagedResult<CourseInfoResponse>>>> GetMyCourses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery(Name = "status")] string? status = null,
            [FromQuery] long? categoryId = null,
            [FromQuery] long? levelId = null,
            CancellationToken cancellationToken = default)
        {
            var request = new PagedRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            Mst_Course.CourseStatus? parsedStatus = null;
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (Enum.TryParse<Mst_Course.CourseStatus>(status, true, out var enumVal))
                {
                    parsedStatus = enumVal;
                }
                else if (int.TryParse(status, out var intVal) && Enum.IsDefined(typeof(Mst_Course.CourseStatus), intVal))
                {
                    parsedStatus = (Mst_Course.CourseStatus)intVal;
                }
                else
                {
                    return BadRequest(ApiResponse<PagedResult<CourseInfoResponse>>.BadRequest("Giá trị status không hợp lệ"));
                }
            }

            var result = await _service.GetMyCoursesAsync(request, parsedStatus, categoryId, levelId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách khóa học đã enrollment của học viên hiện tại
        /// Có phân trang, sắp xếp theo thời gian đăng ký gần nhất
        /// Trả về thêm phần % hoàn thành môn học
        /// </summary>
        [HttpGet("my-enrolled")]
        public async Task<ActionResult<ApiResponse<PagedResult<CourseInfoWithProgressResponse>>>> GetMyEnrolledCourses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] long? categoryId = null,
            [FromQuery] long? levelId = null,
            [FromQuery(Name = "learningStatus")] string? learningStatus = null,
            CancellationToken cancellationToken = default)
        {
            var request = new PagedRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            LearnerCourseProgressFilter? parsedLearningStatus = null;
            if (!string.IsNullOrWhiteSpace(learningStatus))
            {
                if (Enum.TryParse<LearnerCourseProgressFilter>(learningStatus, true, out var enumVal))
                {
                    parsedLearningStatus = enumVal;
                }
                else if (int.TryParse(learningStatus, out var intVal) && Enum.IsDefined(typeof(LearnerCourseProgressFilter), intVal))
                {
                    parsedLearningStatus = (LearnerCourseProgressFilter)intVal;
                }
                else
                {
                    return BadRequest(ApiResponse<PagedResult<CourseInfoWithProgressResponse>>.BadRequest("Giá trị learningStatus không hợp lệ"));
                }
            }

            var result = await _service.GetMyEnrolledCoursesAsync(request, categoryId, levelId, parsedLearningStatus, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Giáo viên submit khóa học sang Pending
        /// </summary>
        [HttpPost("course/{courseId:long}/submit")]
        [RequiredPermission("MSTCOURSE_SUBMIT")]
        public async Task<ActionResult<ApiResponse>> SubmitCourse([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.SubmitCourseAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Moderator duyệt Approved
        /// </summary>
        [HttpPost("course/{courseId:long}/approve")]
        [RequiredPermission("MSTCOURSE_APPROVE")]
        public async Task<ActionResult<ApiResponse>> ApproveCourse([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.ApproveCourseAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Manager publish
        /// </summary>
        [HttpPost("course/{courseId:long}/publish")]
        [RequiredPermission("MSTCOURSE_PUBLISH")]
        public async Task<ActionResult<ApiResponse>> PublishCourse([FromRoute] long courseId, [FromBody] PublishCourseRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.PublishCourseAsync(courseId, request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Manager unpublish
        /// </summary>
        [HttpPost("course/{courseId:long}/unpublish")]
        [RequiredPermission("MSTCOURSE_UNPUBLISH")]
        public async Task<ActionResult<ApiResponse>> UnpublishCourse([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.UnpublishCourseAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Moderator reject về Draft
        /// </summary>
        [HttpPost("course/{courseId:long}/reject")]
        [RequiredPermission("MSTCOURSE_REJECT")]
        public async Task<ActionResult<ApiResponse>> RejectCourse([FromRoute] long courseId,string remark, CancellationToken cancellationToken)
        {
            var result = await _service.RejectCourseAsync(courseId, remark, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy tất cả khóa học không phải Draft (phân trang + search)
        /// </summary>
        [HttpGet("all")]
        [RequiredPermission("MSTCOURSE_GETALLNONDRAFT")]
        public async Task<ActionResult<ApiResponse<PagedResult<CourseInfoResponse>>>> GetAllNonDraftCourses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery(Name = "status")] string? status = null,
            [FromQuery] long? categoryId = null,
            [FromQuery] long? levelId = null,
            CancellationToken cancellationToken = default)
        {
            var request = new PagedRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            Mst_Course.CourseStatus? parsedStatus = null;
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (Enum.TryParse<Mst_Course.CourseStatus>(status, true, out var enumVal))
                {
                    parsedStatus = enumVal;
                }
                else if (int.TryParse(status, out var intVal) && Enum.IsDefined(typeof(Mst_Course.CourseStatus), intVal))
                {
                    parsedStatus = (Mst_Course.CourseStatus)intVal;
                }
                else
                {
                    return BadRequest(ApiResponse<PagedResult<CourseInfoResponse>>.BadRequest("Giá trị status không hợp lệ"));
                }
            }

            var result = await _service.GetAllNonDraftCoursesAsync(request, parsedStatus, categoryId, levelId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Hàm lấy danh sách khóa học cho mọi người dùng 
        /// </summary>
        [HttpGet("public")]
        public async Task<ActionResult<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>>> GetCourses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] long? categoryID = null,
            [FromQuery] long? levelID = null,
            [FromQuery] bool? isEnrolled = null,
            [FromQuery] string? learningStatus = null,
            CancellationToken cancellationToken = default)
        {
            if (!TryBuildGetCoursesRequest(pageNumber, pageSize, searchTerm, categoryID, levelID, isEnrolled, learningStatus, out var request, out var errorResult))
            {
                return errorResult!;
            }

            var result = await _service.GetCoursesAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách khóa học đề xuất dựa trên hành vi người dùng (Learner)
        /// </summary>
        [HttpGet("recommendations")]
        [RequiredPermission("MSTCOURSE_RECOMMEND_VIEW")]
        public async Task<ActionResult<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>>> GetRecommendedCourses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] long? categoryID = null,
            [FromQuery] long? levelID = null,
            [FromQuery] bool? isEnrolled = null,
            [FromQuery] string? learningStatus = null,
            CancellationToken cancellationToken = default)
        {
            if (!TryBuildGetCoursesRequest(pageNumber, pageSize, searchTerm, categoryID, levelID, isEnrolled, learningStatus, out var request, out var errorResult))
            {
                return errorResult!;
            }

            var result = await _service.GetCoursesByBehaviorAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách khóa học hot dành cho guest
        /// Điểm hot = (Số enrollment trong 30 ngày gần nhất * 0.5) + (Trung bình rating trong 30 ngày gần nhất * 0.5)
        /// Sắp xếp theo điểm từ cao đến thấp
        /// </summary>
        [HttpGet("hot")]
        public async Task<ActionResult<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>>> GetHotCourses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] long? categoryID = null,
            [FromQuery] long? levelID = null,
            CancellationToken cancellationToken = default)
        {
            var request = new GetCoursesRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                CategoryID = categoryID,
                LevelID = levelID
            };

            var result = await _service.GetHotCoursesAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
        
        /// <summary>
        /// PHUOCKV - Xóa khóa học theo id
        /// </summary>
        [HttpDelete("course/{courseId:long}")]
        [RequiredPermission("MSTCOURSE_DELETE")]
        public async Task<ActionResult<ApiResponse>> DeleteCourse([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.DeleteCourseAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV - Lấy danh sách file đính kèm/tài liệu tham khảo của khóa học
        /// Phân quyền: Learner cần enrolled khóa học, Instructor cần là người tạo khóa học
        /// </summary>
        [HttpGet("{courseId:long}/references")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<GetCourseReferencesResponse>>> GetCourseReferences([FromRoute] long courseId, CancellationToken cancellationToken)
        {
            var result = await _service.GetCourseReferencesAsync(courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// PHUOCKV - Lưu danh sách file đính kèm/tài liệu tham khảo cho khóa học
        /// Chỉ Instructor tạo khóa học mới được thực hiện
        /// </summary>
        [HttpPost("save-course-references")]
        [RequiredPermission("MSTCOURSE_CREATE")]
        public async Task<ActionResult<ApiResponse<GetCourseReferencesResponse>>> SaveCourseReferences([FromBody] SaveCourseReferencesRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.SaveCourseReferencesAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        private bool TryBuildGetCoursesRequest(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            long? categoryID,
            long? levelID,
            bool? isEnrolled,
            string? learningStatus,
            out GetCoursesRequest request,
            out ActionResult<ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>>? errorResult)
        {
            request = new GetCoursesRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                CategoryID = categoryID,
                LevelID = levelID,
                IsEnrolled = isEnrolled
            };

            if (!string.IsNullOrWhiteSpace(learningStatus))
            {
                if (Enum.TryParse<LearnerCourseProgressFilter>(learningStatus, true, out var parsedEnum))
                {
                    request.ProgressFilter = parsedEnum;
                }
                else if (int.TryParse(learningStatus, out var statusValue) && Enum.IsDefined(typeof(LearnerCourseProgressFilter), statusValue))
                {
                    request.ProgressFilter = (LearnerCourseProgressFilter)statusValue;
                }
                else
                {
                    errorResult = BadRequest(ApiResponse<PagedResult<CourseInfoWithEnrollmentResponse>>.BadRequest("Giá trị learningStatus không hợp lệ"));
                    return false;
                }
            }

            errorResult = null;
            return true;
        }
    }
}


