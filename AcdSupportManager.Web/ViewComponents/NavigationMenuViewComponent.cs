using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Web.ViewComponents;

public class NavigationMenuViewComponent : ViewComponent
{
    private readonly IMenuService _menuService;

    public NavigationMenuViewComponent(IMenuService menuService)
    {
        _menuService = menuService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!HttpContext.User.Identity!.IsAuthenticated)
        {
            return View("Default", new List<MenuDto>());
        }

        var userRole = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        var menus = await _menuService.GetMenusByRoleAsync(userRole);
        
        return View("Default", menus.ToList());
    }
} 