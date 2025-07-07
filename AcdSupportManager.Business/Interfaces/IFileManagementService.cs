using Microsoft.AspNetCore.Http;
using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Business.Interfaces;

public interface IFileManagementService
{
    Task<DeployFile> UploadFileAsync(IFormFile file, int projectId, int userId, string version, string? notes = null);
    Task<(Stream FileStream, string FileName, string ContentType)> DownloadFileAsync(int fileId);
    Task<bool> DeleteFileAsync(int fileId);
    Task<IEnumerable<DeployFile>> GetProjectFilesAsync(int projectId);
    Task<IEnumerable<DeployFile>> GetUserFilesAsync(int userId);
    Task<IEnumerable<DeployFile>> GetRecentFilesAsync(int count = 10);
    Task<IEnumerable<DeployFile>> GetAllFilesWithDetailsAsync(); // tüm dosyalarý getirme komutu revize edildi
    Task<DeployFile?> GetFileByIdAsync(int fileId);
    Task<string> GenerateFileNameAsync(string originalFileName, string projectName, string version);
    Task<bool> ValidateFileAsync(IFormFile file);
    Task<string> CompressFileIfNeededAsync(IFormFile file, string targetPath);
} 