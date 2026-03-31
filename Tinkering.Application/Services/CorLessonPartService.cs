using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Interfaces;
using System.Text.Json;
using Tinkering.Utils;
using Tinkering.Domain.Models.Common;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;
using System.Linq.Expressions;
using System;

namespace Tinkering.Application.Services
{
    public class CorLessonPartService : ICorLessonPartService
    {
        private readonly IBaseRepository<Stu_CodeSubmission> _repoStuCodeSubmission;
        private readonly IBaseRepository<Stu_QuizResult> _repoStuQuizResult;
        private readonly IBaseRepository<Mst_Lesson> _repoLesson;
        private readonly IBaseRepository<Mst_CourseModule> _repoCourseModule;
        private readonly IBaseRepository<Stu_TheoryCompletion> _repoStuTheoryCompletion;
        private readonly IBaseRepository<Stu_VideoProgress> _repoStuVideoProgress;
        private readonly IBaseRepository<Cor_LessonPart> _repoLessonPart;
        private readonly IBaseRepository<Cor_LessonPartTheory> _repoLessonPartTheory;
        private readonly IBaseRepository<Cor_LessonPartVideo> _repoLessonPartVideo;
        private readonly IBaseRepository<Cor_LessonPartQuiz> _repoLessonPartQuiz;
        private readonly IBaseRepository<Cor_LessonPartQuizOption> _repoLessonPartQuizOption;
        private readonly IBaseRepository<Stu_QuizResultOption> _repoStuQuizResultOption;
        private readonly IBaseRepository<Cor_LessonPartCode> _repoLessonPartCode;
        private readonly IBaseRepository<Cor_LessonPartCodeTestCase> _repoLessonPartCodeTestCase;
        private readonly IBaseRepository<Mst_Language> _repoLanguage;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        private readonly IStuCourseEnrollmentService _stuCourseEnrollmentService;
        private readonly IJudge0Service _judge0Service;
        private readonly IFileService _fileService;

