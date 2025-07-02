namespace AcdSupportManager.Business.DTOs;

public class MenuDto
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
    public List<MenuDto> Children { get; set; } = new List<MenuDto>();
    public bool HasChildren => Children.Any();
} 