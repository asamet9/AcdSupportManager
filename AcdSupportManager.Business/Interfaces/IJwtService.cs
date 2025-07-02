using AcdSupportManager.Core.Entities;

namespace AcdSupportManager.Business.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    bool ValidateToken(string token);
    string? GetUserIdFromToken(string token);
    string? GetUsernameFromToken(string token);
    string? GetRoleFromToken(string token);
} 