using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Business.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<IEnumerable<Project>> GetActiveProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int id);
    Task<Project?> GetProjectByNameAsync(string name);
    Task<IEnumerable<Project>> GetUserProjectsAsync(int userId);
    Task<Project> CreateProjectAsync(Project project);
    Task<bool> UpdateProjectAsync(Project project);
    Task<bool> DeleteProjectAsync(int id);
    Task<bool> ProjectExistsAsync(string name);
    Task<int> GetProjectFileCountAsync(int projectId);
    Task<long> GetProjectTotalFileSizeAsync(int projectId);
} 