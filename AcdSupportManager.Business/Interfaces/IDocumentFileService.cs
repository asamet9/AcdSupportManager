using AcdSupportManager.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace AcdSupportManager.Business.Interfaces;

public interface IDocumentFileService
{
    Task<IEnumerable<DocumentFile>> GetFilesByCustomerIdAsync(int customerId);
    Task<DocumentFile?> GetFileByIdAsync(int fileId);
    Task<int> UploadFileAsync(DocumentFile file);
    Task<int> UploadFileAsync(IFormFile file, int customerId, int userId);
    Task<(Stream Stream, string DownloadName, string ContentType)?> GetFileForDownloadAsync(int fileId);
    Task<bool> DeleteFileAsync(int fileId);
    Task<bool> FileExistsAsync(int fileId);
    Task<IEnumerable<DocumentFile>> GetAllFilesAsync();
}