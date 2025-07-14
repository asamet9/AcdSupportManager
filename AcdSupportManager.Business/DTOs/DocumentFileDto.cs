namespace AcdSupportManager.Business.DTOs
{
    public class DocumentFileDto
    {
        public int Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }

        public int CustomerId { get; set; }

        public string? CustomerName { get; set; } // Opsiyonel, listelerde gösterim için
    }


    public class CreateDocumentFileDto
    {
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public int CustomerId { get; set; }
    }


}