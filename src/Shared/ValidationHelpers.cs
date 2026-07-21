namespace MetricsLab.Shared;

public static class ValidationHelpers
{
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        if (!email.Contains('@'))
        {
            return false;
        }

        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
        {
            return false;
        }

        if (!parts[1].Contains('.'))
        {
            return false;
        }

        return true;
    }

    public static bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return false;
        }

        var digits = phone.Where(char.IsDigit).Count();
        return digits >= 10 && digits <= 15;
    }
}
