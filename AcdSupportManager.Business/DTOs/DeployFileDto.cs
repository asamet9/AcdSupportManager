namespace AcdSupportManager.Business.DTOs;

public class DeployFileDto
{
    public int Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime UploadedAt { get; set; }
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }
    public int UploadedByUserId { get; set; }
    public string? UploadedByUserName { get; set; }
    public string FileExtension => Path.GetExtension(OriginalFileName);
    public bool IsZipFile => FileExtension.ToLowerInvariant() == ".zip";
    public string FileIconClass => GetFileIconClass(FileExtension);
    
    // Computed property for displaying formatted file size
    public string FileSizeFormatted
    {
        get
        {
            if (FileSizeInBytes == 0) return "0 B";
            
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = FileSizeInBytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
    
    private static string GetFileIconClass(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".zip" or ".rar" or ".7z" => "fas fa-file-archive text-warning",
            ".exe" or ".msi" => "fas fa-file-code text-info",
            ".dll" => "fas fa-cogs text-secondary",
            ".pdf" => "fas fa-file-pdf text-danger",
            ".txt" or ".log" => "fas fa-file-alt text-muted",
            ".xml" or ".config" => "fas fa-file-code text-success",
            ".sql" => "fas fa-database text-primary",
            _ => "fas fa-file text-secondary"
        };
    }
} 