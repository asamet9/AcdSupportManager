using Microsoft.AspNetCore.Http;

namespace AcdSupportManager.Business.DTOs;

public class UploadFileDto
{
    public IFormFile File { get; set; } = null!;
    public int ProjectId { get; set; }
    public string Version { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int UploadedByUserId { get; set; }
    
    // For form display
    public string? ProjectName { get; set; }
    public List<ProjectDto> AvailableProjects { get; set; } = new List<ProjectDto>();
} 