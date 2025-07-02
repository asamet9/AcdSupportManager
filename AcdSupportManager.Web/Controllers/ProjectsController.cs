using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Business.Interfaces;

namespace AcdSupportManager.Web.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;
    private readonly IFileManagementService _fileManagementService;

    public ProjectsController(IProjectService projectService, IFileManagementService fileManagementService)
    {
        _projectService = projectService;
        _fileManagementService = fileManagementService;
    }

    // API endpoint for loading projects in upload modal
    [HttpGet]
    public async Task<IActionResult> GetActiveProjects()
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Forbid();
        }

        var projects = await _projectService.GetActiveProjectsAsync();
        var projectList = projects.Select(p => new { id = p.Id, name = p.Name }).ToList();
        
        return Json(projectList);
    }

    // GET: /Projects
    public async Task<IActionResult> Index()
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        
        // Only Developer and Admin can access projects
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Forbid();
        }
        
        // Get active projects for the filter cards
        var activeProjects = await _projectService.GetActiveProjectsAsync();
        
        // Get all deploy files with project and user information
        var allFiles = await _fileManagementService.GetAllFilesWithDetailsAsync();
        
        var fileDtos = allFiles.Select(f => {
            return new DeployFileDto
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
            };
        }).OrderByDescending(f => f.UploadedAt).ToList();

        ViewBag.ActiveProjects = activeProjects;
        ViewBag.CanUpload = (userRole == "Developer" || userRole == "Admin");
        ViewBag.CanDelete = (userRole == "Admin");

        return View(fileDtos);
    }

    // GET: /Projects/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        
        // Only Developer and Admin can access projects
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Forbid();
        }

        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        var fileCount = await _projectService.GetProjectFileCountAsync(project.Id);
        var totalFileSize = await _projectService.GetProjectTotalFileSizeAsync(project.Id);
        
        var projectDto = new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            CreatedByUserId = project.CreatedByUserId,
            CreatedByUserName = project.CreatedByUser?.UserName,
            IsActive = project.IsActive,
            FileCount = fileCount,
            TotalFileSize = totalFileSize
        };

        return View(projectDto);
    }

    // GET: /Projects/Files/{id}
    public async Task<IActionResult> Files(int id)
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        
        // Only Developer and Admin can access project files
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Forbid();
        }

        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        var files = await _fileManagementService.GetProjectFilesAsync(id);
        var fileDtos = files.Select(f => new DeployFileDto
        {
            Id = f.Id,
            Version = f.Version,
            Notes = f.Notes,
            FilePath = f.FilePath,
            OriginalFileName = f.OriginalFileName,
            FileSizeInBytes = f.FileSizeInBytes,
            UploadedAt = f.UploadedAt,
            ProjectId = f.ProjectId,
            ProjectName = project.Name,
            UploadedByUserId = f.UploadedByUserId,
            UploadedByUserName = f.UploadedByUser?.UserName
        }).ToList();

        ViewBag.ProjectName = project.Name;
        ViewBag.ProjectId = project.Id;
        ViewBag.CanUpload = (userRole == "Developer" || userRole == "Admin");
        ViewBag.CanDelete = (userRole == "Admin");

        return View(fileDtos);
    }

    // GET: /Projects/Recent
    public async Task<IActionResult> Recent()
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        
        // Only Developer and Admin can access recent files
        if (userRole != "Developer" && userRole != "Admin")
        {
            return Forbid();
        }

        var recentFiles = await _fileManagementService.GetRecentFilesAsync(20);
        var fileDtos = recentFiles.Select(f => new DeployFileDto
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

        ViewBag.CanUpload = (userRole == "Developer" || userRole == "Admin");
        ViewBag.CanDelete = (userRole == "Admin");

        return View(fileDtos);
    }

    // GET: /Projects/MyFiles
    public async Task<IActionResult> MyFiles()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            return BadRequest("Invalid user ID");
        }

        var userFiles = await _fileManagementService.GetUserFilesAsync(userId);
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

        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        ViewBag.CanUpload = (userRole == "Developer" || userRole == "Admin");
        ViewBag.CanDelete = (userRole == "Admin");

        return View(fileDtos);
    }
} 