using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;

public interface IMenuRepository
{
    Task<IEnumerable<Menu>> GetAllAsync();
    Task<IEnumerable<Menu>> GetByRoleAsync(string role);
    Task<IEnumerable<Menu>> GetActiveMenusAsync();
    Task<Menu?> GetByIdAsync(int id);
    Task<int> CreateAsync(Menu menu);
    Task<bool> UpdateAsync(Menu menu);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Menu>> GetParentMenusAsync();
    Task<IEnumerable<Menu>> GetChildMenusAsync(int parentId);
} 