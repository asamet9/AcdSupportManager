using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    // Tüm kullanýcýlarý listeler.

    Task<User?> GetByIdAsync(int id);
    // Belirli bir kullanýcýyý ID'sine göre getirir.

    Task<User?> GetByUserNameAsync(string userName);
    // Belirli bir kullanýcýyý kullanýcý adýna göre getirir.

    Task<User?> GetByEmailAsync(string email);
    // Belirli bir kullanýcýyý e-posta adresine göre getirir.

    Task<int> CreateAsync(User user);
    // Yeni bir kullanýcý oluþturur ve oluþturulan kullanýcýnýn ID'sini döner.

    Task<bool> UpdateAsync(User user);
    // Mevcut bir kullanýcýnýn bilgilerini günceller.

    Task<bool> DeleteAsync(int id);
    // Kullanýcýyý ID'ye göre siler.

    Task<bool> ExistsAsync(string userName, string email);
    // Girilen kullanýcý adý ve e-postaya sahip bir kullanýcý olup olmadýðýný kontrol eder.

    Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null);
    // Kullanýcý adýnýn baþka bir kullanýcý tarafýndan kullanýlýp kullanýlmadýðýný kontrol eder (güncelleme durumunda belirli ID'yi hariç tutabilir).

    Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null);
    // E-postanýn baþka bir kullanýcý tarafýndan kullanýlýp kullanýlmadýðýný kontrol eder (güncelleme durumunda belirli ID'yi hariç tutabilir).

    Task<bool> UpdateThemeAsync(int userId, string theme);
    // Belirli bir kullanýcýnýn tema ayarýný günceller.

    Task<int> GetUserUploadCountAsync(int userId);
    // Belirli bir kullanýcýnýn kaç dosya yüklediðini döner.

    Task<long> GetUserUploadSizeAsync(int userId);
    // Belirli bir kullanýcýnýn yüklediði dosyalarýn toplam boyutunu (byte cinsinden) döner.
}
