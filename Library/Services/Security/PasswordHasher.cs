using System;

namespace Library.Services.Security;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public static bool IsHashed(string storedPassword)
    {
        return storedPassword.StartsWith("$2a$") ||
               storedPassword.StartsWith("$2b$") ||
               storedPassword.StartsWith("$2y$");
    }

    public static bool Verify(string password, string storedPassword)
    {
        if (IsHashed(storedPassword))
            return BCrypt.Net.BCrypt.Verify(password, storedPassword);

        // Temporary support for old passwords
        return string.Equals(password, storedPassword.TrimEnd(), StringComparison.Ordinal);
    }
}
