using BCrypt.Net;

namespace eventgo_platform.Shared.Infrastructure.Security.PasswordHashing;

public static class BCryptPasswordHasher
{
    public static string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public static bool Verify(string password, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }
}