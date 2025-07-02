namespace AcdSupportManager.Core.Entities;

public class DeployFile
{
    public int Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public int ProjectId { get; set; }
    public int UploadedByUserId { get; set; }
    
    // Navigation properties
    public Project? Project { get; set; }
    public User? UploadedByUser { get; set; }
    
    // Computed properties
    public string FileSizeFormatted => FormatFileSize(FileSizeInBytes);
    public string FileExtension => Path.GetExtension(OriginalFileName);
    
    private static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
} 