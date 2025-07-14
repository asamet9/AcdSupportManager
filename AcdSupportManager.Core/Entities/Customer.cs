namespace AcdSupportManager.Core.Entities;

public class Customer
{
    public int Id { get; set; }

    public string Company { get; set; } = string.Empty;

    public string CustomersName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public string? Representative { get; set; }

    public string? PhoneNumber { get; set; }

    // İlişkili dosyalar (bir müşteriye ait birden fazla dosya olabilir)
    public ICollection<DocumentFile> Files { get; set; } = new List<DocumentFile>();


}