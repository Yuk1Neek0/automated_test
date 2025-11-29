namespace ValidationApp.Services;

public interface IValidationService
{
    bool IsPasswordStrong(string password);
}
