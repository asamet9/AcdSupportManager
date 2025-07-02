using System.Text.RegularExpressions;
using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Business.Validation;

public class RegisterDtoValidator
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);

    public static List<string> Validate(RegisterDto registerDto)
    {
        var errors = new List<string>();

        // Username validation
        if (string.IsNullOrWhiteSpace(registerDto.UserName))
        {
            errors.Add("Username is required");
        }
        else if (registerDto.UserName.Length < 3 || registerDto.UserName.Length > 100)
        {
            errors.Add("Username must be between 3 and 100 characters");
        }

        // Email validation
        if (string.IsNullOrWhiteSpace(registerDto.Email))
        {
            errors.Add("Email is required");
        }
        else if (!EmailRegex.IsMatch(registerDto.Email))
        {
            errors.Add("Invalid email format");
        }

        // Password validation
        if (string.IsNullOrWhiteSpace(registerDto.Password))
        {
            errors.Add("Password is required");
        }
        else if (registerDto.Password.Length < 6)
        {
            errors.Add("Password must be at least 6 characters long");
        }

        // Confirm password validation
        if (string.IsNullOrWhiteSpace(registerDto.ConfirmPassword))
        {
            errors.Add("Please confirm your password");
        }
        else if (registerDto.Password != registerDto.ConfirmPassword)
        {
            errors.Add("Password and confirmation password do not match");
        }

        // Full name validation
        if (string.IsNullOrWhiteSpace(registerDto.FullName))
        {
            errors.Add("Full name is required");
        }
        else if (registerDto.FullName.Length < 2 || registerDto.FullName.Length > 255)
        {
            errors.Add("Full name must be between 2 and 255 characters");
        }

        return errors;
    }
} 