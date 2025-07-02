using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;
using AcdSupportManager.Business.Interfaces;
using System.Data.SqlClient;

namespace AcdSupportManager.Web.Services;

public class DatabaseInitializer
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthenticationService _authenticationService;

    public DatabaseInitializer(IUserRepository userRepository, IAuthenticationService authenticationService)
    {
        _userRepository = userRepository;
        _authenticationService = authenticationService;
    }

    public async Task InitializeAsync()
    {
        // Update default user passwords if they still have placeholder hashes
        await UpdateDefaultPasswordsAsync();
    }

    private async Task UpdateDefaultPasswordsAsync()
    {
        try
        {
            // Check admin user
            var admin = await _userRepository.GetByUserNameAsync("admin");
            if (admin != null && admin.PasswordHash.Contains("$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f"))
            {
                admin.PasswordHash = _authenticationService.HashPassword("Admin123!");
                await _userRepository.UpdateAsync(admin);
            }

            // Check developer user
            var developer = await _userRepository.GetByUserNameAsync("developer");
            if (developer != null && developer.PasswordHash.Contains("$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f"))
            {
                developer.PasswordHash = _authenticationService.HashPassword("Dev123!");
                await _userRepository.UpdateAsync(developer);
            }

            // Check user
            var user = await _userRepository.GetByUserNameAsync("user");
            if (user != null && user.PasswordHash.Contains("$2a$11$gGHlzGhvV5r2HQJvfBGSDeQG5FfvKsXr4f4K4f5K5f6K6f7K7f8K7f"))
            {
                user.PasswordHash = _authenticationService.HashPassword("User123!");
                await _userRepository.UpdateAsync(user);
            }
        }
        catch (Exception ex)
        {
            // Log error but don't throw to prevent app startup failure
            Console.WriteLine($"Error updating default passwords: {ex.Message}");
        }
    }
} 