        public CorLessonPartService(IBaseRepository<Stu_CodeSubmission> repoStuCodeSubmission, IBaseRepository<Stu_QuizResult> repoStuQuizResult, IBaseRepository<Stu_TheoryCompletion> repoStuTheoryCompletion, IBaseRepository<Stu_VideoProgress> repoStuVideoProgress, IBaseRepository<Cor_LessonPart> repoLessonPart, IBaseRepository<Cor_LessonPartTheory> repoLessonPartTheory, IBaseRepository<Cor_LessonPartVideo> repoLessonPartVideo, IBaseRepository<Mst_Lesson> repoLesson, IBaseRepository<Mst_CourseModule> repoCourseModule, IBaseRepository<Cor_LessonPartQuiz> repoLessonPartQuiz, IBaseRepository<Cor_LessonPartQuizOption> repoLessonPartQuizOption, IBaseRepository<Stu_QuizResultOption> repoStuQuizResultOption, IBaseRepository<Cor_LessonPartCode> repoLessonPartCode, IBaseRepository<Cor_LessonPartCodeTestCase> repoLessonPartCodeTestCase, IBaseRepository<Mst_Language> repoLanguage, IMapper mapper, ICurrentUserService currentUser, IStuCourseEnrollmentService stuCourseEnrollmentService, IJudge0Service judge0Service, IFileService fileService)
        {
            _repoStuCodeSubmission = repoStuCodeSubmission;
            _repoStuQuizResult = repoStuQuizResult;
            _repoStuTheoryCompletion = repoStuTheoryCompletion;
            _repoStuVideoProgress = repoStuVideoProgress;
            _repoLessonPart = repoLessonPart;
            _repoLessonPartTheory = repoLessonPartTheory;
            _repoLessonPartVideo = repoLessonPartVideo;
            _repoLesson = repoLesson;
            _repoCourseModule = repoCourseModule;
            _repoLessonPartQuiz = repoLessonPartQuiz;
            _repoLessonPartQuizOption = repoLessonPartQuizOption;
            _repoStuQuizResultOption = repoStuQuizResultOption;
            _repoLessonPartCode = repoLessonPartCode;
            _repoLessonPartCodeTestCase = repoLessonPartCodeTestCase;
            _repoLanguage = repoLanguage;
            _mapper = mapper;
            _currentUser = currentUser;
            _stuCourseEnrollmentService = stuCourseEnrollmentService;
            _judge0Service = judge0Service;
            _fileService = fileService;
        }
        public async Task<ApiResponse<List<CorLessonPartDto>>> GetCorLessonPartByLessonIdAsync(long lessonId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId(); 
                var lessonParts = await _repoLessonPart.Query().Where(x => x.LessonId == lessonId).ToListAsync(cancellationToken);



                var mapped = _mapper.Map<List<CorLessonPartDto>>(lessonParts);
                if (!string.IsNullOrEmpty(userId))
                {
                    // Load lesson parts với navigation properties để lấy các IDs
                    var lessonPartsWithNav = await _repoLessonPart.Query()
                        .Where(x => x.LessonId == lessonId)
                        .Include(x => x.Theory)
                        .Include(x => x.Video)
                        .Include(x => x.Quizzes)
                        .Include(x => x.Codes)
                        .ToListAsync(cancellationToken);

                    // Lấy các IDs từ navigation properties
                    var theoryIds = lessonPartsWithNav
                        .Where(x => x.Theory != null)
                        .Select(x => x.Theory!.LessonPartTheoryId)
                        .ToList();
                    var videoIds = lessonPartsWithNav
                        .Where(x => x.Video != null)
                        .Select(x => x.Video!.LessonPartVideoId)
                        .ToList();
                    var quizIds = lessonPartsWithNav
                        .Where(x => x.Quizzes != null && x.Quizzes.Any())
                        .SelectMany(x => x.Quizzes!.Select(q => q.LessonPartQuizId))
                        .ToList();
                    var codeIds = lessonPartsWithNav
                        .Where(x => x.Codes != null && x.Codes.Any())
                        .SelectMany(x => x.Codes!.Select(c => c.LessonPartCodeId))
                        .ToList();

                    // Query các completion/progress/result/submission dựa trên các IDs đúng
                    var theoryCompletions = new List<Stu_TheoryCompletion>();
                    var videoProgresses = new List<Stu_VideoProgress>();
                    var quizResults = new List<Stu_QuizResult>();
                    var codeSubmissions = new List<Stu_CodeSubmission>();

                    if (theoryIds.Any())
                    {
                        theoryCompletions = await _repoStuTheoryCompletion.Query()
                            .Where(x => x.UserId == userId && theoryIds.Contains(x.LessonPartTheoryId))
                            .ToListAsync(cancellationToken);
                    }

                    if (videoIds.Any())
                    {
                        videoProgresses = await _repoStuVideoProgress.Query()
                            .Where(x => x.UserId == userId && videoIds.Contains(x.LessonPartVideoId))
                            .ToListAsync(cancellationToken);
                    }

                    if (quizIds.Any())
                    {
                        quizResults = await _repoStuQuizResult.Query()
                            .Where(x => x.UserId == userId && quizIds.Contains(x.LessonPartQuizId))
                            .ToListAsync(cancellationToken);
                    }

                    if (codeIds.Any())
                    {
                        codeSubmissions = await _repoStuCodeSubmission.Query()
                            .Where(x => x.UserId == userId && codeIds.Contains(x.LessonPartCodeId))
                            .ToListAsync(cancellationToken);
                    }

                    // Map trạng thái hoàn thành cho từng lesson part
                    foreach (var lessonPart in lessonPartsWithNav)
                    {
                        var mappedItem = mapped.FirstOrDefault(x => x.LessonPartId == lessonPart.LessonPartId);
                        if (mappedItem == null) continue;

                        if (lessonPart.Type == Cor_LessonPart.LessonPartType.Theory && lessonPart.Theory != null)
                        {
                            var theoryCompletion = theoryCompletions.FirstOrDefault(x => x.LessonPartTheoryId == lessonPart.Theory.LessonPartTheoryId);
                            mappedItem.IsCompleted = theoryCompletion != null && theoryCompletion.IsCompleted;
                        }
                        else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Video && lessonPart.Video != null)
                        {
                            var videoProgress = videoProgresses.FirstOrDefault(x => x.LessonPartVideoId == lessonPart.Video.LessonPartVideoId);
                            mappedItem.IsCompleted = videoProgress != null && videoProgress.Completed;
                        }
                        else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Quiz && lessonPart.Quizzes != null && lessonPart.Quizzes.Any())
                        {
                            // Quiz được coi là completed nếu đạt trên 70%
                            var allQuizResults = quizResults.Where(x => lessonPart.Quizzes.Select(q => q.LessonPartQuizId).Contains(x.LessonPartQuizId)).ToList();
                            var totalQuestions = lessonPart.Quizzes.Count();
                            var correctCount = allQuizResults.Count(x => x.IsCorrect);
                            var percentage = totalQuestions > 0 ? (double)correctCount / totalQuestions : 0;
                            mappedItem.IsCompleted = allQuizResults.Any() && percentage > 0.7;
                        }
                        else if (lessonPart.Type == Cor_LessonPart.LessonPartType.Code && lessonPart.Codes != null && lessonPart.Codes.Any())
                        {
                            // Code được coi là completed nếu có ít nhất 1 submission thành công cho bất kỳ language nào
                            var allCodeSubmissions = codeSubmissions.Where(x => lessonPart.Codes.Select(c => c.LessonPartCodeId).Contains(x.LessonPartCodeId)).ToList();
                            mappedItem.IsCompleted = allCodeSubmissions.Any(x => x.IsSuccess);
                        }
                    }
                }
                return ApiResponse<List<CorLessonPartDto>>.Success(mapped, "Lấy danh sách lesson part thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CorLessonPartDto>>.Error($"Lỗi lấy danh sách lesson part: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse<CorLessonPartResponse>> GetCorLessonPartByIdAsync(long LessonPartId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                
                // Lấy lesson part cụ thể với tất cả navigation properties
                var part = await _repoLessonPart.Query()
                    .Where(x => x.LessonPartId == LessonPartId)
                    .Include(x => x.Video)
                    .Include(x => x.Theory)
                    .Include(x => x.Codes)
                    .Include(x => x.TestCases)
                    .Include(x => x.Quizzes!)
                        .ThenInclude(q => q.Options)
                    .FirstOrDefaultAsync(cancellationToken);

                if (part == null)
                {
                    return ApiResponse<CorLessonPartResponse>.Error("Lesson part không tồn tại", 404);
                }

                // Get CourseID from LessonPart để kiểm tra enrollment
                var lesson = await _repoLesson.GetByIdAsync(part.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<CorLessonPartResponse>.Error("Lesson không tồn tại", 404);
                }
                var ModuleId = lesson.ModuleID;
                var module = await _repoCourseModule.GetByIdAsync(ModuleId, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<CorLessonPartResponse>.Error("Module không tồn tại", 404);
                }
                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<CorLessonPartResponse>.Error("Vui lòng đăng ký khóa học để học bài này", 403);
                }

                // Lấy dữ liệu completion status nếu user đã đăng nhập
                var videoProgresses = new List<Stu_VideoProgress>();
                var theoryCompletions = new List<Stu_TheoryCompletion>();
                var quizResults = new List<Stu_QuizResult>();
                var codeSubmissions = new List<Stu_CodeSubmission>();

                if (!string.IsNullOrEmpty(userId))
                {
                    var videoIds = part.Video != null ? new List<long> { part.Video.LessonPartVideoId } : new List<long>();
                    var theoryIds = part.Theory != null ? new List<long> { part.Theory.LessonPartTheoryId } : new List<long>();
                    var quizIds = part.Quizzes != null && part.Quizzes.Any() ? part.Quizzes.Select(q => q.LessonPartQuizId).ToList() : new List<long>();
                    var codeIds = part.Codes != null && part.Codes.Any() ? part.Codes.Select(c => c.LessonPartCodeId).ToList() : new List<long>();

                    if (videoIds.Any())
                    {
                        videoProgresses = await _repoStuVideoProgress.Query()
                            .Where(x => x.UserId == userId && videoIds.Contains(x.LessonPartVideoId))
                            .ToListAsync(cancellationToken);
                    }

                    if (theoryIds.Any())
                    {
                        theoryCompletions = await _repoStuTheoryCompletion.Query()
                            .Where(x => x.UserId == userId && theoryIds.Contains(x.LessonPartTheoryId))
                            .ToListAsync(cancellationToken);
                    }

                    if (quizIds.Any())
                    {
                        quizResults = await _repoStuQuizResult.Query()
                            .Where(x => x.UserId == userId && quizIds.Contains(x.LessonPartQuizId))
                            .ToListAsync(cancellationToken);
                    }

                    if (codeIds.Any())
                    {
                        codeSubmissions = await _repoStuCodeSubmission.Query()
                            .Where(x => x.UserId == userId && codeIds.Contains(x.LessonPartCodeId))
                            .ToListAsync(cancellationToken);
                    }
                }

                // Map Videos với AutoMapper và thêm completion status
                var videos = new List<CorLessonPartVideoDto>();
                if (part.Video != null && part.Type == Cor_LessonPart.LessonPartType.Video)
                {
                    var videoDto = _mapper.Map<CorLessonPartVideoDto>(part.Video);
                    var videoProgress = videoProgresses.FirstOrDefault(vp => vp.LessonPartVideoId == part.Video.LessonPartVideoId);
                    if (videoProgress != null)
                    {
                        videoDto.IsCompleted = videoProgress.Completed;
                        videoDto.PositionSeconds = videoProgress.PositionSeconds;
                        videoDto.DurationSeconds = videoProgress.DurationSeconds;
                    }
                    videos.Add(videoDto);
                }

                // Map Theories với AutoMapper và thêm completion status
                var theories = new List<CorLessonPartTheoryDto>();
                if (part.Theory != null && part.Type == Cor_LessonPart.LessonPartType.Theory)
                {
                    var theoryDto = _mapper.Map<CorLessonPartTheoryDto>(part.Theory);
                    var theoryCompletion = theoryCompletions.FirstOrDefault(tc => tc.LessonPartTheoryId == part.Theory.LessonPartTheoryId);
                    if (theoryCompletion != null)
                    {
                        theoryDto.IsCompleted = theoryCompletion.IsCompleted;
                    }
                    
                    // Lấy FileUrl từ FileId
                    var fileUserId = userId ?? string.Empty;
                    var file = await _fileService.GetAsync(part.Theory.FileId, fileUserId, true, cancellationToken);
                    if (file != null)
                    {
                        // Nếu file có URL (public file), dùng URL đó
                        // Nếu không có URL (private file), tạo URL từ endpoint download
                        theoryDto.FileUrl = !string.IsNullOrEmpty(file.Url) 
                            ? file.Url 
                            : $"/api/files/{file.FileId}/download";
                    }
                    
                    theories.Add(theoryDto);
                }

                // Map Codes với AutoMapper và thêm completion status
                var codes = new List<CorLessonPartCodeDto>();
                if (part.Codes != null && part.Codes.Any() && part.Type == Cor_LessonPart.LessonPartType.Code)
                {
                    // Lấy danh sách language names
                    var languageCodes = part.Codes.Select(c => c.LanguageCode).Distinct().ToList();
                    var languages = await _repoLanguage.Query()
                        .Where(l => languageCodes.Contains(l.LanguageCode))
                        .ToDictionaryAsync(l => l.LanguageCode, l => l.Name, cancellationToken);

                    codes = part.Codes
                        .OrderBy(c => c.LanguageCode)
                        .Select(c =>
                        {
                            var codeDto = _mapper.Map<CorLessonPartCodeDto>(c);
                            // Set LanguageName
                            codeDto.LanguageName = languages.TryGetValue(c.LanguageCode, out var name) ? name : c.LanguageCode;
                            // Map test cases từ lesson part - bao gồm cả public và hidden
                            if (part.TestCases != null && part.TestCases.Any())
                            {
                                var orderedTestCases = part.TestCases
                                    .OrderBy(tc => tc.OrderIdx)
                                    .ToList();
                                
                                codeDto.CodeTestCases = _mapper.Map<List<CorLessonPartCodeTestCaseDto>>(orderedTestCases);
                                
                                // Decode/ẩn dữ liệu test cases dựa theo IsSample
                                foreach (var testCase in codeDto.CodeTestCases)
                                {
                                    var originalTestCase = orderedTestCases.FirstOrDefault(tc => tc.TestCaseId == testCase.LessonPartCodeTestCaseId);
                                    if (originalTestCase == null)
                                    {
                                        continue;
                                    }

                                    if (originalTestCase.IsSample)
                                    {
                                        try
                                        {
                                            testCase.Input = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(originalTestCase.Input));
                                            testCase.ExpectedOutput = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(originalTestCase.ExpectedOutput));
                                        }
                                        catch
                                        {
                                            // Nếu không decode được, giữ nguyên
                                            testCase.Input = originalTestCase.Input;
                                            testCase.ExpectedOutput = originalTestCase.ExpectedOutput;
                                        }
                                    }
                                    else
                                    {
                                        // Test case ẩn: xóa dữ liệu input/output
                                        testCase.Input = string.Empty;
                                        testCase.ExpectedOutput = string.Empty;
                                    }
                                }
                            }
                            // Kiểm tra completion status
                            var codeSubmission = codeSubmissions.FirstOrDefault(cs => cs.LessonPartCodeId == c.LessonPartCodeId && cs.Language == c.LanguageCode);
                            if (codeSubmission != null)
                            {
                                codeDto.IsCompleted = codeSubmission.IsSuccess;
                            }
                            return codeDto;
                        })
                        .ToList();
                }

                // Map Quizzes với AutoMapper và thêm completion status
                var quizzes = new List<CorLessonPartQuizDto>();
                if (part.Quizzes != null && part.Quizzes.Any() && part.Type == Cor_LessonPart.LessonPartType.Quiz)
                {
                    quizzes = part.Quizzes
                        .OrderBy(q => q.OrderIdx)
                        .Select(q =>
                        {
                            var quizDto = _mapper.Map<CorLessonPartQuizDto>(q);
                            // Map options - ẨN ĐÁP ÁN ĐÚNG (set IsCorrect = false)
                            if (q.Options != null && q.Options.Any())
                            {
                                quizDto.QuizOptions = q.Options
                                    .OrderBy(o => o.OrderIdx)
                                    .Select(o =>
                                    {
                                        var optionDto = _mapper.Map<CorLessonPartQuizOptionDto>(o);
                                        // Ẩn đáp án đúng - không hiển thị cho học viên
                                        optionDto.IsCorrect = false;
                                        return optionDto;
                                    })
                                    .ToList();
                            }
                            // Kiểm tra completion status và score
                            var quizResult = quizResults.FirstOrDefault(qr => qr.LessonPartQuizId == q.LessonPartQuizId);
                            if (quizResult != null)
                            {
                                quizDto.IsCompleted = quizResult.IsCorrect;
                                quizDto.Score = quizResult.TotalCorrectOptions;
                            }
                            return quizDto;
                        })
                        .ToList();
                }

                // Map response với AutoMapper
                var response = _mapper.Map<CorLessonPartResponse>(part);
                response.Videos = videos;
                response.Theories = theories;
                response.Codes = codes;
                response.Quizzes = quizzes;

                return ApiResponse<CorLessonPartResponse>.Success(response, "Lấy danh sách lesson part thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CorLessonPartResponse>.Error($"Lỗi lấy danh sách lesson part: {ex.Message}", 500);
            }
            
        }
        public async Task<ApiResponse<StuTheoryCompletionDto>> MarkTheoryCompletionAsync(StuTheoryCompletionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                var lessonPartTheoryList = await _repoLessonPartTheory.FindAsync(x => x.LessonPartTheoryId == request.LessonPartTheoryId, cancellationToken);
                var lessonPartTheory = lessonPartTheoryList?.FirstOrDefault();
                if (lessonPartTheory == null)
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Lesson part theory không tồn tại", 404);
                }
                var lessonPartList = await _repoLessonPart.FindAsync(x => x.LessonPartId == lessonPartTheory.LessonPartId, cancellationToken);
                var lessonPart = lessonPartList?.FirstOrDefault();
                if (lessonPart == null)
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Lesson part không tồn tại", 404);
                }
                var lesson = await _repoLesson.GetByIdAsync(lessonPart.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Lesson không tồn tại", 404);
                }
                var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Module không tồn tại", 404);
                }
                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Vui lòng đăng ký khóa học để học bài này", 403);
                }
                // Kiểm tra xem user đã hoàn thành bài này chưa
                var existingTheoryCompletion = await _repoStuTheoryCompletion.FindAsync(x => x.LessonPartTheoryId == request.LessonPartTheoryId && x.UserId == userId, cancellationToken);
                if (existingTheoryCompletion != null && existingTheoryCompletion.Any())
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Bạn đã hoàn thành bài này rồi", 400);
                }
                var existingLessonPartTheory = await _repoLessonPartTheory.FindAsync(x => x.LessonPartTheoryId == request.LessonPartTheoryId, cancellationToken);
                if (existingLessonPartTheory == null || !existingLessonPartTheory.Any())
                {
                    return ApiResponse<StuTheoryCompletionDto>.Error("Lesson part theory không tồn tại", 404);
                }
                var theoryCompletion = _mapper.Map<Stu_TheoryCompletion>(request);
                theoryCompletion.UserId = userId;
                theoryCompletion.IsCompleted = true;
                await _repoStuTheoryCompletion.AddAsync(theoryCompletion, cancellationToken);
                return ApiResponse<StuTheoryCompletionDto>.Success(_mapper.Map<StuTheoryCompletionDto>(theoryCompletion), "Đánh dấu hoàn thành lesson part theory thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StuTheoryCompletionDto>.Error($"Lỗi đánh dấu hoàn thành lesson part: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse<StuVideoProgressDto>> UpdateVideoProgressAsync(StuVideoProgressRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                var lessonPartVideoList = await _repoLessonPartVideo.FindAsync(x => x.LessonPartVideoId == request.LessonPartVideoId, cancellationToken);
                var lessonPartVideo = lessonPartVideoList?.FirstOrDefault();
                if (lessonPartVideo == null)
                {
                    return ApiResponse<StuVideoProgressDto>.Error("Lesson part video không tồn tại", 404);
                }
                var lessonPart = await _repoLessonPart.GetByIdAsync(lessonPartVideo.LessonPartId, cancellationToken);
                if (lessonPart == null)
                {
                    return ApiResponse<StuVideoProgressDto>.Error("Lesson part không tồn tại", 404);
                }
                var lesson = await _repoLesson.GetByIdAsync(lessonPart.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<StuVideoProgressDto>.Error("Lesson không tồn tại", 404);
                }
                var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<StuVideoProgressDto>.Error("Module không tồn tại", 404);
                }
                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<StuVideoProgressDto>.Error("Vui lòng đăng ký khóa học để học bài này", 403);
                }
                
                var existingVideoProgressList = await _repoStuVideoProgress.FindAsync(x => x.LessonPartVideoId == request.LessonPartVideoId && x.UserId == userId, cancellationToken);
                var existingVideoProgress = existingVideoProgressList?.FirstOrDefault();

                // Nếu đã tồn tại thì cập nhật
                if (existingVideoProgress != null)
                {
                    existingVideoProgress.PositionSeconds = request.PositionSeconds;
                    // Nếu video đã hoàn thành thì không cập nhật trạng thái Completed nữa, chỉ cập nhật thời gian
                    if (!existingVideoProgress.Completed)
                    {
                        // Chỉ cập nhật Completed nếu video chưa hoàn thành
                        if (request.PositionSeconds >= lessonPartVideo.Video.DurationSeconds - 10)
                        {
                            existingVideoProgress.Completed = true;
                        }
                        else
                        {
                            existingVideoProgress.Completed = false;
                        }
                    }
                    // Nếu đã Completed = true, giữ nguyên Completed = true và chỉ cập nhật PositionSeconds
                    await _repoStuVideoProgress.UpdateAsync(existingVideoProgress, cancellationToken);
                    return ApiResponse<StuVideoProgressDto>.Success(_mapper.Map<StuVideoProgressDto>(existingVideoProgress), "Cập nhật video progress thành công");
                }
                
                var videoProgress = _mapper.Map<Stu_VideoProgress>(request);
                videoProgress.UserId = userId;
                // Nếu positionSeconds lớn hơn durationSeconds thì set completed thành true
                if (request.PositionSeconds >= lessonPartVideo.Video.DurationSeconds-10)
                {
                    videoProgress.Completed = true;
                }
                else
                {
                    videoProgress.Completed = false;
                }
                videoProgress.DurationSeconds = lessonPartVideo.Video.DurationSeconds;
                videoProgress.LessonPartVideoId = lessonPartVideo.LessonPartVideoId;
                await _repoStuVideoProgress.AddAsync(videoProgress, cancellationToken);
                return ApiResponse<StuVideoProgressDto>.Success(_mapper.Map<StuVideoProgressDto>(videoProgress), "Cập nhật video progress thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StuVideoProgressDto>.Error($"Lỗi cập nhật video progress: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse<StuQuizResultDto>> SubmitQuizAsync(StuQuizResultRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<StuQuizResultDto>.Error("Người dùng chưa đăng nhập", 401);
                }

                // Validate LessonPartId
                if (request.LessonPartId <= 0)
                {
                    return ApiResponse<StuQuizResultDto>.Error("LessonPartId không hợp lệ", 400);
                }

                // Validate có ít nhất 1 câu hỏi
                if (request.Questions == null || request.Questions.Count == 0)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Phải có ít nhất 1 câu hỏi", 400);
                }

                // Load lesson part để lấy LessonId
                var lessonPart = await _repoLessonPart.GetByIdAsync(request.LessonPartId, cancellationToken);
                if (lessonPart == null)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Lesson part không tồn tại", 404);
                }

                // Validate lesson part phải là Quiz type
                if (lessonPart.Type != Cor_LessonPart.LessonPartType.Quiz)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Lesson part không phải là Quiz", 400);
                }

                var lesson = await _repoLesson.GetByIdAsync(lessonPart.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Lesson không tồn tại", 404);
                }

                var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Module không tồn tại", 404);
                }

                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Vui lòng đăng ký khóa học để học bài này", 403);
                }

                // Load tất cả các câu hỏi trong LessonPart này
                var allQuestionsInLessonPart = await _repoLessonPartQuiz.Query()
                    .Where(x => x.LessonPartId == request.LessonPartId)
                    .ToListAsync(cancellationToken);

                if (allQuestionsInLessonPart.Count == 0)
                {
                    return ApiResponse<StuQuizResultDto>.Error("LessonPart không có câu hỏi nào", 400);
                }

                var totalQuestions = allQuestionsInLessonPart.Count;
                const double passThreshold = 0.7;

                // Validate tất cả các câu hỏi trong request thuộc về LessonPart này
                var requestQuestionIds = request.Questions.Select(q => q.LessonPartQuizId).Distinct().ToList();
                var validQuestionIds = allQuestionsInLessonPart.Select(q => q.LessonPartQuizId).ToHashSet();
                var invalidQuestionIds = requestQuestionIds.Where(id => !validQuestionIds.Contains(id)).ToList();
                if (invalidQuestionIds.Any())
                {
                    return ApiResponse<StuQuizResultDto>.Error($"Các câu hỏi sau không thuộc về LessonPart này: {string.Join(", ", invalidQuestionIds)}", 400);
                }

                // Validate không có câu hỏi trùng lặp trong request
                if (requestQuestionIds.Count != request.Questions.Count)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Không được có câu hỏi trùng lặp trong request", 400);
                }

                // Load tất cả options của tất cả câu hỏi trong LessonPart để tránh query nhiều lần
                var allQuestionOptions = await _repoLessonPartQuizOption.Query()
                    .Where(x => validQuestionIds.Contains(x.LessonPartQuizId))
                    .ToListAsync(cancellationToken);

                // Kiểm tra xem user đã submit quiz cho LessonPart này chưa
                var existingQuizResults = await _repoStuQuizResult.Query()
                    .Where(x => x.UserId == userId && validQuestionIds.Contains(x.LessonPartQuizId))
                    .Include(x => x.SelectedOptions)
                    .ToListAsync(cancellationToken);

                var latestAttemptNumber = existingQuizResults.Any()
                    ? existingQuizResults.Max(x => x.AttemptNumber)
                    : 0;

                var hasPassedBefore = false;
                if (existingQuizResults.Any())
                {
                    var attemptGroups = existingQuizResults.GroupBy(x => x.AttemptNumber);
                    foreach (var attemptGroup in attemptGroups)
                    {
                        var attemptResults = attemptGroup.ToDictionary(x => x.LessonPartQuizId, x => x.IsCorrect);
                        var attemptCorrect = allQuestionsInLessonPart.Count(q =>
                            attemptResults.TryGetValue(q.LessonPartQuizId, out var isCorrect) && isCorrect);
                        var attemptPercentage = totalQuestions > 0 ? (double)attemptCorrect / totalQuestions : 0;
                        if (attemptPercentage > passThreshold)
                        {
                            hasPassedBefore = true;
                            break;
                        }
                    }

                    if (hasPassedBefore)
                    {
                        return ApiResponse<StuQuizResultDto>.Error("Bạn đã hoàn thành quiz này và không thể submit thêm.", 400);
                    }

                    var existingOptions = existingQuizResults
                        .SelectMany(r => r.SelectedOptions ?? new List<Stu_QuizResultOption>())
                        .ToList();

                    if (existingOptions.Any())
                    {
                        await _repoStuQuizResultOption.RemoveRangeAsync(existingOptions, cancellationToken);
                    }

                    await _repoStuQuizResult.RemoveRangeAsync(existingQuizResults, cancellationToken);
                }

                var nextAttemptNumber = latestAttemptNumber + 1;

                // Tính điểm trước khi lưu để kiểm tra có đủ điểm pass không
                var questionResults = new Dictionary<long, bool>();

                foreach (var questionAnswer in request.Questions)
                {
                    var quizQuestion = allQuestionsInLessonPart.FirstOrDefault(q => q.LessonPartQuizId == questionAnswer.LessonPartQuizId);
                    if (quizQuestion == null) continue;

                    var correctOptions = allQuestionOptions
                        .Where(x => x.LessonPartQuizId == questionAnswer.LessonPartQuizId && x.IsCorrect)
                        .ToList();

                    var allOptionsForQuestion = allQuestionOptions
                        .Where(x => x.LessonPartQuizId == questionAnswer.LessonPartQuizId)
                        .ToList();

                    // Validate các option IDs thuộc về câu hỏi này
                    var invalidOptionIds = questionAnswer.OptionIds.Where(optId => !allOptionsForQuestion.Any(o => o.OptionId == optId)).ToList();
                    if (invalidOptionIds.Any())
                    {
                        return ApiResponse<StuQuizResultDto>.Error($"Các option IDs sau không thuộc về câu hỏi {questionAnswer.LessonPartQuizId}: {string.Join(", ", invalidOptionIds)}", 400);
                    }

                    var selectedOptionIds = questionAnswer.OptionIds.Distinct().ToList();
                    
                    // Tạo HashSet để tìm kiếm nhanh hơn
                    var correctOptionIds = correctOptions.Select(co => co.OptionId).ToHashSet();
                    var selectedCorrectOptions = selectedOptionIds.Where(id => correctOptionIds.Contains(id)).ToList();
                    var selectedIncorrectOptions = selectedOptionIds.Where(id => !correctOptionIds.Contains(id)).ToList();

                    // Kiểm tra câu trả lời đúng
                    bool isQuestionCorrect = false;
                    if (quizQuestion.AllowMultiple)
                    {
                        // Câu hỏi cho phép chọn nhiều: 
                        // - Phải chọn đúng TẤT CẢ các đáp án đúng (selectedCorrectOptions.Count == correctOptions.Count)
                        // - KHÔNG được chọn đáp án sai nào (selectedIncorrectOptions.Count == 0)
                        // - Số lượng option được chọn phải bằng số lượng đáp án đúng (selectedOptionIds.Count == correctOptions.Count)
                        // Điều kiện thứ 3 đảm bảo user không chọn thừa hoặc thiếu
                        if (correctOptions.Count == 0)
                        {
                            // Nếu không có đáp án đúng nào, câu hỏi này không hợp lệ
                            isQuestionCorrect = false;
                        }
                        else
                        {
                            // Kiểm tra: chọn đúng tất cả đáp án đúng và không chọn đáp án sai
                            isQuestionCorrect = selectedCorrectOptions.Count == correctOptions.Count 
                                && selectedIncorrectOptions.Count == 0
                                && selectedOptionIds.Count == correctOptions.Count;
                        }
                    }
                    else
                    {
                        // Câu hỏi chỉ cho phép chọn một: phải chọn đúng 1 đáp án đúng và không chọn đáp án sai
                        if (correctOptions.Count == 0)
                        {
                            isQuestionCorrect = false;
                        }
                        else
                        {
                            isQuestionCorrect = selectedCorrectOptions.Count == 1 
                                && selectedIncorrectOptions.Count == 0
                                && selectedOptionIds.Count == 1;
                        }
                    }

                    questionResults[questionAnswer.LessonPartQuizId] = isQuestionCorrect;
                }

                // Tính điểm cho tất cả câu hỏi trong LessonPart
                // Với các câu hỏi không có trong request, coi như chưa trả lời (sai)
                var allQuestionResults = new Dictionary<long, bool>();
                var allIncorrectQuestionIds = new List<long>();

                foreach (var question in allQuestionsInLessonPart)
                {
                    if (questionResults.ContainsKey(question.LessonPartQuizId))
                    {
                        allQuestionResults[question.LessonPartQuizId] = questionResults[question.LessonPartQuizId];
                        if (!questionResults[question.LessonPartQuizId])
                        {
                            allIncorrectQuestionIds.Add(question.LessonPartQuizId);
                        }
                    }
                    else
                    {
                        // Câu hỏi không có trong request, coi như chưa trả lời (sai)
                        allQuestionResults[question.LessonPartQuizId] = false;
                        allIncorrectQuestionIds.Add(question.LessonPartQuizId);
                    }
                }

                // Tính tổng số câu đúng và tổng số câu trong LessonPart
                var totalCorrect = allQuestionResults.Values.Count(x => x);
                var percentage = totalQuestions > 0 ? (double)totalCorrect / totalQuestions : 0;
                
                // Tính điểm trên thang 10
                var scoreOutOf10 = totalQuestions > 0 ? Math.Round((double)totalCorrect / totalQuestions * 10, 2) : 0;

                // Kiểm tra điểm pass (> 70%)
                var isPassed = percentage > passThreshold;

                // Luôn lưu kết quả mới nhất và ghi đè kết quả cũ
                var savedQuizResults = new List<Stu_QuizResult>();

                foreach (var questionAnswer in request.Questions)
                {
                    var quizQuestion = allQuestionsInLessonPart.FirstOrDefault(q => q.LessonPartQuizId == questionAnswer.LessonPartQuizId);
                    if (quizQuestion == null) continue;

                    var correctOptions = allQuestionOptions
                        .Where(x => x.LessonPartQuizId == questionAnswer.LessonPartQuizId && x.IsCorrect)
                        .ToList();

                    var allOptionsForQuestion = allQuestionOptions
                        .Where(x => x.LessonPartQuizId == questionAnswer.LessonPartQuizId)
                        .ToList();

                    var selectedOptionIds = questionAnswer.OptionIds.Distinct().ToList();
                    var correctOptionIds = correctOptions.Select(co => co.OptionId).ToHashSet();
                    var isQuestionCorrect = questionResults[questionAnswer.LessonPartQuizId];

                    // Tạo quiz result cho câu hỏi này
                    var quizResult = new Stu_QuizResult
                    {
                        LessonPartQuizId = questionAnswer.LessonPartQuizId,
                        UserId = userId,
                        AttemptNumber = nextAttemptNumber,
                        TotalSelectedOptions = selectedOptionIds.Count,
                        TotalCorrectOptions = correctOptions.Count,
                        IsCorrect = isQuestionCorrect,
                        CreateBy = userId,
                        CreateDTime = DateTime.UtcNow,
                        FlagActive = true
                    };

                    var savedQuizResult = await _repoStuQuizResult.AddAsync(quizResult, cancellationToken);
                    savedQuizResults.Add(savedQuizResult);

                    // Lưu quiz result options
                    foreach (var optionId in selectedOptionIds)
                    {
                        var option = allOptionsForQuestion.FirstOrDefault(o => o.OptionId == optionId);
                        if (option != null)
                        {
                            var quizResultOption = new Stu_QuizResultOption
                            {
                                QuizResultId = savedQuizResult.QuizResultId,
                                OptionId = optionId,
                                IsCorrectAtSubmission = correctOptionIds.Contains(optionId),
                                CreateBy = userId,
                                CreateDTime = DateTime.UtcNow,
                                FlagActive = true
                            };
                            await _repoStuQuizResultOption.AddAsync(quizResultOption, cancellationToken);
                        }
                    }
                }

                // Tạo response với kết quả tổng hợp (sử dụng quiz result đầu tiên làm base, hoặc tạo mới)
                // Response sẽ chứa thông tin tổng hợp của tất cả câu hỏi
                var firstQuizResult = savedQuizResults.FirstOrDefault();
                if (firstQuizResult == null)
                {
                    return ApiResponse<StuQuizResultDto>.Error("Không có kết quả nào được lưu", 500);
                }

                var response = new StuQuizResultDto
                {
                    QuizResultId = firstQuizResult.QuizResultId,
                    LessonPartQuizId = firstQuizResult.LessonPartQuizId, // Giữ lại để backward compatibility
                    UserId = userId,
                    Score = totalCorrect,
                    ScoreOutOf10 = scoreOutOf10, // Điểm trên thang 10
                    TotalQuestions = totalQuestions,
                    IsCorrect = true,
                    IncorrectQuestionIds = allIncorrectQuestionIds
                };

                var message = $"Submit quiz thành công! Điểm: {scoreOutOf10}/10 ({totalCorrect}/{totalQuestions} câu đúng - {percentage:P0})";

                if (isPassed)
                {
                    return ApiResponse<StuQuizResultDto>.Success(response, message);
                }

                var failedMessage = $"Chưa đạt yêu cầu. Điểm: {scoreOutOf10}/10 ({totalCorrect}/{totalQuestions} câu đúng - {percentage:P0}). Cần đạt trên 70% để pass.";
                return ApiResponse<StuQuizResultDto>.Error(failedMessage, 400);
            }
            catch (Exception ex)
            {
                return ApiResponse<StuQuizResultDto>.Error($"Lỗi gửi quiz: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse<StuCodeSubmissionDto>> SubmitCodeAsync(StuCodeSubmissionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Người dùng chưa đăng nhập", 401);
                }

                // Load lesson part code để lấy thông tin về time limit, memory limit và language
                var lessonPartCode = await _repoLessonPartCode.Query()
                    .Where(x => x.LessonPartCodeId == request.LessonPartCodeId && x.LanguageCode == request.Language)
                    .Include(x => x.Language)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lessonPartCode == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Lesson part code không tồn tại", 404);
                }

                // Load lesson part để kiểm tra enrollment
                var lessonPart = await _repoLessonPart.GetByIdAsync(lessonPartCode.LessonPartId, cancellationToken);
                if (lessonPart == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Lesson part không tồn tại", 404);
                }

                var lesson = await _repoLesson.GetByIdAsync(lessonPart.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Lesson không tồn tại", 404);
                }

                var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Module không tồn tại", 404);
                }

                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Vui lòng đăng ký khóa học để học bài này", 403);
                }

                // Kiểm tra SourceCode không rỗng
                if (string.IsNullOrWhiteSpace(request.SourceCode))
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Source code không được để trống", 400);
                }

                // Kiểm tra Judge0LanguageId
                if (!lessonPartCode.Language?.Judge0LanguageId.HasValue ?? true)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error($"Ngôn ngữ {request.Language} chưa được cấu hình với Judge0", 400);
                }

                // Load tất cả test cases cho lesson part này
                var testCases = await _repoLessonPartCodeTestCase.Query()
                    .Where(x => x.LessonPartId == lessonPartCode.LessonPartId)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);

                if (!testCases.Any())
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không có test case nào cho bài tập này", 400);
                }

                // Tạo batch request cho Judge0
                var judge0Submissions = new List<Judge0SubmissionItem>();
                foreach (var testCase in testCases)
                {
                    try
                    {
                        // Decode base64 input và expected output
                        string input, expectedOutput;
                        try
                        {
                            input = !string.IsNullOrEmpty(testCase.Input) 
                                ? System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(testCase.Input))
                                : string.Empty;
                            expectedOutput = !string.IsNullOrEmpty(testCase.ExpectedOutput)
                                ? System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(testCase.ExpectedOutput))
                                : string.Empty;
                        }
                        catch
                        {
                            // Nếu không decode được, giữ nguyên
                            input = testCase.Input ?? string.Empty;
                            expectedOutput = testCase.ExpectedOutput ?? string.Empty;
                        }

                        // Encode lại thành base64 cho Judge0
                        var inputBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(input));
                        var expectedOutputBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(expectedOutput));
                        var sourceCodeBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(request.SourceCode));

                        // Đảm bảo LanguageId hợp lệ
                        if (!lessonPartCode.Language!.Judge0LanguageId.HasValue)
                        {
                            continue; // Bỏ qua test case này nếu languageId không hợp lệ
                        }

                        judge0Submissions.Add(new Judge0SubmissionItem
                        {
                            LanguageId = lessonPartCode.Language!.Judge0LanguageId!.Value,
                            SourceCode = sourceCodeBase64,
                            Stdin = inputBase64,
                            ExpectedOutput = expectedOutputBase64
                        });
                    }
                    catch
                    {
                        // Log lỗi nhưng tiếp tục với test case tiếp theo
                        // Không throw để không làm gián đoạn việc xử lý các test case khác
                        continue;
                    }
                }

                // Kiểm tra có ít nhất 1 submission hợp lệ
                if (!judge0Submissions.Any())
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không thể tạo submission hợp lệ cho Judge0. Vui lòng kiểm tra lại test cases và cấu hình ngôn ngữ", 400);
                }

                // Kiểm tra lại và lọc các submission hợp lệ (có LanguageId > 0 và SourceCode)
                var validSubmissions = judge0Submissions
                    .Where(s => s.LanguageId > 0 && !string.IsNullOrWhiteSpace(s.SourceCode))
                    .ToList();

                if (!validSubmissions.Any())
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không thể tạo submission hợp lệ cho Judge0. Vui lòng kiểm tra lại test cases và cấu hình ngôn ngữ", 400);
                }

                var batchRequest = new Judge0BatchRequest
                {
                    Submissions = validSubmissions
                };

                // Submit batch đến Judge0
                var batchResponse = await _judge0Service.SubmitBatchAsync(batchRequest, cancellationToken);
                if (!batchResponse.IsSuccess || batchResponse.Data == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error($"Lỗi khi submit code đến Judge0: {batchResponse.Message}", batchResponse.StatusCode);
                }

                var tokens = batchResponse.Data.Submissions.Select(s => s.Token).ToList();

                // Poll kết quả từ Judge0 (có thể cần retry nhiều lần)
                List<Judge0SubmissionResult>? results = null;
                var maxRetries = 10;
                var retryDelay = 1000; // 1 second

                for (int i = 0; i < maxRetries; i++)
                {
                    await Task.Delay(retryDelay, cancellationToken);
                    var resultsResponse = await _judge0Service.GetSubmissionsByTokensAsync(tokens, null, true, cancellationToken);
                    if (resultsResponse.IsSuccess && resultsResponse.Data != null)
                    {
                        results = resultsResponse.Data;
                        // Kiểm tra xem tất cả submissions đã hoàn thành chưa (status không phải "In Queue" hoặc "Processing")
                        var allCompleted = results.All(r =>
                        {
                            if (r.Status is System.Text.Json.JsonElement statusElement)
                            {
                                if (statusElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                                {
                                    if (statusElement.TryGetProperty("id", out var idElement))
                                    {
                                        var statusId = idElement.GetInt32();
                                        // Status 1 = In Queue, 2 = Processing
                                        return statusId != 1 && statusId != 2;
                                    }
                                }
                            }
                            return true; // Nếu không có status, coi như đã hoàn thành
                        });

                        if (allCompleted)
                        {
                            break;
                        }
                    }
                }

                if (results == null || results.Count == 0)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không thể lấy kết quả từ Judge0", 500);
                }

                // Tính toán kết quả: so sánh output với expected output
                var allPassed = true;
                var totalExecutionTime = 0;
                var totalMemory = 0;
                var firstError = string.Empty;
                var firstStderr = string.Empty;
                var firstCompileOutput = string.Empty;
                var firstExitCode = 0;
                var testCaseResults = new List<TestCaseResultDto>();
                
                // Đếm số lượng testcase public (IsSample = true) và tổng số testcase
                var totalPublicTestCases = testCases.Count(tc => tc.IsSample);
                var totalAllTestCases = testCases.Count;
                var passedPublicTestCases = 0;
                var passedAllTestCases = 0;

                for (int i = 0; i < results.Count && i < testCases.Count; i++)
                {
                    var result = results[i];
                    var testCase = testCases[i];

                    // Decode output từ base64
                    string? stdout = null;
                    string? stderr = null;
                    string? compileOutput = null;

                    if (!string.IsNullOrEmpty(result.Stdout))
                    {
                        try
                        {
                            stdout = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(result.Stdout));
                        }
                        catch
                        {
                            stdout = result.Stdout;
                        }
                    }

                    if (!string.IsNullOrEmpty(result.Stderr))
                    {
                        try
                        {
                            stderr = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(result.Stderr));
                        }
                        catch
                        {
                            stderr = result.Stderr;
                        }
                    }

                    if (!string.IsNullOrEmpty(result.CompileOutput))
                    {
                        try
                        {
                            compileOutput = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(result.CompileOutput));
                        }
                        catch
                        {
                            compileOutput = result.CompileOutput;
                        }
                    }

                    // Decode expected output và input
                    var expectedOutput = DecodeBase64ToUtf8(testCase.ExpectedOutput);
                    var input = DecodeBase64ToUtf8(testCase.Input);

                    // Kiểm tra status
                    int? statusId = null;
                    string? statusDescription = null;
                    if (result.Status is System.Text.Json.JsonElement statusElement)
                    {
                        if (statusElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                        {
                            if (statusElement.TryGetProperty("id", out var idElement))
                            {
                                statusId = idElement.GetInt32();
                            }
                            if (statusElement.TryGetProperty("description", out var descElement))
                            {
                                statusDescription = descElement.GetString();
                            }
                        }
                    }

                    // Status 3 = Accepted (success)
                    var testPassed = statusId == 3 && 
                        !string.IsNullOrEmpty(stdout) && 
                        stdout.Trim() == expectedOutput.Trim();

                    // Đếm tổng số testcase đã pass (cả public và private)
                    if (testPassed)
                    {
                        passedAllTestCases++;
                    }

                    if (!testPassed)
                    {
                        allPassed = false;
                        if (string.IsNullOrEmpty(firstError))
                        {
                            firstError = stdout ?? string.Empty;
                            firstStderr = stderr ?? string.Empty;
                            firstCompileOutput = compileOutput ?? string.Empty;
                            if (result.Extra != null && result.Extra.TryGetValue("exit_code", out var exitCodeElement))
                            {
                                if (exitCodeElement.ValueKind == System.Text.Json.JsonValueKind.Number)
                                {
                                    firstExitCode = exitCodeElement.GetInt32();
                                }
                            }
                        }
                    }

                    // Lấy execution time và memory từ Extra
                    var executionTime = 0;
                    var memory = 0;
                    if (result.Extra != null)
                    {
                        if (result.Extra.TryGetValue("time", out var timeElement))
                        {
                            if (timeElement.ValueKind == System.Text.Json.JsonValueKind.String)
                            {
                                if (double.TryParse(timeElement.GetString(), out var timeSeconds))
                                {
                                    executionTime = (int)(timeSeconds * 1000); // Convert to milliseconds
                                    totalExecutionTime += executionTime;
                                }
                            }
                        }

                        if (result.Extra.TryGetValue("memory", out var memoryElement))
                        {
                            if (memoryElement.ValueKind == System.Text.Json.JsonValueKind.Number)
                            {
                                memory = memoryElement.GetInt32();
                                totalMemory = Math.Max(totalMemory, memory); // Get max memory in KB
                            }
                        }
                    }

                    if (testCase.IsSample && testPassed)
                    {
                        passedPublicTestCases++;
                    }

                    var errorMessage = string.Empty;
                    if (!testPassed)
                    {
                        if (!string.IsNullOrEmpty(compileOutput))
                        {
                            errorMessage = $"Compile Error: {compileOutput}";
                        }
                        else if (!string.IsNullOrEmpty(stderr))
                        {
                            errorMessage = $"Runtime Error: {stderr}";
                        }
                        else if (statusId.HasValue && statusId != 3)
                        {
                            errorMessage = statusDescription ?? $"Status Code: {statusId}";
                        }
                        else if (!string.IsNullOrEmpty(stdout) && stdout.Trim() != expectedOutput.Trim())
                        {
                            errorMessage = "Output không khớp với expected output";
                        }
                        else
                        {
                            errorMessage = "Test case failed";
                        }
                    }

                    var testCaseResultDto = new TestCaseResultDto
                    {
                        TestCaseId = testCase.TestCaseId,
                        OrderIdx = testCase.OrderIdx,
                        IsPassed = testPassed,
                        IsPublic = testCase.IsSample,
                        Input = testCase.IsSample ? input : null,
                        ExpectedOutput = testCase.IsSample ? expectedOutput : null,
                        ActualOutput = testCase.IsSample ? stdout : null,
                        ErrorMessage = testCase.IsSample
                            ? (string.IsNullOrEmpty(errorMessage) ? null : errorMessage)
                            : (testPassed ? null : (statusDescription ?? "Hidden test case failed"))
                    };

                    testCaseResults.Add(testCaseResultDto);
                }

                // Kiểm tra xem đã có submission pass 100% test case chưa
                // Nếu đã pass 100% rồi thì không lưu submission mới nữa
                // Lưu ý: Check sau khi đã tính toán xong testCaseResults để đảm bảo có đầy đủ thông tin
                var existingPassedSubmission = await _repoStuCodeSubmission.Query()
                    .Where(x => x.UserId == userId 
                        && x.LessonPartCodeId == request.LessonPartCodeId 
                        && x.Language == request.Language 
                        && x.IsSuccess == true)
                    .FirstOrDefaultAsync(cancellationToken);

                // Nếu đã có submission pass 100% trước đó, không lưu submission mới
                // Nhưng vẫn trả về thông tin từ submission mới (không phải từ submission cũ)
                if (existingPassedSubmission != null)
                {
                    // Truncate Judge0Token for response as well
                    var responseJudge0Token = string.Join(",", tokens);
                    if (responseJudge0Token.Length > 100)
                    {
                        responseJudge0Token = responseJudge0Token.Substring(0, 100);
                    }
                    
                    // Tạo response từ submission mới (không lưu vào DB)
                    var response = new StuCodeSubmissionDto
                    {
                        CodeSubmissionId = existingPassedSubmission.CodeSubmissionId, // Giữ ID từ submission cũ
                        LessonPartCodeId = request.LessonPartCodeId,
                        UserId = userId,
                        Language = request.Language,
                        SourceCode = request.SourceCode, // Source code mới
                        Stderr = firstStderr,
                        Stdout = firstError,
                        CompileOutput = firstCompileOutput,
                        ExitCode = firstExitCode,
                        ExecutionTimeMs = totalExecutionTime,
                        MemoryKb = totalMemory,
                        IsSuccess = allPassed,
                        Judge0Token = responseJudge0Token, // Token mới từ Judge0 (truncated)
                        TestCaseResults = testCaseResults.OrderBy(t => t.OrderIdx).ToList(),
                        TotalTestCases = totalPublicTestCases > 0 ? totalPublicTestCases : totalAllTestCases,
                        PassedTestCases = totalPublicTestCases > 0 ? passedPublicTestCases : passedAllTestCases
                    };
                    
                    return ApiResponse<StuCodeSubmissionDto>.Success(response, allPassed 
                        ? "Code đã pass tất cả test cases (không lưu submission mới vì đã có submission pass trước đó)" 
                        : "Code chưa pass tất cả test cases (không lưu submission mới vì đã có submission pass trước đó)");
                }

                // Xóa các submission cũ của user cho lesson part code này (chỉ giữ lại submission gần nhất)
                var oldSubmissions = await _repoStuCodeSubmission.Query()
                    .Where(x => x.UserId == userId 
                        && x.LessonPartCodeId == request.LessonPartCodeId 
                        && x.Language == request.Language)
                    .ToListAsync(cancellationToken);

                if (oldSubmissions.Any())
                {
                    await _repoStuCodeSubmission.RemoveRangeAsync(oldSubmissions, cancellationToken);
                    // Ensure deletion is committed before adding new submission
                    await _repoStuCodeSubmission.SaveChangesAsync(cancellationToken);
                }

                // Lưu kết quả submission mới
                // Truncate Judge0Token to fit 100 character limit (database constraint)
                var judge0TokenValue = string.Join(",", tokens);
                if (judge0TokenValue.Length > 100)
                {
                    judge0TokenValue = judge0TokenValue.Substring(0, 100);
                }
                
                var codeSubmission = new Stu_CodeSubmission
                {
                    LessonPartCodeId = request.LessonPartCodeId,
                    UserId = userId,
                    Language = request.Language,
                    SourceCode = request.SourceCode ?? string.Empty,
                    Stdout = firstError,
                    Stderr = firstStderr,
                    CompileOutput = firstCompileOutput,
                    ExitCode = firstExitCode,
                    ExecutionTimeMs = totalExecutionTime,
                    MemoryKb = totalMemory,
                    IsSuccess = allPassed,
                    Judge0Token = judge0TokenValue,
                    CreateDTime = DateTime.UtcNow,
                    CreateBy = userId,
                    FlagActive = true
                };

                var savedSubmission = await _repoStuCodeSubmission.AddAsync(codeSubmission, cancellationToken);

                // Map response với AutoMapper
                var responseNew = _mapper.Map<StuCodeSubmissionDto>(savedSubmission);
                responseNew.TestCaseResults = testCaseResults.OrderBy(t => t.OrderIdx).ToList();
                responseNew.TotalTestCases = totalAllTestCases;
                responseNew.PassedTestCases = passedAllTestCases;

                return ApiResponse<StuCodeSubmissionDto>.Success(responseNew, allPassed ? "Code đã pass tất cả test cases" : "Code chưa pass tất cả test cases");
            }
            catch (Exception ex)
            {
                return ApiResponse<StuCodeSubmissionDto>.Error($"Lỗi gửi code: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<StuCodeSubmissionDto>> RunCodeAsync(StuCodeSubmissionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Người dùng chưa đăng nhập", 401);
                }

                // Load lesson part code để lấy thông tin về time limit, memory limit và language
                var lessonPartCode = await _repoLessonPartCode.Query()
                    .Where(x => x.LessonPartCodeId == request.LessonPartCodeId && x.LanguageCode == request.Language)
                    .Include(x => x.Language)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lessonPartCode == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Lesson part code không tồn tại", 404);
                }

                // Kiểm tra SourceCode không rỗng
                if (string.IsNullOrWhiteSpace(request.SourceCode))
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Source code không được để trống", 400);
                }

                // Kiểm tra Judge0LanguageId
                if (!lessonPartCode.Language?.Judge0LanguageId.HasValue ?? true)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error($"Ngôn ngữ {request.Language} chưa được cấu hình với Judge0", 400);
                }

                // Load tất cả test cases cho lesson part này
                var testCases = await _repoLessonPartCodeTestCase.Query()
                    .Where(x => x.LessonPartId == lessonPartCode.LessonPartId && x.IsSample == true)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);

                if (!testCases.Any())
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không có test case nào cho bài tập này", 400);
                }

                // Tạo batch request cho Judge0
                var judge0Submissions = new List<Judge0SubmissionItem>();
                foreach (var testCase in testCases)
                {
                    try
                    {
                        // Decode base64 input và expected output
                        string input, expectedOutput;
                        try
                        {
                            input = !string.IsNullOrEmpty(testCase.Input) 
                                ? System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(testCase.Input))
                                : string.Empty;
                            expectedOutput = !string.IsNullOrEmpty(testCase.ExpectedOutput)
                                ? System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(testCase.ExpectedOutput))
                                : string.Empty;
                        }
                        catch
                        {
                            // Nếu không decode được, giữ nguyên
                            input = testCase.Input ?? string.Empty;
                            expectedOutput = testCase.ExpectedOutput ?? string.Empty;
                        }

                        // Encode lại thành base64 cho Judge0
                        var inputBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(input));
                        var expectedOutputBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(expectedOutput));
                        var sourceCodeBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(request.SourceCode));

                        // Đảm bảo LanguageId hợp lệ
                        if (!lessonPartCode.Language!.Judge0LanguageId.HasValue)
                        {
                            continue; // Bỏ qua test case này nếu languageId không hợp lệ
                        }

                        judge0Submissions.Add(new Judge0SubmissionItem
                        {
                            LanguageId = lessonPartCode.Language!.Judge0LanguageId!.Value,
                            SourceCode = sourceCodeBase64,
                            Stdin = inputBase64,
                            ExpectedOutput = expectedOutputBase64
                        });
                    }
                    catch
                    {
                        // Log lỗi nhưng tiếp tục với test case tiếp theo
                        continue;
                    }
                }

                // Kiểm tra có ít nhất 1 submission hợp lệ
                if (!judge0Submissions.Any())
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không thể tạo submission hợp lệ cho Judge0. Vui lòng kiểm tra lại test cases và cấu hình ngôn ngữ", 400);
                }

                // Kiểm tra lại và lọc các submission hợp lệ (có LanguageId > 0 và SourceCode)
                var validSubmissions = judge0Submissions
                    .Where(s => s.LanguageId > 0 && !string.IsNullOrWhiteSpace(s.SourceCode))
                    .ToList();

                if (!validSubmissions.Any())
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không thể tạo submission hợp lệ cho Judge0. Vui lòng kiểm tra lại test cases và cấu hình ngôn ngữ", 400);
                }

                var batchRequest = new Judge0BatchRequest
                {
                    Submissions = validSubmissions
                };

                // Submit batch đến Judge0
                var batchResponse = await _judge0Service.SubmitBatchAsync(batchRequest, cancellationToken);
                if (!batchResponse.IsSuccess || batchResponse.Data == null)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error($"Lỗi khi submit code đến Judge0: {batchResponse.Message}", batchResponse.StatusCode);
                }

                var tokens = batchResponse.Data.Submissions.Select(s => s.Token).ToList();

                // Poll kết quả từ Judge0 (có thể cần retry nhiều lần)
                List<Judge0SubmissionResult>? results = null;
                var maxRetries = 10;
                var retryDelay = 1000; // 1 second

                for (int i = 0; i < maxRetries; i++)
                {
                    await Task.Delay(retryDelay, cancellationToken);
                    var resultsResponse = await _judge0Service.GetSubmissionsByTokensAsync(tokens, null, true, cancellationToken);
                    if (resultsResponse.IsSuccess && resultsResponse.Data != null)
                    {
                        results = resultsResponse.Data;
                        // Kiểm tra xem tất cả submissions đã hoàn thành chưa (status không phải "In Queue" hoặc "Processing")
                        var allCompleted = results.All(r =>
                        {
                            if (r.Status is System.Text.Json.JsonElement statusElement)
                            {
                                if (statusElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                                {
                                    if (statusElement.TryGetProperty("id", out var idElement))
                                    {
                                        var statusId = idElement.GetInt32();
                                        // Status 1 = In Queue, 2 = Processing
                                        return statusId != 1 && statusId != 2;
                                    }
                                }
                            }
                            return true; // Nếu không có status, coi như đã hoàn thành
                        });

                        if (allCompleted)
                        {
                            break;
                        }
                    }
                }

                if (results == null || results.Count == 0)
                {
                    return ApiResponse<StuCodeSubmissionDto>.Error("Không thể lấy kết quả từ Judge0", 500);
                }

                // Tính toán kết quả: so sánh output với expected output
                var allPassed = true;
                var totalExecutionTime = 0;
                var totalMemory = 0;
                var firstError = string.Empty;
                var firstStderr = string.Empty;
                var firstCompileOutput = string.Empty;
                var firstExitCode = 0;
                var testCaseResults = new List<TestCaseResultDto>();
                
                // Đếm số lượng testcase public (IsSample = true) và tổng số testcase
                var totalPublicTestCases = testCases.Count(tc => tc.IsSample);
                var totalAllTestCases = testCases.Count;
                var passedPublicTestCases = 0;
                var passedAllTestCases = 0;

                for (int i = 0; i < results.Count && i < testCases.Count; i++)
                {
                    var result = results[i];
                    var testCase = testCases[i];

                    // Decode output từ base64
                    string? stdout = null;
                    string? stderr = null;
                    string? compileOutput = null;

                    if (!string.IsNullOrEmpty(result.Stdout))
                    {
                        try
                        {
                            stdout = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(result.Stdout));
                        }
                        catch
                        {
                            stdout = result.Stdout;
                        }
                    }

                    if (!string.IsNullOrEmpty(result.Stderr))
                    {
                        try
                        {
                            stderr = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(result.Stderr));
                        }
                        catch
                        {
                            stderr = result.Stderr;
                        }
                    }

                    if (!string.IsNullOrEmpty(result.CompileOutput))
                    {
                        try
                        {
                            compileOutput = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(result.CompileOutput));
                        }
                        catch
                        {
                            compileOutput = result.CompileOutput;
                        }
                    }

                    // Decode expected output và input
                    var expectedOutput = DecodeBase64ToUtf8(testCase.ExpectedOutput);
                    var input = DecodeBase64ToUtf8(testCase.Input);

                    // Kiểm tra status
                    int? statusId = null;
                    string? statusDescription = null;
                    if (result.Status is System.Text.Json.JsonElement statusElement)
                    {
                        if (statusElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                        {
                            if (statusElement.TryGetProperty("id", out var idElement))
                            {
                                statusId = idElement.GetInt32();
                            }
                            if (statusElement.TryGetProperty("description", out var descElement))
                            {
                                statusDescription = descElement.GetString();
                            }
                        }
                    }

                    // Status 3 = Accepted (success)
                    var testPassed = statusId == 3 && 
                        !string.IsNullOrEmpty(stdout) && 
                        stdout.Trim() == expectedOutput.Trim();

                    // Đếm tổng số testcase đã pass (cả public và private)
                    if (testPassed)
                    {
                        passedAllTestCases++;
                    }

                    if (!testPassed)
                    {
                        allPassed = false;
                        if (string.IsNullOrEmpty(firstError))
                        {
                            firstError = stdout ?? string.Empty;
                            firstStderr = stderr ?? string.Empty;
                            firstCompileOutput = compileOutput ?? string.Empty;
                            if (result.Extra != null && result.Extra.TryGetValue("exit_code", out var exitCodeElement))
                            {
                                if (exitCodeElement.ValueKind == System.Text.Json.JsonValueKind.Number)
                                {
                                    firstExitCode = exitCodeElement.GetInt32();
                                }
                            }
                        }
                    }

                    // Lấy execution time và memory từ Extra
                    var executionTime = 0;
                    var memory = 0;
                    if (result.Extra != null)
                    {
                        if (result.Extra.TryGetValue("time", out var timeElement))
                        {
                            if (timeElement.ValueKind == System.Text.Json.JsonValueKind.String)
                            {
                                if (double.TryParse(timeElement.GetString(), out var timeSeconds))
                                {
                                    executionTime = (int)(timeSeconds * 1000); // Convert to milliseconds
                                    totalExecutionTime += executionTime;
                                }
                            }
                        }

                        if (result.Extra.TryGetValue("memory", out var memoryElement))
                        {
                            if (memoryElement.ValueKind == System.Text.Json.JsonValueKind.Number)
                            {
                                memory = memoryElement.GetInt32();
                                totalMemory = Math.Max(totalMemory, memory); // Get max memory in KB
                            }
                        }
                    }

                    if (testCase.IsSample && testPassed)
                    {
                        passedPublicTestCases++;
                    }

                    var errorMessage = string.Empty;
                    if (!testPassed)
                    {
                        if (!string.IsNullOrEmpty(compileOutput))
                        {
                            errorMessage = $"Compile Error: {compileOutput}";
                        }
                        else if (!string.IsNullOrEmpty(stderr))
                        {
                            errorMessage = $"Runtime Error: {stderr}";
                        }
                        else if (statusId.HasValue && statusId != 3)
                        {
                            errorMessage = statusDescription ?? $"Status Code: {statusId}";
                        }
                        else if (!string.IsNullOrEmpty(stdout) && stdout.Trim() != expectedOutput.Trim())
                        {
                            errorMessage = "Output không khớp với expected output";
                        }
                        else
                        {
                            errorMessage = "Test case failed";
                        }
                    }

                    var testCaseResultDto = new TestCaseResultDto
                    {
                        TestCaseId = testCase.TestCaseId,
                        OrderIdx = testCase.OrderIdx,
                        IsPassed = testPassed,
                        IsPublic = testCase.IsSample,
                        Input = testCase.IsSample ? input : null,
                        ExpectedOutput = testCase.IsSample ? expectedOutput : null,
                        ActualOutput = testCase.IsSample ? stdout : null,
                        ErrorMessage = testCase.IsSample
                            ? (string.IsNullOrEmpty(errorMessage) ? null : errorMessage)
                            : (testPassed ? null : (statusDescription ?? "Hidden test case failed"))
                    };

                    testCaseResults.Add(testCaseResultDto);
                }

                // Tạo response từ kết quả (KHÔNG lưu vào DB)
                var response = new StuCodeSubmissionDto
                {
                    CodeSubmissionId = 0, // Không có ID vì không lưu vào DB
                    LessonPartCodeId = request.LessonPartCodeId,
                    UserId = userId,
                    Language = request.Language,
                    SourceCode = request.SourceCode,
                    Stderr = firstStderr,
                    Stdout = firstError,
                    CompileOutput = firstCompileOutput,
                    ExitCode = firstExitCode,
                    ExecutionTimeMs = totalExecutionTime,
                    MemoryKb = totalMemory,
                    IsSuccess = allPassed,
                    Judge0Token = string.Join(",", tokens),
                    TestCaseResults = testCaseResults.OrderBy(t => t.OrderIdx).ToList(),
                    TotalTestCases = totalAllTestCases,
                    PassedTestCases = passedAllTestCases
                };

                return ApiResponse<StuCodeSubmissionDto>.Success(response, allPassed 
                    ? "Code đã pass tất cả test cases (chạy thử - không lưu lịch sử)" 
                    : "Code chưa pass tất cả test cases (chạy thử - không lưu lịch sử)");
            }
            catch (Exception ex)
            {
                return ApiResponse<StuCodeSubmissionDto>.Error($"Lỗi chạy thử code: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<List<StuCodeSubmissionDto>>> GetCodeSubmissionHistoryAsync(long lessonPartCodeId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Error("Người dùng chưa đăng nhập", 401);
                }

                // Load lesson part code để lấy thông tin và kiểm tra tồn tại
                var lessonPartCodeList = await _repoLessonPartCode.FindAsync(x => x.LessonPartCodeId == lessonPartCodeId, cancellationToken);
                var lessonPartCode = lessonPartCodeList?.FirstOrDefault();
                if (lessonPartCode == null)
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Error("Lesson part code không tồn tại", 404);
                }

                // Load lesson part để kiểm tra enrollment
                var lessonPart = await _repoLessonPart.GetByIdAsync(lessonPartCode.LessonPartId, cancellationToken);
                if (lessonPart == null)
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Error("Lesson part không tồn tại", 404);
                }

                var lesson = await _repoLesson.GetByIdAsync(lessonPart.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Error("Lesson không tồn tại", 404);
                }

                var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Error("Module không tồn tại", 404);
                }

                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Error("Vui lòng đăng ký khóa học để xem lịch sử", 403);
                }

                // Lấy test cases cho lesson part
                var testCases = await _repoLessonPartCodeTestCase.Query()
                    .Where(tc => tc.LessonPartId == lessonPartCode.LessonPartId)
                    .OrderBy(tc => tc.OrderIdx)
                    .ToListAsync(cancellationToken);

                var testCaseInfos = testCases.Select(tc => new LessonPartTestCaseInfo
                {
                    TestCase = tc,
                    DecodedInput = DecodeBase64ToUtf8(tc.Input),
                    DecodedExpectedOutput = DecodeBase64ToUtf8(tc.ExpectedOutput)
                }).ToList();

                // Lấy tất cả submissions của user cho lesson part code này, sắp xếp theo thời gian mới nhất
                var submissions = await _repoStuCodeSubmission.Query()
                    .Where(x => x.UserId == userId && x.LessonPartCodeId == lessonPartCodeId)
                    .OrderByDescending(x => x.CreateDTime)
                    .ToListAsync(cancellationToken);

                if (!submissions.Any())
                {
                    return ApiResponse<List<StuCodeSubmissionDto>>.Success(new List<StuCodeSubmissionDto>(), "Chưa có lịch sử submit code");
                }

                // Map submissions sang DTO
                var submissionDtos = new List<StuCodeSubmissionDto>();
                foreach (var submission in submissions)
                {
                    var dto = _mapper.Map<StuCodeSubmissionDto>(submission);
                    dto.SubmittedAt = submission.CreateDTime;

                    if (testCaseInfos.Any())
                    {
                        var (testCaseResults, passedCount) = await BuildTestCaseResultsForSubmissionAsync(submission, testCaseInfos, cancellationToken);
                        dto.TestCaseResults = testCaseResults;
                        dto.TotalTestCases = testCaseInfos.Count;
                        dto.PassedTestCases = passedCount;
                    }
                    else
                    {
                        dto.TestCaseResults = new List<TestCaseResultDto>();
                        dto.TotalTestCases = 0;
                        dto.PassedTestCases = 0;
                    }

                    submissionDtos.Add(dto);
                }

                return ApiResponse<List<StuCodeSubmissionDto>>.Success(submissionDtos, "Lấy lịch sử submit code thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<StuCodeSubmissionDto>>.Error($"Lỗi lấy lịch sử submit code: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<StuQuizHistorySummaryDto>> GetQuizResultHistoryAsync(long lessonPartId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _currentUser.GetUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Người dùng chưa đăng nhập", 401);
                }

                // Load lesson part để kiểm tra tồn tại và enrollment
                var lessonPart = await _repoLessonPart.GetByIdAsync(lessonPartId, cancellationToken);
                if (lessonPart == null)
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Lesson part không tồn tại", 404);
                }

                // Validate lesson part phải là Quiz type
                if (lessonPart.Type != Cor_LessonPart.LessonPartType.Quiz)
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Lesson part không phải là Quiz", 400);
                }

                var lesson = await _repoLesson.GetByIdAsync(lessonPart.LessonId, cancellationToken);
                if (lesson == null)
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Lesson không tồn tại", 404);
                }

                var module = await _repoCourseModule.GetByIdAsync(lesson.ModuleID, cancellationToken);
                if (module == null)
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Module không tồn tại", 404);
                }

                var courseId = module.CourseID;
                var isEnrolled = await _stuCourseEnrollmentService.IsUserEnrolledInCourseAsync(userId, courseId, cancellationToken);
                if (!isEnrolled)
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Vui lòng đăng ký khóa học để xem lịch sử", 403);
                }

                // Load tất cả các câu hỏi trong LessonPart này
                var allQuestions = await _repoLessonPartQuiz.Query()
                    .Where(x => x.LessonPartId == lessonPartId)
                    .Include(x => x.Options)
                    .OrderBy(x => x.OrderIdx)
                    .ToListAsync(cancellationToken);

                if (!allQuestions.Any())
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("LessonPart không có câu hỏi nào", 404);
                }

                // Lấy các quiz result IDs của tất cả câu hỏi
                var questionIds = allQuestions.Select(q => q.LessonPartQuizId).ToList();

                // Load quiz results của user cho tất cả câu hỏi này
                var quizResults = await _repoStuQuizResult.Query()
                    .Where(x => x.UserId == userId && questionIds.Contains(x.LessonPartQuizId))
                    .Include(x => x.SelectedOptions)
                    .ToListAsync(cancellationToken);

                if (!quizResults.Any())
                {
                    return ApiResponse<StuQuizHistorySummaryDto>.Error("Chưa có lịch sử làm bài quiz này", 404);
                }

                // Tạo response
                var questionHistories = new List<StuQuizResultHistoryDto>();
                var totalCorrect = 0;
                var submittedAt = quizResults.FirstOrDefault()?.CreateDTime;

                foreach (var question in allQuestions)
                {
                    var quizResult = quizResults.FirstOrDefault(x => x.LessonPartQuizId == question.LessonPartQuizId);
                    if (quizResult == null) continue;

                    // Lấy các option IDs mà user đã chọn
                    var selectedOptionIds = quizResult.SelectedOptions?.Select(x => x.OptionId).ToHashSet() ?? new HashSet<long>();

                    // Map options với thông tin về việc user đã chọn hay chưa
                    var optionDtos = question.Options?
                        .OrderBy(o => o.OrderIdx)
                        .Select(option =>
                        {
                            var isSelected = selectedOptionIds.Contains(option.OptionId);
                            return new StuQuizResultHistoryOptionDto
                            {
                                OptionId = option.OptionId,
                                OptionText = option.OptionText,
                                IsSelected = isSelected,
                                // Chỉ hiển thị IsCorrect khi user đã chọn option này
                                // Nếu user chọn đúng -> true, chọn sai -> false, không chọn -> null
                                IsCorrect = isSelected ? option.IsCorrect : null
                            };
                        }).ToList() ?? new List<StuQuizResultHistoryOptionDto>();

                    questionHistories.Add(new StuQuizResultHistoryDto
                    {
                        QuizResultId = quizResult.QuizResultId,
                        LessonPartQuizId = question.LessonPartQuizId,
                        QuestionText = question.QuestionText,
                        Explanation = question.Explanation,
                        AllowMultiple = question.AllowMultiple,
                        IsCorrect = quizResult.IsCorrect,
                        Options = optionDtos,
                        SubmittedAt = quizResult.CreateDTime
                    });

                    if (quizResult.IsCorrect)
                    {
                        totalCorrect++;
                    }
                }

                // Tính điểm
                var totalQuestions = allQuestions.Count;
                var scoreOutOf10 = totalQuestions > 0 ? Math.Round((double)totalCorrect / totalQuestions * 10, 2) : 0;
                var percentage = totalQuestions > 0 ? (double)totalCorrect / totalQuestions : 0;
                var isPassed = percentage >= 0.7;

                var summary = new StuQuizHistorySummaryDto
                {
                    LessonPartId = lessonPartId,
                    SubmittedAt = submittedAt,
                    Score = totalCorrect,
                    ScoreOutOf10 = scoreOutOf10,
                    TotalQuestions = totalQuestions,
                    IsPassed = isPassed,
                    Questions = questionHistories
                };

                return ApiResponse<StuQuizHistorySummaryDto>.Success(summary, "Lấy lịch sử quiz thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StuQuizHistorySummaryDto>.Error($"Lỗi lấy lịch sử quiz: {ex.Message}", 500);
            }
        }

        private static string DecodeBase64ToUtf8(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            try
            {
                return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value));
            }
            catch
            {
                return value;
            }
        }

        private async Task<(List<TestCaseResultDto> Results, int PassedCount)> BuildTestCaseResultsForSubmissionAsync(
            Stu_CodeSubmission submission,
            List<LessonPartTestCaseInfo> testCaseInfos,
            CancellationToken cancellationToken)
        {
            var results = new List<TestCaseResultDto>();
            if (!testCaseInfos.Any())
            {
                return (results, 0);
            }

            List<Judge0SubmissionResult>? judgeResults = null;
            if (!string.IsNullOrWhiteSpace(submission.Judge0Token))
            {
                var tokens = submission.Judge0Token
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(t => t.Trim())
                    .Where(t => !string.IsNullOrEmpty(t))
                    .ToList();

                if (tokens.Any())
                {
                    var judgeResponse = await _judge0Service.GetSubmissionsByTokensAsync(tokens, null, true, cancellationToken);
                    if (judgeResponse.IsSuccess && judgeResponse.Data != null)
                    {
                        judgeResults = judgeResponse.Data;
                    }
                }
            }

            var passedCount = 0;
            for (int i = 0; i < testCaseInfos.Count; i++)
            {
                var info = testCaseInfos[i];
                var testCase = info.TestCase;
                var judgeResult = judgeResults != null && i < judgeResults.Count ? judgeResults[i] : null;

                string? stdout = null;
                string? stderr = null;
                string? compileOutput = null;
                int? statusId = null;
                string? statusDescription = null;

                if (judgeResult != null)
                {
                    stdout = DecodeBase64ToUtf8(judgeResult.Stdout);
                    stderr = DecodeBase64ToUtf8(judgeResult.Stderr);
                    compileOutput = DecodeBase64ToUtf8(judgeResult.CompileOutput);
                    if (judgeResult.Status is System.Text.Json.JsonElement statusElement && statusElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                    {
                        if (statusElement.TryGetProperty("id", out var idElement))
                        {
                            statusId = idElement.GetInt32();
                        }
                        if (statusElement.TryGetProperty("description", out var descElement))
                        {
                            statusDescription = descElement.GetString();
                        }
                    }
                }

                bool testPassed;
                if (judgeResult != null)
                {
                    testPassed = statusId == 3 &&
                        !string.IsNullOrEmpty(stdout) &&
                        stdout.Trim() == info.DecodedExpectedOutput.Trim();
                }
                else
                {
                    testPassed = submission.IsSuccess;
                }

                if (testPassed)
                {
                    passedCount++;
                }

                string? errorMessage = null;
                if (!testPassed)
                {
                    if (!string.IsNullOrEmpty(compileOutput))
                    {
                        errorMessage = $"Compile Error: {compileOutput}";
                    }
                    else if (!string.IsNullOrEmpty(stderr))
                    {
                        errorMessage = $"Runtime Error: {stderr}";
                    }
                    else if (!string.IsNullOrEmpty(statusDescription))
                    {
                        errorMessage = statusDescription;
                    }
                    else
                    {
                        errorMessage = "Test case failed";
                    }
                }

                var dto = new TestCaseResultDto
                {
                    TestCaseId = testCase.TestCaseId,
                    OrderIdx = testCase.OrderIdx,
                    IsPassed = testPassed,
                    IsPublic = testCase.IsSample,
                    Input = testCase.IsSample ? info.DecodedInput : null,
                    ExpectedOutput = testCase.IsSample ? info.DecodedExpectedOutput : null,
                    ActualOutput = testCase.IsSample ? stdout : null,
                    ErrorMessage = testCase.IsSample
                        ? errorMessage
                        : (testPassed ? null : "Hidden test case failed")
                };

                results.Add(dto);
            }

            return (results.OrderBy(r => r.OrderIdx).ToList(), passedCount);
        }
    }
}