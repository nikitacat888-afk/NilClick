// Scripts/Network/ValidationHelper.cs
using System.Text.RegularExpressions;

public static class ValidationHelper
{
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    public static bool IsValidPassword(string password, out string error)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            error = "Пароль должен быть не менее 8 символов";
            return false;
        }
        error = null;
        return true;
    }

    public static bool PasswordsMatch(string pass1, string pass2, out string error)
    {
        if (pass1 != pass2)
        {
            error = "Пароли не совпадают";
            return false;
        }
        error = null;
        return true;
    }
}