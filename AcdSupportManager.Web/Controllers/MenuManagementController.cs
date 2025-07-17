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
            return View(new List<MenuDto>());
        }
    }

    // GET: MenuManagement/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var menu = await _menuService.GetMenuByIdAsync(id);
            if (menu == null)
            {
                TempData["ErrorMessage"] = "Menu not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(menu);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching menu details for ID: {MenuId}", id);
            TempData["ErrorMessage"] = "Error occurred while loading menu details.";
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: MenuManagement/Create
    public async Task<IActionResult> Create()
    {
        try
        {
            var model = new MenuDto();
            
            // Get parent menus for dropdown
            var allMenus = await _menuService.GetAllMenusAsync();
            ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null).ToList();
            ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
            ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading create menu page");
            TempData["ErrorMessage"] = "Error occurred while loading the page.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: MenuManagement/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MenuDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var allMenus = await _menuService.GetAllMenusAsync();
                ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null).ToList();
                ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
                ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };
                return View(model);
            }

            var createdMenu = await _menuService.CreateMenuAsync(model);
            TempData["SuccessMessage"] = $"Menu '{createdMenu.Name}' created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating menu");
            TempData["ErrorMessage"] = "Error occurred while creating menu.";
            
            var allMenus = await _menuService.GetAllMenusAsync();
            ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null).ToList();
            ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
            ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };
            return View(model);
        }
    }

    // GET: MenuManagement/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var menu = await _menuService.GetMenuByIdAsync(id);
            if (menu == null)
            {
                TempData["ErrorMessage"] = "Menu not found.";
                return RedirectToAction(nameof(Index));
            }

            // Get parent menus for dropdown (excluding current menu and its children)
            var allMenus = await _menuService.GetAllMenusAsync();
            ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null && m.Id != id).ToList();
            ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
            ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };

            return View(menu);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading edit menu page for ID: {MenuId}", id);
            TempData["ErrorMessage"] = "Error occurred while loading the page.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: MenuManagement/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MenuDto model)
    {
        if (id != model.Id)
        {
            TempData["ErrorMessage"] = "Invalid menu ID.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            if (!ModelState.IsValid)
            {
                var allMenus = await _menuService.GetAllMenusAsync();
                ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null && m.Id != id).ToList();
                ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
                ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };
                return View(model);
            }

            model.Url = "/" + model.Controller + "/" + model.Action;

            var success = await _menuService.UpdateMenuAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Menu updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update menu.";
                var allMenus = await _menuService.GetAllMenusAsync();
                ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null && m.Id != id).ToList();
                ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
                ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };
                return View(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating menu with ID: {MenuId}", id);
            TempData["ErrorMessage"] = "Error occurred while updating menu.";
            
            var allMenus = await _menuService.GetAllMenusAsync();
            ViewBag.ParentMenus = allMenus.Where(m => m.ParentId == null && m.Id != id).ToList();
            ViewBag.AvailableRoles = new[] { "User", "Developer", "Admin" };
            ViewBag.MenuTypes = new[] { "Navigation", "Action", "Link" };
            return View(model);
        }
    }

    // POST: MenuManagement/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var menu = await _menuService.GetMenuByIdAsync(id);
            if (menu == null)
            {
                TempData["ErrorMessage"] = "Menu not found.";
                return RedirectToAction(nameof(Index));
            }

            // Check if menu has children
            if (menu.HasChildren)
            {
                TempData["ErrorMessage"] = "Cannot delete menu that has sub-menus. Delete sub-menus first.";
                return RedirectToAction(nameof(Index));
            }

            var success = await _menuService.DeleteMenuAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"Menu '{menu.Name}' deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete menu.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting menu with ID: {MenuId}", id);
            TempData["ErrorMessage"] = "Error occurred while deleting menu.";
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: MenuManagement/Settings
    public IActionResult Settings()
    {
        return View();
    }

    // GET: MenuManagement/GetParentMenus
    [HttpGet]
    public async Task<IActionResult> GetParentMenus()
    {
        try
        {
            var allMenus = await _menuService.GetAllMenusAsync();
            var parentMenus = allMenus.Where(m => m.ParentId == null)
                                    .Select(m => new { id = m.Id, name = m.Name })
                                    .ToList();
            return Json(parentMenus);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching parent menus");
            return Json(new List<object>());
        }
    }
} 
