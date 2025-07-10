using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Web.Controllers;

[Authorize(Roles = "Admin")]
public class ProjectManagementController : Controller
{
    private readonly IProjectService _projectService;

    public ProjectManagementController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    // GET: /ProjectManagement
    public async Task<IActionResult> Index()
    {
        var projects = await _projectService.GetAllProjectsAsync();
        return View(projects);
    }

    // GET: /ProjectManagement/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /ProjectManagement/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        if (!ModelState.IsValid)
        {
            return View(project);
        }

        try
        {
            // Get current user ID
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                TempData["ErrorMessage"] = "User not found";
                return View(project);
            }

            project.CreatedByUserId = int.Parse(userIdClaim.Value);
            project.CreatedAt = DateTime.UtcNow;
            project.IsActive = true;

            await _projectService.CreateProjectAsync(project);
            TempData["SuccessMessage"] = $"Project '{project.Name}' created successfully";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Name", ex.Message);
            return View(project);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error creating project: {ex.Message}";
            return View(project);
        }
    }

    // GET: /ProjectManagement/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }

    // POST: /ProjectManagement/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project project)
    {
        if (id != project.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(project);
        }

        try
        {
            await _projectService.UpdateProjectAsync(project);
            TempData["SuccessMessage"] = $"Project '{project.Name}' updated successfully";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Name", ex.Message);
            return View(project);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error updating project: {ex.Message}";
            return View(project);
        }
    }

    // POST: /ProjectManagement/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                TempData["ErrorMessage"] = "Project not found";
                return RedirectToAction(nameof(Index));
            }

            await _projectService.DeleteProjectAsync(id);
            TempData["SuccessMessage"] = $"Project '{project.Name}' deactivated successfully";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting project: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /ProjectManagement/Activate/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                TempData["ErrorMessage"] = "Project not found";
                return RedirectToAction(nameof(Index));
            }

            project.IsActive = true;
            await _projectService.UpdateProjectAsync(project);
            TempData["SuccessMessage"] = $"Project '{project.Name}' activated successfully";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error activating project: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /ProjectManagement/CheckProjectName
    [HttpGet]
    public async Task<IActionResult> CheckProjectName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Json(new { available = true, status = "available" });
        }

        var project = await _projectService.GetProjectByNameAsync(name);
        
        if (project == null)
        {
            return Json(new { available = true, status = "available" });
        }
        
        if (project.IsActive)
        {
            return Json(new { available = false, status = "active" });
        }
        else
        {
            return Json(new { available = false, status = "inactive" });
        }
    }
} 