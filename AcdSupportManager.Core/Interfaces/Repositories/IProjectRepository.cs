using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllAsync();
    Task<IEnumerable<Project>> GetActiveProjectsAsync();
    Task<Project?> GetByIdAsync(int id);
    Task<Project?> GetByNameAsync(string name);
    Task<IEnumerable<Project>> GetByUserIdAsync(int userId);
    Task<int> CreateAsync(Project project);
    Task<bool> UpdateAsync(Project project);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(string name);
} 