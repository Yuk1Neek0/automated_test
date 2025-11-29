using ValidationApp.Services;

namespace ValidationApp.Tests;

[TestClass]
public class ValidationServiceTests
{
    private IValidationService _validationService = null!;

    [TestInitialize]
    public void Setup()
    {
        _validationService = new ValidationService();
    }

    [TestMethod]
    public void IsPasswordStrong_ValidPassword_ReturnsTrue()
    {
        // Arrange
        string password = "StrongPass123";

        // Act
        bool result = _validationService.IsPasswordStrong(password);

        // Assert
        Assert.IsTrue(result, "A password with 8+ characters, uppercase letter, and number should be strong.");
    }

    [TestMethod]
    public void IsPasswordStrong_PasswordTooShort_ReturnsFalse()
    {
        // Arrange
        string password = "Short1";

        // Act
        bool result = _validationService.IsPasswordStrong(password);

        // Assert
        Assert.IsFalse(result, "A password shorter than 8 characters should not be strong.");
    }

    [TestMethod]
    public void IsPasswordStrong_PasswordWithoutNumber_ReturnsFalse()
    {
        // Arrange
        string password = "NoNumberPassword";

        // Act
        bool result = _validationService.IsPasswordStrong(password);

        // Assert
        Assert.IsFalse(result, "A password without a number should not be strong.");
    }

    [TestMethod]
    public void IsPasswordStrong_PasswordWithoutUppercase_ReturnsFalse()
    {
        // Arrange
        string password = "nouppercase123";

        // Act
        bool result = _validationService.IsPasswordStrong(password);

        // Assert
        Assert.IsFalse(result, "A password without an uppercase letter should not be strong.");
    }

    [TestMethod]
    public void IsPasswordStrong_NullPassword_ReturnsFalse()
    {
        // Arrange
        string? password = null;

        // Act
        bool result = _validationService.IsPasswordStrong(password!);

        // Assert
        Assert.IsFalse(result, "A null password should not be strong.");
    }

    [TestMethod]
    public void IsPasswordStrong_EmptyPassword_ReturnsFalse()
    {
        // Arrange
        string password = "";

        // Act
        bool result = _validationService.IsPasswordStrong(password);

        // Assert
        Assert.IsFalse(result, "An empty password should not be strong.");
    }

    [TestMethod]
    public void IsPasswordStrong_MinimumValidPassword_ReturnsTrue()
    {
        // Arrange
        string password = "Abcdef12";

        // Act
        bool result = _validationService.IsPasswordStrong(password);

        // Assert
        Assert.IsTrue(result, "A password with exactly 8 characters, uppercase letter, and number should be strong.");
    }
}
