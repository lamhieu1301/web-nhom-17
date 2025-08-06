// File: Helpers/Utilities.cs
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

public static class Utilities
{
    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }
}
