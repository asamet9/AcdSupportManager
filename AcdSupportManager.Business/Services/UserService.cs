using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using BCrypt.Net;

namespace AcdSupportManager.Business.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(ConvertToUserDto);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user == null ? null : ConvertToUserDto(user);
    }

    public async Task<UserDto?> GetUserByUsernameAsync(string username)
    {
        var user = await _userRepository.GetByUserNameAsync(username);
        return user == null ? null : ConvertToUserDto(user);
    }

    public async Task<ProfileDto?> GetUserProfileAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return null;

        var uploadCount = await _userRepository.GetUserUploadCountAsync(userId);
        var uploadSize = await _userRepository.GetUserUploadSizeAsync(userId);

        return new ProfileDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt,
            Role = user.Role,
            Theme = user.Theme,
            TotalUploads = uploadCount,
            TotalUploadSize = uploadSize
        };
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        // Validate username and email availability
        var isUsernameAvailable = await _userRepository.IsUsernameAvailableAsync(createUserDto.UserName);
        if (!isUsernameAvailable)
        {
            throw new InvalidOperationException($"Username '{createUserDto.UserName}' is already taken.");
        }

        var isEmailAvailable = await _userRepository.IsEmailAvailableAsync(createUserDto.Email);
        if (!isEmailAvailable)
        {
            throw new InvalidOperationException($"Email '{createUserDto.Email}' is already in use.");
        }

        // Hash the password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);

        var user = new User
        {
            UserName = createUserDto.UserName,
            Email = createUserDto.Email,
            PasswordHash = passwordHash,
            FullName = createUserDto.FullName,
            CreatedAt = DateTime.UtcNow,
            IsActive = createUserDto.IsActive,
            Role = createUserDto.Role,
            Theme = createUserDto.Theme
        };

        var userId = await _userRepository.CreateAsync(user);
        user.Id = userId;

        return ConvertToUserDto(user);
    }

    public async Task<bool> UpdateUserAsync(UpdateUserDto updateUserDto)
    {
        var existingUser = await _userRepository.GetByIdAsync(updateUserDto.Id);
        if (existingUser == null)
        {
            throw new InvalidOperationException("User not found.");
        }

        // Validate username and email availability (excluding current user)
        var isUsernameAvailable = await _userRepository.IsUsernameAvailableAsync(updateUserDto.UserName, updateUserDto.Id);
        if (!isUsernameAvailable)
        {
            throw new InvalidOperationException($"Username '{updateUserDto.UserName}' is already taken.");
        }

        var isEmailAvailable = await _userRepository.IsEmailAvailableAsync(updateUserDto.Email, updateUserDto.Id);
        if (!isEmailAvailable)
        {
            throw new InvalidOperationException($"Email '{updateUserDto.Email}' is already in use.");
        }

        // Update user properties
        existingUser.UserName = updateUserDto.UserName;
        existingUser.Email = updateUserDto.Email;
        existingUser.FullName = updateUserDto.FullName;
        existingUser.Role = updateUserDto.Role;
        existingUser.IsActive = updateUserDto.IsActive;
        existingUser.Theme = updateUserDto.Theme;

        return await _userRepository.UpdateAsync(existingUser);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        return await _userRepository.DeleteAsync(id);
    }

    public async Task<bool> ActivateUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        user.IsActive = true;
        return await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> DeactivateUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        user.IsActive = false;
        return await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordDto changePasswordDto)
    {
        var user = await _userRepository.GetByIdAsync(changePasswordDto.UserId);
        if (user == null) return false;

        // Verify current password
        if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("Current password is incorrect.");
        }

        // Verify new password confirmation
        if (changePasswordDto.NewPassword != changePasswordDto.ConfirmPassword)
        {
            throw new InvalidOperationException("New password and confirmation do not match.");
        }

        // Hash new password
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

        return await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> UpdateThemeAsync(int userId, string theme)
    {
        return await _userRepository.UpdateThemeAsync(userId, theme);
    }

    public async Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null)
    {
        return await _userRepository.IsUsernameAvailableAsync(username, excludeUserId);
    }

    public async Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null)
    {
        return await _userRepository.IsEmailAvailableAsync(email, excludeUserId);
    }

    public async Task<IEnumerable<string>> GetAvailableRolesAsync()
    {
        return new[] { "User", "Developer", "Admin" };
    }

    public async Task<IEnumerable<string>> GetAvailableThemesAsync()
    {
        return new[] { "default", "dark", "colorful" };
    }

    private static UserDto ConvertToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            Role = user.Role,
            Theme = user.Theme
        };
    }
} 