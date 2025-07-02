using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Business.Interfaces;

public interface IMenuService
{
    Task<IEnumerable<MenuDto>> GetMenusByRoleAsync(string role);
    Task<IEnumerable<MenuDto>> GetAllMenusAsync();
    Task<MenuDto?> GetMenuByIdAsync(int id);
    Task<MenuDto> CreateMenuAsync(MenuDto menuDto);
    Task<bool> UpdateMenuAsync(MenuDto menuDto);
    Task<bool> DeleteMenuAsync(int id);
} 