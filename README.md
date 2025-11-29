# Automated Testing Assignment

This project demonstrates automated testing in C# with a Blazor Web App, including unit tests and an interactive component.

## Project Structure

- **ValidationApp** - Main Blazor Web App project
  - **Services** - Contains the validation service
    - `IValidationService.cs` - Interface for validation service
    - `ValidationService.cs` - Implementation with password validation logic
  - **Components/Pages** - Blazor pages and components
    - `PasswordValidator.razor` - Interactive password validation component

- **ValidationApp.Tests** - MSTest unit test project
  - `ValidationServiceTests.cs` - Unit tests for ValidationService

## Features

### ValidationService

The `ValidationService` implements password strength validation with the following requirements:
- Minimum 8 characters
- At least one uppercase letter
- At least one number

### Unit Tests

The test suite includes 7 comprehensive tests covering:
1. **Happy path** - Valid strong password
2. **Failure cases**:
   - Password too short
   - Password without number
   - Password without uppercase letter
3. **Edge cases**:
   - Null password
   - Empty password
4. **Boundary test** - Minimum valid password (exactly 8 characters)

All tests follow the **Arrange-Act-Assert** pattern.

### Interactive Component

The `PasswordValidator` component provides:
- Real-time password validation feedback
- Visual indicators (green/red) for password strength
- Detailed error messages showing which requirements are not met
- Live requirement checklist showing which criteria are satisfied

## Running the Project

### Build the Solution
```bash
dotnet build AutomatedTest.sln
```

### Run Tests
```bash
dotnet test AutomatedTest.sln
```

### Run the Application
```bash
cd ValidationApp
dotnet run
```

Then navigate to the Password Validator page from the navigation menu.

## Test Results

All 7 unit tests pass successfully:
- `IsPasswordStrong_ValidPassword_ReturnsTrue`
- `IsPasswordStrong_PasswordTooShort_ReturnsFalse`
- `IsPasswordStrong_PasswordWithoutNumber_ReturnsFalse`
- `IsPasswordStrong_PasswordWithoutUppercase_ReturnsFalse`
- `IsPasswordStrong_NullPassword_ReturnsFalse`
- `IsPasswordStrong_EmptyPassword_ReturnsFalse`
- `IsPasswordStrong_MinimumValidPassword_ReturnsTrue`

## Technologies Used

- .NET 9.0
- Blazor Web App (Interactive Server)
- MSTest for unit testing
- Bootstrap for UI styling

## Assignment Checklist

- [x] Contains a C# service with testable logic
- [x] Contains a separate unit test project with at least four distinct, passing tests for the service
- [x] Contains an interactive Blazor component
- [x] Correctly uses the Arrange-Act-Assert pattern in all tests
- [x] Ready to commit to a public GitHub repository with correct project structure
