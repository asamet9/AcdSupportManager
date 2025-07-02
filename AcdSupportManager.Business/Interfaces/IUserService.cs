using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Business.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto?> GetUserByUsernameAsync(string username);
    Task<ProfileDto?> GetUserProfileAsync(int userId);
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<bool> UpdateUserAsync(UpdateUserDto updateUserDto);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> ActivateUserAsync(int id);
    Task<bool> DeactivateUserAsync(int id);
    Task<bool> ChangePasswordAsync(ChangePasswordDto changePasswordDto);
    Task<bool> UpdateThemeAsync(int userId, string theme);
    Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null);
    Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null);
    Task<IEnumerable<string>> GetAvailableRolesAsync();
    Task<IEnumerable<string>> GetAvailableThemesAsync();
} 