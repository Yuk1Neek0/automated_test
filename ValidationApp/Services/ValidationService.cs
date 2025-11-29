namespace ValidationApp.Services;

public class ValidationService : IValidationService
{
    public bool IsPasswordStrong(string password)
    {
        // Check for null or empty string
        if (string.IsNullOrEmpty(password))
        {
            return false;
        }

        // Check minimum length (at least 8 characters)
        if (password.Length < 8)
        {
            return false;
        }

        // Check if contains at least one number
        if (!password.Any(char.IsDigit))
        {
            return false;
        }

        // Check if contains at least one uppercase letter
        if (!password.Any(char.IsUpper))
        {
            return false;
        }

        return true;
    }
}
