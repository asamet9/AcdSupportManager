using System.ComponentModel.DataAnnotations;

namespace AcdSupportManager.Core.Entities;

public class Project
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Project name is required")]
    [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters")]
    [Display(Name = "Project Name")]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    [Display(Name = "Description")]
    public string? Description { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByUserId { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public User? CreatedByUser { get; set; }
    public List<DeployFile> DeployFiles { get; set; } = new List<DeployFile>();
} 