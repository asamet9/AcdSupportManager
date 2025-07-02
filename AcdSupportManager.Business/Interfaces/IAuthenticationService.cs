using AcdSupportManager.Business.DTOs;
using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Business.Interfaces;

public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(LoginDto loginDto);
    Task<User> RegisterAsync(RegisterDto registerDto);
    Task<bool> UserExistsAsync(string username, string email);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
} 