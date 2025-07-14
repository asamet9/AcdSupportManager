using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;

public interface IDeployFileRepository
{
    Task<IEnumerable<DeployFile>> GetAllAsync();
    Task<IEnumerable<DeployFile>> GetByProjectIdAsync(int projectId);
    Task<IEnumerable<DeployFile>> GetByUserIdAsync(int userId);
    Task<DeployFile?> GetByIdAsync(int id);
    Task<DeployFile?> GetLatestByProjectIdAsync(int projectId);
    Task<IEnumerable<DeployFile>> GetRecentFilesAsync(int count = 10);
    Task<int> CreateAsync(DeployFile deployFile);
    Task<bool> UpdateAsync(DeployFile deployFile);
    Task<bool> DeleteAsync(int id); // Soft delete: IsDeleted=1
    Task<bool> FileExistsAsync(string filePath);
    Task<int> GetFileCountByProjectIdAsync(int projectId);
    Task<long> GetTotalFileSizeByProjectIdAsync(int projectId);
    Task<IEnumerable<DeployFile>> GetAllWithDetailsAsync();
} 