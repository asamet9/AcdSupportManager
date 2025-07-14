using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace AcdSupportManager.Business.Services;

public class DocumentFileService : IDocumentFileService
{
    private readonly IDocumentFileRepository _documentFileRepository;
    private readonly string _documentStoragePath;

    public DocumentFileService(IDocumentFileRepository documentFileRepository, IConfiguration configuration)
    {
        _documentFileRepository = documentFileRepository;
        _documentStoragePath = configuration["DocumentStorage:LocalPath"] ?? @"C:\DocumentFiles";
        
        // Ensure storage directory exists
        Directory.CreateDirectory(_documentStoragePath);
    }

    public Task<IEnumerable<DocumentFile>> GetFilesByCustomerIdAsync(int customerId)
    {
        return _documentFileRepository.GetFilesByCustomerIdAsync(customerId);
    }

    public Task<DocumentFile?> GetFileByIdAsync(int fileId)
    {
        return _documentFileRepository.GetFileByIdAsync(fileId);
    }

    public async Task<int> UploadFileAsync(DocumentFile file)
    {
        return await _documentFileRepository.UploadFileAsync(file);
    }

    public async Task<int> UploadFileAsync(IFormFile file, int customerId, int userId)
    {
        // Validate file
        if (file == null || file.Length == 0)
        {
            throw new InvalidOperationException("No file provided.");
        }

        // Generate unique file name
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
        var fileExtension = Path.GetExtension(file.FileName);
        var uniqueFileName = $"{originalFileName}_{timestamp}{fileExtension}";
        
        // Create customer-specific directory
        var customerDirectory = Path.Combine(_documentStoragePath, $"Customer_{customerId}");
        Directory.CreateDirectory(customerDirectory);
        
        // Full file path
        var filePath = Path.Combine(customerDirectory, uniqueFileName);
        
        // Save file to disk
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        
        // Create document file entity
        var documentFile = new DocumentFile
        {
            FileName = file.FileName,
            FilePath = uniqueFileName, // Store only filename for portability
            UploadedAt = DateTime.Now,
            CustomerId = customerId,
            UploadedByUserId = userId,
            FileSizeInBytes = file.Length
        };
        
        // Save to database
        return await _documentFileRepository.UploadFileAsync(documentFile);
    }

    public async Task<(Stream Stream, string DownloadName, string ContentType)?> GetFileForDownloadAsync(int fileId)
    {
        var file = await _documentFileRepository.GetFileByIdAsync(fileId);
        if (file == null)
            return null;

        var storageRoot = _documentStoragePath;
        var customerFolder = Path.Combine(storageRoot, $"Customer_{file.CustomerId}");
        var fullPath = Path.Combine(customerFolder, file.FilePath);

        if (!System.IO.File.Exists(fullPath))
            return null;

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var contentType = GetContentType(file.FileName);

        return (stream, file.FileName, contentType);
    }

    public async Task<bool> DeleteFileAsync(int fileId)
    {
        // Soft delete + fiziksel dosya silme
        var file = await _documentFileRepository.GetFileByIdAsync(fileId);
        if (file == null)
            return false;

        // Fiziksel dosya silme
        var storageRoot = _documentStoragePath;
        var customerFolder = Path.Combine(storageRoot, $"Customer_{file.CustomerId}");
        var fullPath = Path.Combine(customerFolder, file.FilePath);
        try
        {
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
        catch (Exception)
        {
            // Log error but continue with database soft delete
        }

        // Soft delete from database
        return await _documentFileRepository.DeleteFileAsync(fileId);
    }

    public Task<bool> FileExistsAsync(int fileId)
    {
        return _documentFileRepository.FileExistsAsync(fileId);
    }

    public Task<IEnumerable<DocumentFile>> GetAllFilesAsync()
    {
        return _documentFileRepository.GetAllFilesAsync();
    }

    private static string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".txt" => "text/plain",
            ".zip" => "application/zip",
            ".rar" => "application/x-rar-compressed",
            _ => "application/octet-stream"
        };
    }
}