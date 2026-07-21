namespace MetricsLab.Users.Tests;

public class AccountValidatorTests
{
    private AccountValidator _validator = new();

    public void ValidEmail_AcceptsStandardFormat()
    {
        var email = "user@example.com";
        var isValid = _validator.IsValidEmail(email);
        AssertTrue(isValid, "Expected valid email");
    }

    public void InvalidEmail_RejectsMissingAtSymbol()
    {
        var email = "user.example.com";
        var isValid = _validator.IsValidEmail(email);
        AssertFalse(isValid, "Expected invalid email");
    }

    public void ValidPhone_AcceptsTenDigits()
    {
        var phone = "+1 (555) 123-4567";
        var isValid = _validator.IsValidPhone(phone);
        AssertTrue(isValid, "Expected valid phone");
    }

    public void InvalidPhone_RejectsTooShort()
    {
        var phone = "12345";
        var isValid = _validator.IsValidPhone(phone);
        AssertFalse(isValid, "Expected invalid phone");
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception(message);
        }
    }

    private static void AssertFalse(bool condition, string message)
    {
        if (condition)
        {
            throw new Exception(message);
        }
    }
}
