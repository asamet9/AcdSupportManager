using System.IO.Compression;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Configuration;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.Business.Interfaces;

namespace AcdSupportManager.Business.Services;

public class FileManagementService : IFileManagementService
{
    private readonly IDeployFileRepository _deployFileRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly string _fileStoragePath;
    private readonly string _tempPath;
    private readonly FileUploadSettings _fileUploadSettings;

    public FileManagementService(
        IDeployFileRepository deployFileRepository, 
        IProjectRepository projectRepository,
        IConfiguration configuration,
        IOptions<FileUploadSettings> fileUploadSettings)
    {
        _deployFileRepository = deployFileRepository;
        _projectRepository = projectRepository;
        _fileStoragePath = configuration["FileStorage:LocalPath"] ?? @"C:\DeploymentFiles";
        _fileUploadSettings = fileUploadSettings.Value;
        _tempPath = _fileUploadSettings.TempPath ?? Path.Combine(_fileStoragePath, "Temp");
        
        // Ensure storage directories exist
        Directory.CreateDirectory(_fileStoragePath);
        Directory.CreateDirectory(_tempPath);
    }

    public async Task<DeployFile> UploadFileAsync(IFormFile file, int projectId, int userId, string version, string? notes = null)
    {
        // Validate file
        if (!await ValidateFileAsync(file))
        {
            throw new InvalidOperationException("File validation failed.");
        }

        // Get project info
        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
        {
            throw new InvalidOperationException($"Project with ID {projectId} not found.");
        }

        // Generate unique file name
        var fileName = await GenerateFileNameAsync(file.FileName, project.Name, version);
        var filePath = Path.Combine(_fileStoragePath, fileName);

        // Compress file if needed
        var finalFilePath = await CompressFileIfNeededAsync(file, filePath);
        var finalFileName = Path.GetFileName(finalFilePath);

        // Get file info
        var fileInfo = new FileInfo(finalFilePath);
        
        // Create deploy file entity - Store only the filename, not full path
        var deployFile = new DeployFile
        {
            Version = version,
            Notes = notes,
            FilePath = finalFileName, // Store only filename for portability
            OriginalFileName = file.FileName,
            FileSizeInBytes = fileInfo.Length,
            UploadedAt = DateTime.UtcNow,
            ProjectId = projectId,
            UploadedByUserId = userId
        };

        // Save to database
        deployFile.Id = await _deployFileRepository.CreateAsync(deployFile);
        
        return deployFile;
    }

    public async Task<(Stream FileStream, string FileName, string ContentType)> DownloadFileAsync(int fileId)
    {
        var deployFile = await _deployFileRepository.GetByIdAsync(fileId);
        if (deployFile == null)
        {
            throw new FileNotFoundException($"File with ID {fileId} not found in database.");
        }

        // Build full path - FilePath should contain just the filename
        var fullPath = Path.Combine(_fileStoragePath, deployFile.FilePath);
        
        if (!File.Exists(fullPath))
        {
            // Try alternative path constructions in case of path issues
            var alternativePaths = new[]
            {
                deployFile.FilePath, // In case it's already a full path
                Path.Combine(_fileStoragePath, Path.GetFileName(deployFile.FilePath)), // Just filename
                Path.Combine("C:\\DeploymentFiles", deployFile.FilePath), // Hardcoded backup
                Path.Combine("C:\\DeploymentFiles", Path.GetFileName(deployFile.FilePath))
            };

            foreach (var altPath in alternativePaths)
            {
                if (File.Exists(altPath))
                {
                    fullPath = altPath;
                    break;
                }
            }

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Physical file not found. Tried paths: {string.Join(", ", alternativePaths)}");
            }
        }

        // Get project info for filename generation
        var project = await _projectRepository.GetByIdAsync(deployFile.ProjectId);
        var projectName = project?.Name ?? "Unknown";
        
        // Clean project name for file system  
        var cleanProjectName = string.Join("_", projectName.Split(Path.GetInvalidFileNameChars()));
        var cleanVersion = string.Join("_", deployFile.Version.Split(Path.GetInvalidFileNameChars()));
        
        // Generate timestamp
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HHmmss");
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(deployFile.OriginalFileName);
        
        // Generate download filename
        var downloadFileName = $"{cleanProjectName}_v{cleanVersion}_{timestamp}_{nameWithoutExtension}.zip";
        var contentType = GetContentType(fullPath);

