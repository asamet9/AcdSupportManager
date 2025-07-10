using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.IO.Compression;
using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Business.Validation;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Core.Configuration;

namespace AcdSupportManager.Web.Controllers;

[Authorize]
[Route("[controller]")]
public class DeploymentController : Controller
{
    private readonly IFileManagementService _fileManagementService;
    private readonly IProjectService _projectService;
    private readonly UploadFileDtoValidator _validator;
    private readonly FileUploadSettings _fileUploadSettings;

    public DeploymentController(
        IFileManagementService fileManagementService,
        IProjectService projectService,
        IOptions<FileUploadSettings> fileUploadSettings)
    {
        _fileManagementService = fileManagementService;
        _projectService = projectService;
        _validator = new UploadFileDtoValidator();
        _fileUploadSettings = fileUploadSettings.Value;
    }

    // GET: /Deployment/Upload
    [HttpGet("Upload")]
    public async Task<IActionResult> Upload()
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        
        // Only Developer and Admin can upload files
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Forbid();
        }

        var projects = await _projectService.GetActiveProjectsAsync();
        var uploadDto = new UploadFileDto
        {
            AvailableProjects = projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            }).ToList()
        };

        return View(uploadDto);
    }

    // POST: /Deployment/Upload - For single file upload from modal
    [HttpPost("Upload")]
    [RequestSizeLimit(524288000)] // 500MB
    public async Task<IActionResult> UploadFile()
    {
        // Get parameters from form
        var projectIdStr = Request.Form["ProjectId"].FirstOrDefault();
        var notes = Request.Form["Notes"].FirstOrDefault();
        
        // Get file from form
        IFormFile? file = null;
        if (Request.Form.Files.Count > 0)
        {
            file = Request.Form.Files[0]; // Get first file
        }

        // Get user role and ID
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Json(new { success = false, message = "Access denied. Only developers and admins can upload files." });
        }

        if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
        {
            return Json(new { success = false, message = "Invalid user session." });
        }

        // Parse and validate project ID
        if (!int.TryParse(projectIdStr, out int projectId) || projectId <= 0)
        {
            return Json(new { success = false, message = "Invalid project selected." });
        }

        // Validate file
        if (file == null || file.Length == 0)
        {
            return Json(new { success = false, message = "No file provided." });
        }

        try
        {
            // Validate file size
            if (file.Length > _fileUploadSettings.MaxFileSizeBytes)
            {
                return Json(new { 
                    success = false, 
                    message = $"File size exceeds maximum allowed size of {_fileUploadSettings.MaxFileSizeBytes / (1024 * 1024)} MB." 
                });
            }

            // Validate file extension
            var fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(fileExtension) || !_fileUploadSettings.AllowedExtensions.Contains(fileExtension))
            {
                return Json(new { 
                    success = false, 
                    message = $"File type not allowed. Allowed types: {string.Join(", ", _fileUploadSettings.AllowedExtensions)}" 
                });
            }

            // Check if project exists
            var project = await _projectService.GetProjectByIdAsync(projectId);
            if (project == null)
            {
                return Json(new { success = false, message = "Selected project not found." });
            }

            // Generate simple timestamp version
            var now = DateTime.Now;
            var dateStr = now.ToString("yyyyMMdd");
            var timeStr = now.ToString("HHmmss");
            var version = $"{dateStr}_{timeStr}";

            // Upload file
            var deployFile = await _fileManagementService.UploadFileAsync(file, projectId, userId, version, notes);

            return Json(new { 
                success = true, 
                message = "File uploaded successfully!",
                fileId = deployFile.Id,
                fileName = deployFile.OriginalFileName
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
        {
            return Json(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Upload failed: {ex.Message}" });
        }
    }

    // GET: /Deployment/Download/{fileId}
    [HttpGet("Download/{fileId:int}")]
    public async Task<IActionResult> Download(int fileId)
    {
        try
        {
            var (fileStream, fileName, contentType) = await _fileManagementService.DownloadFileAsync(fileId);
            
            return File(fileStream, contentType, fileName);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Download failed: {ex.Message}");
        }
    }

    // DELETE or POST: /Deployment/Delete/{fileId}
    [HttpPost("Delete/{fileId:int}")]
    [HttpDelete("Delete/{fileId:int}")]
    public async Task<IActionResult> Delete(int fileId)
    {
        // Check authorization
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        if (userRole != "Admin")
        {
            return Json(new { success = false, message = "Access denied. Only administrators can delete files." });
        }

        try
        {
            var result = await _fileManagementService.DeleteFileAsync(fileId);
            
            if (result)
            {
                return Json(new { success = true, message = "File deleted successfully." });
            }
            else
            {
                return Json(new { success = false, message = "File not found or could not be deleted." });
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Delete failed: {ex.Message}" });
        }
    }

    // GET: /Deployment/GetProjects - AJAX endpoint
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var projects = await _projectService.GetActiveProjectsAsync();
        var projectDtos = projects.Select(p => new
        {
            id = p.Id,
            name = p.Name,
            description = p.Description
        }).ToList();

        return Json(projectDtos);
    }
} 