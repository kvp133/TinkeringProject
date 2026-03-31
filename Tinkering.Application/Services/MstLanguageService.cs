using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Repositories;
using AutoMapper;

namespace Tinkering.Application.Services
{
    public class MstLanguageService : IMstLanguageService
    {
        private readonly MstLanguageRepository _languageRepository;
        private readonly IJudge0Service _judge0Service;
        private readonly ILogger<MstLanguageService> _logger;
        private readonly IMapper _mapper;

        public MstLanguageService(
            MstLanguageRepository languageRepository,
            IJudge0Service judge0Service,
            ILogger<MstLanguageService> logger,
            IMapper mapper)
        {
            _languageRepository = languageRepository;
            _judge0Service = judge0Service;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<MstLanguageDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var languages = await _languageRepository.GetAllAsync(cancellationToken);
                var dtos = _mapper.Map<List<MstLanguageDto>>(languages);
                return ApiResponse<List<MstLanguageDto>>.Success(dtos, "Retrieved all languages successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all languages");
                return ApiResponse<List<MstLanguageDto>>.Error($"Error retrieving languages: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<List<MstLanguageDto>>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var languages = await _languageRepository.FindAsync(x => x.FlagActive, cancellationToken);
                var dtos = _mapper.Map<List<MstLanguageDto>>(languages);
                return ApiResponse<List<MstLanguageDto>>.Success(dtos, "Retrieved active languages successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active languages");
                return ApiResponse<List<MstLanguageDto>>.Error($"Error retrieving active languages: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstLanguageDto>> GetByIdAsync(string languageCode, CancellationToken cancellationToken = default)
        {
            try
            {
                var language = await _languageRepository.GetByIdAsync(languageCode, cancellationToken);
                if (language == null)
                {
                    return ApiResponse<MstLanguageDto>.Error($"Language with code '{languageCode}' not found", 404);
                }

                var dto = _mapper.Map<MstLanguageDto>(language);
                return ApiResponse<MstLanguageDto>.Success(dto, "Language retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving language with code {LanguageCode}", languageCode);
                return ApiResponse<MstLanguageDto>.Error($"Error retrieving language: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstLanguageDto>> CreateAsync(CreateMstLanguageRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var language = _mapper.Map<Mst_Language>(request);

                var createdLanguage = await _languageRepository.AddAsync(language, cancellationToken);
                var dto = _mapper.Map<MstLanguageDto>(createdLanguage);
                return ApiResponse<MstLanguageDto>.Success(dto, "Language created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating language");
                return ApiResponse<MstLanguageDto>.Error($"Error creating language: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<MstLanguageDto>> UpdateAsync(UpdateMstLanguageRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var existingLanguage = await _languageRepository.GetByIdAsync(request.LanguageCode, cancellationToken);
                if (existingLanguage == null)
                {
                    return ApiResponse<MstLanguageDto>.Error($"Language with code '{request.LanguageCode}' not found", 404);
                }

                _mapper.Map(request, existingLanguage);

                var updatedLanguage = await _languageRepository.UpdateAsync(existingLanguage, cancellationToken);
                var dto = _mapper.Map<MstLanguageDto>(updatedLanguage);
                return ApiResponse<MstLanguageDto>.Success(dto, "Language updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating language with code {LanguageCode}", request.LanguageCode);
                return ApiResponse<MstLanguageDto>.Error($"Error updating language: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse> DeleteAsync(string languageCode, CancellationToken cancellationToken = default)
        {
            try
            {
                var language = await _languageRepository.GetByIdAsync(languageCode, cancellationToken);
                if (language == null)
                {
                    return ApiResponse.Error($"Language with code '{languageCode}' not found", 404);
                }

                await _languageRepository.RemoveAsync(language, cancellationToken);
                return ApiResponse.Success("Language deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting language with code {LanguageCode}", languageCode);
                return ApiResponse.Error($"Error deleting language: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<PagedResult<MstLanguageDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var pagedResult = await _languageRepository.GetPagedAsync(request, null, cancellationToken);
                var dtos = _mapper.Map<List<MstLanguageDto>>(pagedResult.Data);
                
                var result = new PagedResult<MstLanguageDto>
                {
                    Data = dtos,
                    TotalCount = pagedResult.TotalCount,
                    PageNumber = pagedResult.PageNumber,
                    PageSize = pagedResult.PageSize
                };

                return ApiResponse<PagedResult<MstLanguageDto>>.Success(result, "Paged languages retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged languages");
                return ApiResponse<PagedResult<MstLanguageDto>>.Error($"Error retrieving paged languages: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<List<MstLanguageDto>>> SyncFromJudge0Async(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Starting synchronization of languages from Judge0");

                // Get all languages from Judge0
                var judge0Response = await _judge0Service.GetAllLanguagesAsync(cancellationToken);
                if (!judge0Response.IsSuccess)
                {
                    _logger.LogError("Failed to fetch languages from Judge0: {Error}", judge0Response.Message);
                    return ApiResponse<List<MstLanguageDto>>.Error($"Failed to fetch languages from Judge0: {judge0Response.Message}", judge0Response.StatusCode);
                }

                var judge0Languages = judge0Response.Data ?? new List<Judge0Language>();
                _logger.LogInformation("Retrieved {Count} languages from Judge0", judge0Languages.Count);

                // Get existing languages from database
                var existingLanguages = await _languageRepository.GetAllAsync(cancellationToken);
                var existingByJudge0Id = existingLanguages
                    .Where(x => x.Judge0LanguageId.HasValue)
                    .ToDictionary(x => x.Judge0LanguageId!.Value, x => x);
                var existingByCode = existingLanguages.ToDictionary(x => x.LanguageCode, x => x);

                var languagesToAdd = new List<Mst_Language>();
                var languagesToUpdate = new List<Mst_Language>();
                var synchronizedLanguages = new List<MstLanguageDto>();

                foreach (var judge0Lang in judge0Languages)
                {
                    // Skip archived languages
                    if (judge0Lang.IsArchived == true)
                    {
                        _logger.LogDebug("Skipping archived language: {Name} (ID: {Id})", judge0Lang.Name, judge0Lang.Id);
                        continue;
                    }

                    // Generate language code from name (convert to lowercase, replace spaces with underscores)
                    var languageCode = GenerateLanguageCode(judge0Lang.Name);

                    // Check if language already exists by Judge0 ID
                    if (existingByJudge0Id.TryGetValue(judge0Lang.Id, out var existingByJudge0))
                    {
                        // Update existing language if name has changed
                        if (existingByJudge0.Name != judge0Lang.Name)
                        {
                            existingByJudge0.Name = judge0Lang.Name;
                            existingByJudge0.LogUpdDTime = DateTime.UtcNow;
                            existingByJudge0.LogUpdBy = "SYSTEM_SYNC";
                            languagesToUpdate.Add(existingByJudge0);
                            _logger.LogDebug("Updated language: {Name} (ID: {Id})", judge0Lang.Name, judge0Lang.Id);
                        }
                        synchronizedLanguages.Add(_mapper.Map<MstLanguageDto>(existingByJudge0));
                    }
                    // Check if language exists by code but doesn't have Judge0 ID
                    else if (existingByCode.TryGetValue(languageCode, out var existingByLanguageCode))
                    {
                        // Update with Judge0 ID
                        existingByLanguageCode.Judge0LanguageId = judge0Lang.Id;
                        existingByLanguageCode.Name = judge0Lang.Name;
                        existingByLanguageCode.LogUpdDTime = DateTime.UtcNow;
                        existingByLanguageCode.LogUpdBy = "SYSTEM_SYNC";
                        languagesToUpdate.Add(existingByLanguageCode);
                        _logger.LogDebug("Updated existing language with Judge0 ID: {Name} (ID: {Id})", judge0Lang.Name, judge0Lang.Id);
                        synchronizedLanguages.Add(_mapper.Map<MstLanguageDto>(existingByLanguageCode));
                    }
                    else
                    {
                        // Create new language
                        var newLanguage = new Mst_Language
                        {
                            LanguageCode = languageCode,
                            Name = judge0Lang.Name,
                            Judge0LanguageId = judge0Lang.Id,
                            CreateBy = "SYSTEM_SYNC",
                            CreateDTime = DateTime.UtcNow,
                            FlagActive = true
                        };
                        languagesToAdd.Add(newLanguage);
                        _logger.LogDebug("Added new language: {Name} (ID: {Id})", judge0Lang.Name, judge0Lang.Id);
                    }
                }

                // Perform batch operations
                if (languagesToAdd.Any())
                {
                    await _languageRepository.AddRangeAsync(languagesToAdd, cancellationToken);
                    _logger.LogInformation("Added {Count} new languages", languagesToAdd.Count);
                    
                    // Add new languages to synchronized list
                    synchronizedLanguages.AddRange(_mapper.Map<List<MstLanguageDto>>(languagesToAdd));
                }

                if (languagesToUpdate.Any())
                {
                    await _languageRepository.UpdateRangeAsync(languagesToUpdate, cancellationToken);
                    _logger.LogInformation("Updated {Count} existing languages", languagesToUpdate.Count);
                }

                _logger.LogInformation("Language synchronization completed successfully. Total synchronized: {Count}", synchronizedLanguages.Count);
                return ApiResponse<List<MstLanguageDto>>.Success(synchronizedLanguages, $"Successfully synchronized {synchronizedLanguages.Count} languages from Judge0");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error synchronizing languages from Judge0");
                return ApiResponse<List<MstLanguageDto>>.Error($"Error synchronizing languages: {ex.Message}", 500);
            }
        }

        private static string GenerateLanguageCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "unknown";

            // Convert to lowercase and replace spaces/special characters with underscores
            var code = name.ToLowerInvariant()
                .Replace(" ", "_")
                .Replace("-", "_")
                .Replace("+", "plus")
                .Replace("#", "sharp")
                .Replace("++", "pp");

            // Remove any remaining special characters
            code = new string(code.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            
            // Ensure it doesn't start with a number
            if (char.IsDigit(code[0]))
            {
                code = "lang_" + code;
            }

            return code;
        }

    }
}
