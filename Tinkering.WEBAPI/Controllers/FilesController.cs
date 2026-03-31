using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Services;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IWebHostEnvironment _environment;

        public FilesController(IFileService fileService, ICurrentUserService currentUserService, IWebHostEnvironment environment)
        {
            _fileService = fileService;
            _currentUserService = currentUserService;
            _environment = environment;
        }

        [HttpPost]
        [Authorize]
        [RequestSizeLimit(104857600)] // 100MB
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Sys_File>> Upload([FromForm] global::Tinkering.Application.Models.DTO.UploadFileRequest request, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            if (request.File == null || request.File.Length == 0) return BadRequest("File không hợp lệ");

            var saved = await _fileService.UploadAsync(request.File, userId, request.IsPrivate, request.Description, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = saved.FileId }, saved);
        }

        [HttpGet("{id:long}")]
        [Authorize]
        public async Task<ActionResult<Sys_File>> Get([FromRoute] long id, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var file = await _fileService.GetAsync(id, userId, true, cancellationToken);
            if (file == null) return NotFound();

            return Ok(file);
        }

        [HttpGet("{id:long}/download")]
        [Authorize]
        public async Task<IActionResult> Download([FromRoute] long id, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var file = await _fileService.GetAsync(id, userId, true, cancellationToken);
            if (file == null) return NotFound();

            if (!file.IsPrivate && !string.IsNullOrEmpty(file.Url))
            {
                return Redirect(file.Url);
            }

            var absolutePath = Path.Combine(_environment.ContentRootPath, file.StoragePath);
            if (!System.IO.File.Exists(absolutePath)) return NotFound();

            var stream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return File(stream, file.ContentType, file.OriginalFileName);
        }

        [HttpDelete("{id:long}")]
        [Authorize]
        public async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken = default)
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var ok = await _fileService.DeleteAsync(id, userId, cancellationToken);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}


