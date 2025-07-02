using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AcdSupportManager.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Debug: Check user authentication and role
        ViewBag.IsAuthenticated = User.Identity?.IsAuthenticated ?? false;
        ViewBag.UserName = User.Identity?.Name ?? "Anonymous";
        ViewBag.UserRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "No Role";
        ViewBag.IsInDeveloperRole = User.IsInRole("Developer");
        ViewBag.IsInAdminRole = User.IsInRole("Admin");
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
} 