        // Create file stream
        var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return (fileStream, downloadFileName, contentType);
    }

    public async Task<bool> DeleteFileAsync(int fileId)
    {
        var deployFile = await _deployFileRepository.GetByIdAsync(fileId);
        if (deployFile == null)
        {
            return false;
        }

        // Build full path - FilePath should contain just the filename
        var fullPath = Path.Combine(_fileStoragePath, deployFile.FilePath);
        
        // Delete physical file
        bool physicalFileDeleted = false;
        try
        {
            if (!File.Exists(fullPath))
            {
                // Try alternative path constructions
                var alternativePaths = new[]
                {
                    deployFile.FilePath, // In case it's already a full path
                    Path.Combine(_fileStoragePath, Path.GetFileName(deployFile.FilePath)), // Just filename
                    Path.Combine("C:\\DeploymentFiles", deployFile.FilePath), // Hardcoded backup
                    Path.Combine("C:\\DeploymentFiles", Path.GetFileName(deployFile.FilePath))
                };

                foreach (var altPath in alternativePaths)
                {
                    if (File.Exists(altPath))
                    {
                        fullPath = altPath;
                        break;
                    }
                }
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                physicalFileDeleted = true;
            }
        }
        catch (Exception)
        {
            // Log error but continue with database deletion
        }

        // Delete from database
        var result = await _deployFileRepository.DeleteAsync(fileId);
        return result;
    }

    public async Task<IEnumerable<DeployFile>> GetProjectFilesAsync(int projectId)
    {
        return await _deployFileRepository.GetByProjectIdAsync(projectId);
    }

    public async Task<IEnumerable<DeployFile>> GetUserFilesAsync(int userId)
    {
        return await _deployFileRepository.GetByUserIdAsync(userId);
    }

    public async Task<IEnumerable<DeployFile>> GetRecentFilesAsync(int count = 10)
    {
        return await _deployFileRepository.GetRecentFilesAsync(count);
    }

    public async Task<IEnumerable<DeployFile>> GetAllFilesWithDetailsAsync()
    {
        return await _deployFileRepository.GetAllWithDetailsAsync();
    }

    public async Task<DeployFile?> GetFileByIdAsync(int fileId)
    {
        return await _deployFileRepository.GetByIdAsync(fileId);
    }

    public Task<string> GenerateFileNameAsync(string originalFileName, string projectName, string version)
    {
        // Clean project name for file system
        var cleanProjectName = string.Join("_", projectName.Split(Path.GetInvalidFileNameChars()));
        
        // Generate timestamp for uniqueness
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HHmmss");
        
        // Get file extension (ensure it's a zip file for final storage)
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
        
        // Generate: ProjectName_OriginalName_timestamp.zip (without duplicating version)
        var fileName = $"{cleanProjectName}_{nameWithoutExtension}_{timestamp}.zip";
        
        return Task.FromResult(fileName);
    }

    public Task<bool> ValidateFileAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return Task.FromResult(false);
        }

        // Check file size
        if (file.Length > _fileUploadSettings.MaxFileSizeBytes)
        {
            return Task.FromResult(false);
        }

        // Check file extension
        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !_fileUploadSettings.AllowedExtensions.Contains(extension))
        {
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }

    public async Task<string> CompressFileIfNeededAsync(IFormFile file, string targetPath)
    {
        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        
        // If already a zip/rar file, just save it
        if (extension == ".zip" || extension == ".rar")
        {
            // Use a temp file first to avoid conflicts
            var tempPath = Path.GetTempFileName();
            try
            {
                using (var tempFileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await file.CopyToAsync(tempFileStream);
                    await tempFileStream.FlushAsync();
                }
                
                // Now move the temp file to the final location, handling existing files
                if (File.Exists(targetPath))
                {
                    try
                    {
                        File.Delete(targetPath);
                    }
                    catch (Exception ex)
                    {
                        // Could not delete existing file, generate unique name
                        var directory = Path.GetDirectoryName(targetPath);
                        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(targetPath);
                        var ext = Path.GetExtension(targetPath);
                        var counter = 1;
                        
                        do
                        {
                            targetPath = Path.Combine(directory!, $"{fileNameWithoutExt}_{counter}{ext}");
                            counter++;
                        } while (File.Exists(targetPath));
                    }
                }
                
                File.Move(tempPath, targetPath);
                return targetPath;
            }
            finally
            {
                // Clean up temp file if it still exists
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }
            }
        }

        // For all other files, compress them
        var tempFileName = Path.GetTempFileName();
        var tempZipFile = Path.GetTempFileName();
        
        try
        {
            // Save the original file to temp location
            using (var tempFileStream = new FileStream(tempFileName, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await file.CopyToAsync(tempFileStream);
                await tempFileStream.FlushAsync();
            }

            // Create zip file
            using (var zipArchive = ZipFile.Open(tempZipFile, ZipArchiveMode.Create))
            {
                zipArchive.CreateEntryFromFile(tempFileName, file.FileName);
            }

            // Move the zip file to the final location, handling existing files
            if (File.Exists(targetPath))
            {
                try
                {
                    File.Delete(targetPath);
                }
                catch (Exception ex)
                {
                    // Could not delete existing file, generate unique name
                    var directory = Path.GetDirectoryName(targetPath);
                    var fileNameWithoutExt = Path.GetFileNameWithoutExtension(targetPath);
                    var ext = Path.GetExtension(targetPath);
                    var counter = 1;
                    
                    do
                    {
                        targetPath = Path.Combine(directory!, $"{fileNameWithoutExt}_{counter}{ext}");
                        counter++;
                    } while (File.Exists(targetPath));
                }
            }
            
            File.Move(tempZipFile, targetPath);
            return targetPath;
        }
        finally
        {
            // Clean up temp files
            if (File.Exists(tempFileName))
            {
                try { File.Delete(tempFileName); } catch { }
            }
            if (File.Exists(tempZipFile))
            {
                try { File.Delete(tempZipFile); } catch { }
            }
        }
    }

    private async Task<string> CompressDirectoryAsync(IFormFile directoryFile, string targetPath)
    {
        // This would handle folder uploads with webkitdirectory
        // For now, just treat as single file
        return await CompressFileIfNeededAsync(directoryFile, targetPath);
    }

    private static string GetContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath)?.ToLowerInvariant();
        
        return extension switch
        {
            ".zip" => "application/zip",
            ".exe" => "application/octet-stream", 
            ".msi" => "application/octet-stream",
            ".dll" => "application/octet-stream",
            ".pdf" => "application/pdf",
            ".txt" => "text/plain",
            ".log" => "text/plain",
            ".xml" => "application/xml",
            ".config" => "application/xml",
            ".sql" => "text/plain",
            _ => "application/octet-stream"
        };
    }
} 
