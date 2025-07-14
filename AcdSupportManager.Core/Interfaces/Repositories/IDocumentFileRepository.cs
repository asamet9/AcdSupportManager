using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;

public interface IDocumentFileRepository
{
    Task<IEnumerable<DocumentFile>> GetFilesByCustomerIdAsync(int customerId);  // Müşteriye ait tüm dosyaları getir
    Task<DocumentFile?> GetFileByIdAsync(int fileId);                           // Dosyayı ID ile getir
    Task<int> UploadFileAsync(DocumentFile file);                               // Dosya verisini kaydet
    Task<bool> DeleteFileAsync(int fileId);                                     // Dosyayı veritabanından sil
    Task<bool> FileExistsAsync(int fileId);                                     // Dosyanın varlığını kontrol et
    Task<IEnumerable<DocumentFile>> GetAllFilesAsync();
}
