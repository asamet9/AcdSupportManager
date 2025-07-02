namespace AcdSupportManager.Core.Configuration;

public class DatabaseSettings
{
    public string ConnectionString { get; set; } = string.Empty;
}

public class FileUploadSettings
{
    public long MaxFileSizeBytes { get; set; } = 524288000; // 500MB
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    public string[] AllowedMimeTypes { get; set; } = Array.Empty<string>();
    public string TempPath { get; set; } = string.Empty;
    public bool AutoZipDirectories { get; set; } = true;
} 