using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.Business.Interfaces;

namespace AcdSupportManager.Business.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;

    public MenuService(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public async Task<IEnumerable<MenuDto>> GetMenusByRoleAsync(string role)
    {
        var menus = await GetHierarchicalMenusAsync(role);
        return ConvertToMenuDtos(menus);
    }

    public async Task<IEnumerable<MenuDto>> GetAllMenusAsync()
    {
        var menus = await _menuRepository.GetAllAsync(); // Tüm menüler (aktif+inaktif)
        return menus.Select(ConvertToMenuDto);
    }

    public async Task<MenuDto?> GetMenuByIdAsync(int id)
    {
        var menu = await _menuRepository.GetByIdAsync(id);
        return menu == null ? null : ConvertToMenuDto(menu);
    }

    public async Task<MenuDto> CreateMenuAsync(MenuDto menuDto)
    {
        var menu = ConvertToMenu(menuDto);
        var menuId = await _menuRepository.CreateAsync(menu);
        menu.Id = menuId;
        return ConvertToMenuDto(menu);
    }

    public async Task<bool> UpdateMenuAsync(MenuDto menuDto)
    {
        var menu = ConvertToMenu(menuDto);
        return await _menuRepository.UpdateAsync(menu);
    }

    public async Task<bool> DeleteMenuAsync(int id)
    {
        return await _menuRepository.DeleteAsync(id);
    }

    // Existing methods for backward compatibility and internal use
    public async Task<IEnumerable<Menu>> GetHierarchicalMenusAsync(string role)
    {
        var allMenus = await _menuRepository.GetByRoleAsync(role);
        var menuList = allMenus.ToList();
        
        // Create a dictionary for quick lookup
        var menuDict = menuList.ToDictionary(m => m.Id, m => m);
        
        // Build the hierarchy
        var rootMenus = new List<Menu>();
        
        foreach (var menu in menuList)
        {
            if (menu.ParentId.HasValue && menuDict.TryGetValue(menu.ParentId.Value, out var parent))
            {
                // This is a child menu
                parent.Children.Add(menu);
                menu.Parent = parent;
            }
            else
            {
                // This is a root menu
                rootMenus.Add(menu);
            }
        }
        
        return rootMenus.OrderBy(m => m.Order).ThenBy(m => m.Name);
    }

    public async Task<bool> HasAccessToMenuAsync(string role, int menuId)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);
        if (menu == null || !menu.IsActive)
            return false;

        // Admin has access to everything
        if (role == "Admin")
            return true;

        // Check if the user's role matches the required role or if it's a User-level menu
        return menu.RequiredRole == role || menu.RequiredRole == "User";
    }

    public async Task<IEnumerable<Menu>> GetActiveMenusAsync()
    {
        return await _menuRepository.GetActiveMenusAsync();
    }

    // Helper methods for conversion
    private MenuDto ConvertToMenuDto(Menu menu)
    {
        return new MenuDto
        {
            Id = menu.Id,
            Name = menu.Name,
            Description = menu.Description,
            Icon = menu.Icon,
            Url = menu.Url,
            Controller = menu.Controller,
            Action = menu.Action,
            Order = menu.Order,
            IsActive = menu.IsActive,
            RequiredRole = menu.RequiredRole,
            MenuType = menu.MenuType,
            ParentId = menu.ParentId,
            Children = menu.Children.Select(ConvertToMenuDto).ToList()
        };
    }

    private IEnumerable<MenuDto> ConvertToMenuDtos(IEnumerable<Menu> menus)
    {
        return menus.Select(ConvertToMenuDto);
    }

    private Menu ConvertToMenu(MenuDto menuDto)
    {
        return new Menu
        {
            Id = menuDto.Id,
            Name = menuDto.Name,
            Description = menuDto.Description,
            Icon = menuDto.Icon,
            Url = menuDto.Url,
            Controller = menuDto.Controller,
            Action = menuDto.Action,
            Order = menuDto.Order,
            IsActive = menuDto.IsActive,
            RequiredRole = menuDto.RequiredRole,
            MenuType = menuDto.MenuType,
            ParentId = menuDto.ParentId
        };
    }
} 