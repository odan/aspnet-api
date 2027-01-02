namespace Demo.Infrastructure.Security;

using BCrypt.Net;

public sealed class PasswordHasher
{
    private const int Cost = 12;

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        return BCrypt.HashPassword(password, workFactor: Cost);
    }

    public bool Matches(string? password, string? hashedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
        {
            return false;
        }

        return BCrypt.Verify(password, hashedPassword);
    }
}
