using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.Business.Interfaces;

namespace AcdSupportManager.Business.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IDeployFileRepository _deployFileRepository;

    public ProjectService(IProjectRepository projectRepository, IDeployFileRepository deployFileRepository)
    {
        _projectRepository = projectRepository;
        _deployFileRepository = deployFileRepository;
    }

    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        return await _projectRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
    {
        return await _projectRepository.GetActiveProjectsAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _projectRepository.GetByIdAsync(id);
    }

    public async Task<Project?> GetProjectByNameAsync(string name)
    {
        return await _projectRepository.GetByNameAsync(name);
    }

    public async Task<IEnumerable<Project>> GetUserProjectsAsync(int userId)
    {
        return await _projectRepository.GetByUserIdAsync(userId);
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        // Validate project name uniqueness
        if (await _projectRepository.ExistsAsync(project.Name))
        {
            throw new InvalidOperationException($"Project with name '{project.Name}' already exists.");
        }

        // Set creation date
        project.CreatedAt = DateTime.UtcNow;
        
        // Create project and return with assigned ID
        project.Id = await _projectRepository.CreateAsync(project);
        return project;
    }

    public async Task<bool> UpdateProjectAsync(Project project)
    {
        // Check if project exists
        var existingProject = await _projectRepository.GetByIdAsync(project.Id);
        if (existingProject == null)
        {
            throw new InvalidOperationException($"Project with ID {project.Id} not found.");
        }

        // Check name uniqueness (excluding current project)
        var projectWithSameName = await _projectRepository.GetByNameAsync(project.Name);
        if (projectWithSameName != null && projectWithSameName.Id != project.Id)
        {
            throw new InvalidOperationException($"Another project with name '{project.Name}' already exists.");
        }

        return await _projectRepository.UpdateAsync(project);
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        // Check if project exists
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
        {
            throw new InvalidOperationException($"Project with ID {id} not found.");
        }

        // Soft delete (set IsActive = false)
        return await _projectRepository.DeleteAsync(id);
    }

    public async Task<bool> ProjectExistsAsync(string name)
    {
        return await _projectRepository.ExistsAsync(name);
    }

    public async Task<int> GetProjectFileCountAsync(int projectId)
    {
        return await _deployFileRepository.GetFileCountByProjectIdAsync(projectId);
    }

    public async Task<long> GetProjectTotalFileSizeAsync(int projectId)
    {
        return await _deployFileRepository.GetTotalFileSizeByProjectIdAsync(projectId);
    }
} 