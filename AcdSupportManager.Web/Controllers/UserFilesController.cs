using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Business.Interfaces;

namespace AcdSupportManager.Web.Controllers;

[Authorize]
public class UserFilesController : Controller
{
    private readonly IFileManagementService _fileManagementService;

    public UserFilesController(IFileManagementService fileManagementService)
    {
        _fileManagementService = fileManagementService;
    }

    // GET: /UserFiles or /UserFiles/Index
    public async Task<IActionResult> Index()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return BadRequest("Invalid user ID");
        }

        var userFiles = (await _fileManagementService.GetUserFilesAsync(userId))
            .Where(f => f.Project != null && f.Project.IsActive)
            .ToList();
        var fileDtos = userFiles.Select(f => new DeployFileDto
        {
            Id = f.Id,
            Version = f.Version,
            Notes = f.Notes,
            FilePath = f.FilePath,
            OriginalFileName = f.OriginalFileName,
            FileSizeInBytes = f.FileSizeInBytes,
            UploadedAt = f.UploadedAt,
            ProjectId = f.ProjectId,
            ProjectName = f.Project?.Name,
            UploadedByUserId = f.UploadedByUserId,
            UploadedByUserName = f.UploadedByUser?.UserName
        }).ToList();

        ViewBag.CanUpload = false;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        ViewBag.CanDelete = (userRole == "Admin");

        return View("~/Views/Projects/MyFiles.cshtml", fileDtos);
    }
} 