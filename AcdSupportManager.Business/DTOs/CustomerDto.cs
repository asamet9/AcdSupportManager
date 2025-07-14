namespace AcdSupportManager.Business.DTOs
{
    public class CustomerDto
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? Representative { get; set; }

        public string? PhoneNumber { get; set; } // Telefon numarası

        public List<DocumentFileDto> Files { get; set; } = new(); // Müşteriye ait dosyalar
    }

    public class CreateCustomerDto
    {
        public string CustomerName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public string? Representative { get; set; }

        public string? PhoneNumber { get; set; } // Telefon numarası
    }

    public class UpdateCustomerDto
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public string? Representative { get; set; }

        public string? PhoneNumber { get; set; } // Telefon numarası
    }
}
