using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUserNameAsync(string userName);
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(User user);
    Task<bool> UpdateAsync(User user);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(string userName, string email);
    Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null);
    Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null);
    Task<bool> UpdateThemeAsync(int userId, string theme);
    Task<int> GetUserUploadCountAsync(int userId);
    Task<long> GetUserUploadSizeAsync(int userId);
} 