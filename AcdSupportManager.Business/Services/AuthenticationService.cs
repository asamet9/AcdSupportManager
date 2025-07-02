using BCrypt.Net;
using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.Business.Interfaces;

namespace AcdSupportManager.Business.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;

    public AuthenticationService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> AuthenticateAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByUserNameAsync(loginDto.UserName);
        
        if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            return null;
        }

        return user;
    }

    public async Task<User> RegisterAsync(RegisterDto registerDto)
    {
        // Check if user already exists
        if (await UserExistsAsync(registerDto.UserName, registerDto.Email))
        {
            throw new InvalidOperationException("Username or email already exists.");
        }

        var user = new User
        {
            UserName = registerDto.UserName,
            Email = registerDto.Email,
            PasswordHash = HashPassword(registerDto.Password),
            FullName = registerDto.FullName,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Role = "User" // Default role
        };

        var userId = await _userRepository.CreateAsync(user);
        user.Id = userId;
        return user;
    }

    public async Task<bool> UserExistsAsync(string username, string email)
    {
        return await _userRepository.ExistsAsync(username, email);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    // Backward compatibility methods for existing controller code
    public async Task<User?> LoginAsync(string userName, string password)
    {
        var loginDto = new LoginDto { UserName = userName, Password = password };
        return await AuthenticateAsync(loginDto);
    }

    public async Task<User?> RegisterAsync(string userName, string email, string password, string fullName)
    {
        var registerDto = new RegisterDto 
        { 
            UserName = userName, 
            Email = email, 
            Password = password, 
            FullName = fullName 
        };
        
        try
        {
            return await RegisterAsync(registerDto);
        }
        catch (InvalidOperationException)
        {
            return null; // Return null for backward compatibility
        }
    }
} 