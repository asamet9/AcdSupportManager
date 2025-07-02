namespace AcdSupportManager.Core.Entities;

public class Menu
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Icon { get; set; } = "fas fa-circle";
    public string Url { get; set; } = "#";
    public string? Controller { get; set; }
    public string? Action { get; set; }
    public int Order { get; set; }
    public bool IsActive { get; set; } = true;
    public string RequiredRole { get; set; } = "User";
    public string MenuType { get; set; } = "Navigation";
    public int? ParentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public List<Menu> Children { get; set; } = new List<Menu>();
    public Menu? Parent { get; set; }
} 