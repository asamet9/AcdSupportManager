using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Business.Validation;

public class LoginDtoValidator
{
    public static List<string> Validate(LoginDto loginDto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(loginDto.UserName))
        {
            errors.Add("Username is required");
        }

        if (string.IsNullOrWhiteSpace(loginDto.Password))
        {
            errors.Add("Password is required");
        }

        return errors;
    }
} 