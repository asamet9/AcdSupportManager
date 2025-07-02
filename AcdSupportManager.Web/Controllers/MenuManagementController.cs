using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Web.Controllers;

[Authorize(Roles = "Admin")]
public class MenuManagementController : Controller
{
    private readonly IMenuService _menuService;
    private readonly ILogger<MenuManagementController> _logger;

    public MenuManagementController(IMenuService menuService, ILogger<MenuManagementController> logger)
    {
        _menuService = menuService;
        _logger = logger;
    }

    // GET: MenuManagement
    public async Task<IActionResult> Index()
    {
        try
        {
            var menus = await _menuService.GetAllMenusAsync();
            return View(menus);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching menus");
            TempData["ErrorMessage"] = "Error occurred while loading menus.";
            return View(new List<Menu>());
        }
    }

    // GET: MenuManagement/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var menu = await _menuService.GetMenuByIdAsync(id);
        if (menu == null)
        {
            return NotFound();
        }

        return View(menu);
    }

    // GET: MenuManagement/Settings
    public IActionResult Settings()
    {
        return View();
    }
} 
