namespace AcdSupportManager.Business.DTOs;

public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
    public bool IsActive { get; set; } = true;
    public int FileCount { get; set; }
    public long TotalFileSize { get; set; }
    public string TotalFileSizeFormatted => FormatFileSize(TotalFileSize);
    public string TotalSizeFormatted => FormatFileSize(TotalFileSize);
    public DateTime? LastUploadDate { get; set; }
    
    private static string FormatFileSize(long bytes)
    {
        if (bytes == 0) return "0 B";
        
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