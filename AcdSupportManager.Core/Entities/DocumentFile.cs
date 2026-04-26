namespace AcdSupportManager.Core.Entities
{
    public class DocumentFile
    {
        public int Id { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }

        // Müşteri ile ilişkilendirme (Foreign Key)
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        // Yükleyen kullanıcı ile ilişkilendirme (Foreign Key)
        public int UploadedByUserId { get; set; }

        public User UploadedByUser { get; set; } = null!;

        // View için kullanılacak property'ler (JOIN ile gelecek)
        public string CustomerName { get; set; } = string.Empty;
        public string UploadedByUserName { get; set; } = string.Empty;
        public long? FileSizeInBytes { get; set; }
        public string? FileSizeFormatted { get; set; }
        public string? Company { get; set; } // Dosyanın ait olduğu şirket adı
    }
}
